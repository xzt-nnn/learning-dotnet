using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using NBomber.CSharp;
using NBomber.Http.CSharp;

string baseUrl = "http://localhost:5286";
string userName = "1234567";
string password = "1234567";

// 每个接口跑满 1000 次 = 每秒 50 个 × 20 秒（降低并发压力，保持总量不变便于对比）
int requestRate = 50;
int durationSeconds = 20;
string marker = "NBOMBER_";            // 图书压测数据标记
int detailBookId = 49;                 // 详情场景用的图书 Id，数据库里确认存在
string connStr = "Server=.;Database=BookDemo;Trusted_Connection=True;TrustServerCertificate=True;";
string avatarDir = @"D:\平时测试使用\NetCoreStudy\BookDemo\BookDemo\wwwroot\uploads\avatars";
string testAccount = "NBAVATAR_TEST";  // 专用头像测试账号，不碰主账号头像
string testPassword = "123456";
byte[] png = Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8z8AAAwAB/wFfAAAAAElFTkSuQmCC");

using HttpClient client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

// ---- 准备：清理上次残留，创建专用头像测试账号 ----
void SqlExec(string sql, params (string, object)[] ps)
{
    using SqlConnection conn = new SqlConnection(connStr);
    conn.Open();
    using SqlCommand cmd = new SqlCommand(sql, conn);
    foreach ((string name, object val) in ps) cmd.Parameters.AddWithValue(name, val);
    cmd.ExecuteNonQuery();
}

int CountUsers(string like)
{
    using SqlConnection conn = new SqlConnection(connStr);
    conn.Open();
    using SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE UserName LIKE @p", conn);
    cmd.Parameters.AddWithValue("@p", like);
    return (int)cmd.ExecuteScalar()!;
}

SqlExec("DELETE FROM Users WHERE UserName LIKE @p OR UserName = @t", ("@p", "NBREG_%"), ("@t", testAccount));
var regPre = await client.PostAsJsonAsync($"{baseUrl}/api/auth/register",
    new { userName = testAccount, password = testPassword, confirmPassword = testPassword, nickname = "头像压测", phone = (string?)null, email = (string?)null });
if (!regPre.IsSuccessStatusCode) { Console.WriteLine("创建测试账号失败：" + await regPre.Content.ReadAsStringAsync()); return 1; }
using JsonDocument regDoc = JsonDocument.Parse(await regPre.Content.ReadAsStringAsync());
int avatarUserId = regDoc.RootElement.GetProperty("userId").GetInt32();

async Task<string> Login(string u, string p)
{
    var resp = await client.PostAsJsonAsync($"{baseUrl}/api/auth/login", new { userName = u, password = p });
    using JsonDocument d = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
    return d.RootElement.GetProperty("token").GetString()!;
}

string mainToken = await Login(userName, password);
string testToken = await Login(testAccount, testPassword);
Console.WriteLine($"准备完成：主账号 token + 测试账号(id={avatarUserId}) token");

// ---- 1. 图书列表 ----
var listScenario = Scenario.Create("books_list", async context =>
{
    var request = Http.CreateRequest("GET", $"{baseUrl}/api/books/list?PageIndex=1&PageSize=10")
        .WithHeader("Authorization", $"Bearer {mainToken}");
    return await client.SendRequest(request);
}).WithWarmUpDuration(TimeSpan.FromSeconds(3))
  .WithLoadSimulations(Simulation.Inject(rate: requestRate, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(durationSeconds)));

// ---- 2. 图书详情 ----
var detailScenario = Scenario.Create("book_detail", async context =>
{
    var request = Http.CreateRequest("GET", $"{baseUrl}/api/books/detail/{detailBookId}")
        .WithHeader("Authorization", $"Bearer {mainToken}");
    return await client.SendRequest(request);
}).WithWarmUpDuration(TimeSpan.FromSeconds(3))
  .WithLoadSimulations(Simulation.Inject(rate: requestRate, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(durationSeconds)));

// ---- 3. 图书写链路：创建 -> 编辑 -> 删除 ----
var writeScenario = Scenario.Create("book_write", async context =>
{
    string isbn = marker + Guid.NewGuid().ToString("N")[..12]; // ISBN 最长 20：8+12
    var createStep = await Step.Run("create", context, async () =>
    {
        var body = new { title = isbn, author = "NBomber", isbn, price = 1m, stock = 1 };
        var request = Http.CreateRequest("POST", $"{baseUrl}/api/books/create")
            .WithHeader("Authorization", $"Bearer {mainToken}").WithJsonBody(body);
        return await client.SendRequest<BookDto>(request);
    });
    if (createStep.IsError) return Response.Fail();
    int id = createStep.Payload.Value.Data.Id;
    await Step.Run("edit", context, async () =>
    {
        var body = new { id, title = isbn + "_EDITED", author = "NBomber", isbn, price = 2m, stock = 2 };
        var request = Http.CreateRequest("PUT", $"{baseUrl}/api/books/edit/{id}")
            .WithHeader("Authorization", $"Bearer {mainToken}").WithJsonBody(body);
        return await client.SendRequest(request);
    });
    var deleteStep = await Step.Run("delete", context, async () =>
    {
        var request = Http.CreateRequest("DELETE", $"{baseUrl}/api/books/delete/{id}")
            .WithHeader("Authorization", $"Bearer {mainToken}");
        return await client.SendRequest(request);
    });
    return deleteStep;
}).WithWarmUpDuration(TimeSpan.FromSeconds(3))
  .WithLoadSimulations(Simulation.Inject(rate: requestRate, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(durationSeconds)))
  .WithClean(async context =>
  {
      while (true)
      {
          var listReq = Http.CreateRequest("GET", $"{baseUrl}/api/books/list?PageIndex=1&PageSize=100&KeyWord={marker}")
              .WithHeader("Authorization", $"Bearer {mainToken}");
          var listResp = await client.SendRequest<PageDto>(listReq);
          if (listResp.IsError) break;
          var ids = listResp.Payload.Value.Data.Items.Select(x => x.Id).ToList();
          if (ids.Count == 0) break;
          foreach (int id in ids)
          {
              var del = Http.CreateRequest("DELETE", $"{baseUrl}/api/books/delete/{id}")
                  .WithHeader("Authorization", $"Bearer {mainToken}");
              await client.SendRequest(del);
          }
      }
      Console.WriteLine("图书兜底清理完成");
  });

// ---- 4. 注册（每次唯一用户名，压完按前缀删） ----
var registerScenario = Scenario.Create("auth_register", async context =>
{
    string u = "NBREG_" + Guid.NewGuid().ToString("N")[..12];
    var request = Http.CreateRequest("POST", $"{baseUrl}/api/auth/register")
        .WithJsonBody(new { userName = u, password = "123456", confirmPassword = "123456", nickname = "压测", phone = (string?)null, email = (string?)null });
    return await client.SendRequest(request);
}).WithWarmUpDuration(TimeSpan.FromSeconds(3))
  .WithLoadSimulations(Simulation.Inject(rate: requestRate, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(durationSeconds)))
  .WithClean(context =>
  {
      SqlExec("DELETE FROM Users WHERE UserName LIKE @p", ("@p", "NBREG_%"));
      Console.WriteLine("注册账号清理完成");
      return Task.CompletedTask;
  });

// ---- 5. 登录 ----
var loginScenario = Scenario.Create("auth_login", async context =>
{
    var request = Http.CreateRequest("POST", $"{baseUrl}/api/auth/login")
        .WithJsonBody(new { userName, password });
    return await client.SendRequest(request);
}).WithWarmUpDuration(TimeSpan.FromSeconds(3))
  .WithLoadSimulations(Simulation.Inject(rate: requestRate, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(durationSeconds)));

// ---- 6. me（从 JWT Claim 读，不查库） ----
var meScenario = Scenario.Create("auth_me", async context =>
{
    var request = Http.CreateRequest("GET", $"{baseUrl}/api/auth/me")
        .WithHeader("Authorization", $"Bearer {testToken}");
    return await client.SendRequest(request);
}).WithWarmUpDuration(TimeSpan.FromSeconds(3))
  .WithLoadSimulations(Simulation.Inject(rate: requestRate, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(durationSeconds)));

// ---- 7. 个人信息详情（查库） ----
var userDetailScenario = Scenario.Create("auth_detail", async context =>
{
    var request = Http.CreateRequest("GET", $"{baseUrl}/api/auth/detail")
        .WithHeader("Authorization", $"Bearer {testToken}");
    return await client.SendRequest(request);
}).WithWarmUpDuration(TimeSpan.FromSeconds(3))
  .WithLoadSimulations(Simulation.Inject(rate: requestRate, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(durationSeconds)));

// ---- 8. 编辑个人信息 ----
var editScenario = Scenario.Create("auth_edit", async context =>
{
    var body = new { nickname = "压测改", phone = "13800138000", email = "nbtester@test.com" };
    var request = Http.CreateRequest("POST", $"{baseUrl}/api/auth/edit")
        .WithHeader("Authorization", $"Bearer {testToken}").WithJsonBody(body);
    return await client.SendRequest(request);
}).WithWarmUpDuration(TimeSpan.FromSeconds(3))
  .WithLoadSimulations(Simulation.Inject(rate: requestRate, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(durationSeconds)));

// ---- 9. 上传头像（multipart，压完删头像文件 + 测试账号） ----
var uploadScenario = Scenario.Create("auth_upload", async context =>
{
    using var form = new MultipartFormDataContent();
    var file = new ByteArrayContent(png);
    file.Headers.ContentType = new MediaTypeHeaderValue("image/png");
    form.Add(file, "imageFile", "avatar.png");
    var request = Http.CreateRequest("POST", $"{baseUrl}/api/auth/upload")
        .WithHeader("Authorization", $"Bearer {testToken}").WithBody(form);
    return await client.SendRequest(request);
}).WithWarmUpDuration(TimeSpan.FromSeconds(3))
  .WithLoadSimulations(Simulation.Inject(rate: requestRate, interval: TimeSpan.FromSeconds(1), during: TimeSpan.FromSeconds(durationSeconds)))
  .WithClean(context =>
  {
      if (Directory.Exists(avatarDir))
      {
          foreach (string f in Directory.GetFiles(avatarDir, $"{avatarUserId}_*.*")) File.Delete(f);
      }
      SqlExec("DELETE FROM Users WHERE UserName = @t", ("@t", testAccount));
      Console.WriteLine("头像文件与测试账号清理完成");
      return Task.CompletedTask;
  });

NBomberRunner
    .RegisterScenarios(listScenario, detailScenario, writeScenario, registerScenario, loginScenario, meScenario, userDetailScenario, editScenario, uploadScenario)
    .WithReportFolder("reports")
    .Run();

Console.WriteLine($"收尾检查：NBREG_ 残留 {CountUsers("NBREG_%")}，NBAVATAR_TEST 残留 {CountUsers(testAccount)}");
return 0;

public sealed class BookDto { public int Id { get; set; } }
public sealed class PageDto { public List<BookItemDto> Items { get; set; } = new(); }
public sealed class BookItemDto { public int Id { get; set; } }
