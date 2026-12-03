using System.Net;
using NBomber.Contracts;
using NBomber.CSharp;

namespace LoadTest;

public static class Program
{
    public static async Task<int> Main()
    {
        LoadTestOptions options = new LoadTestOptions();

        HttpClientHandler handler = new HttpClientHandler();
        handler.CookieContainer = new CookieContainer();
        handler.UseCookies = true;
        handler.MaxConnectionsPerServer = 100;

        using HttpClient client = new HttpClient(handler);
        client.BaseAddress = new Uri(options.BaseUrl);
        client.Timeout = TimeSpan.FromSeconds(10);

        LoginHelper loginHelper = new LoginHelper();

        bool loginSuccess = await loginHelper.LoginAsync(client, options.UserName, options.Password);
        if (loginSuccess == false)
        {
            Console.WriteLine("登录失败，终止压测。");
            return 1;
        }

        bool probeSuccess = await loginHelper.ProbeAsync(client, options.BaseUrl + "/api/books");
        if (probeSuccess == false)
        {
            Console.WriteLine("登录态无效，终止压测。");
            return 1;
        }

        ScenarioFactory factory = new ScenarioFactory(client, options);

        ScenarioProps booksList = factory.CreateBooksListScenario();
        ScenarioProps bookDetail = factory.CreateBookDetailScenario();
        ScenarioProps bookCreatePage = factory.CreateBookCreatePageScenario();
        ScenarioProps bookIndexPage = factory.CreateBookIndexPageScenario();

        NBomberRunner
            .RegisterScenarios(booksList, bookDetail, bookCreatePage, bookIndexPage)
            .WithReportFolder("reports")
            .Run();

        return 0;
    }
}
