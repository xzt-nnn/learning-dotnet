using System.Text.RegularExpressions;

namespace LoadTest;

public class LoginHelper
{
    public async Task<bool> LoginAsync(HttpClient client, string userName, string password)
    {
        string loginPage;

        try
        {
            loginPage = await client.GetStringAsync("/Account/Login");
        }
        catch (Exception ex)
        {
            Console.WriteLine("打开登录页失败：" + ex.Message);
            return false;
        }

        Match tokenMatch = Regex.Match(
            loginPage,
            @"name=""__RequestVerificationToken""[^>]*value=""([^""]+)""");

        if (tokenMatch.Success == false)
        {
            Console.WriteLine("登录页中没有找到防伪令牌，检查 Login.cshtml。");
            return false;
        }

        Dictionary<string, string> formData = new Dictionary<string, string>();
        formData["userName"] = userName;
        formData["password"] = password;
        formData["__RequestVerificationToken"] = tokenMatch.Groups[1].Value;

        FormUrlEncodedContent content = new FormUrlEncodedContent(formData);
        HttpResponseMessage response = await client.PostAsync("/Account/Login", content);

        Console.WriteLine("登录响应状态码：" + (int)response.StatusCode);

        if (response.IsSuccessStatusCode == false)
        {
            Console.WriteLine("登录请求失败。");
            return false;
        }

        return true;
    }

    public async Task<bool> ProbeAsync(HttpClient client, string url)
    {
        HttpResponseMessage response = await client.GetAsync(url);
        Console.WriteLine("探测 " + url + " 返回：" + (int)response.StatusCode);
        return response.IsSuccessStatusCode;
    }
}
