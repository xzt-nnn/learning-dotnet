namespace LoadTest;

public class LoadTestOptions
{
    // 服务地址
    public string BaseUrl { get; set; } = "http://localhost:5034";

    // 登录账号，密码必须是明文，不能填数据库里的 hash
    public string UserName { get; set; } = "123456";
    public string Password { get; set; } = "123456";

    // 压测时长（秒）
    public int DurationSeconds { get; set; } = 30;

    // 每个接口的每秒请求数
    public int BooksListRate { get; set; } = 100;
    public int BookDetailRate { get; set; } = 100;
    public int BookCreatePageRate { get; set; } = 100;
    public int BookIndexPageRate { get; set; } = 100;

    // 详情接口使用的图书 Id，必须保证数据库里存在
    public int DetailBookId { get; set; } = 3;
}