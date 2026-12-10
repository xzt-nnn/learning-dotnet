using NBomber.Contracts;
using NBomber.CSharp;
using NBomber.Http.CSharp;

namespace LoadTest;

public class ScenarioFactory
{
    private readonly HttpClient _httpClient;
    private readonly LoadTestOptions _options;

    public ScenarioFactory(HttpClient httpClient, LoadTestOptions options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public ScenarioProps CreateBooksListScenario()
    {
        return Scenario.Create("books_list", GetBooksList)
            .WithWarmUpDuration(TimeSpan.FromSeconds(3))
            .WithLoadSimulations(
                Simulation.Inject(
                    rate: _options.BooksListRate,
                    interval: TimeSpan.FromSeconds(10),
                    during: TimeSpan.FromSeconds(_options.DurationSeconds)));
    }

    public ScenarioProps CreateBookDetailScenario()
    {
        return Scenario.Create("book_detail", GetBookDetail)
            .WithWarmUpDuration(TimeSpan.FromSeconds(3))
            .WithLoadSimulations(
                Simulation.Inject(
                    rate: _options.BookDetailRate,
                    interval: TimeSpan.FromSeconds(10),
                    during: TimeSpan.FromSeconds(_options.DurationSeconds)));
    }

    public ScenarioProps CreateBookCreatePageScenario()
    {
        return Scenario.Create("book_create_page", GetBookCreatePage)
            .WithWarmUpDuration(TimeSpan.FromSeconds(3))
            .WithLoadSimulations(
                Simulation.Inject(
                    rate: _options.BookCreatePageRate,
                    interval: TimeSpan.FromSeconds(10),
                    during: TimeSpan.FromSeconds(_options.DurationSeconds)));
    }

    public ScenarioProps CreateBookIndexPageScenario()
    {
        return Scenario.Create("book_index_page", GetBookIndexPage)
            .WithWarmUpDuration(TimeSpan.FromSeconds(3))
            .WithLoadSimulations(
                Simulation.Inject(
                    rate: _options.BookIndexPageRate,
                    interval: TimeSpan.FromSeconds(10),
                    during: TimeSpan.FromSeconds(_options.DurationSeconds)));
    }

    private async Task<IResponse> GetBooksList(IScenarioContext context)
    {
        string url = _options.BaseUrl + "/api/books?page=1&pageSize=10";
        HttpRequestMessage request = Http.CreateRequest("GET", url);
        return await _httpClient.SendRequest(request);
    }

    private async Task<IResponse> GetBookDetail(IScenarioContext context)
    {
        string url = _options.BaseUrl + "/api/books/" + _options.DetailBookId;
        HttpRequestMessage request = Http.CreateRequest("GET", url);
        return await _httpClient.SendRequest(request);
    }

    private async Task<IResponse> GetBookCreatePage(IScenarioContext context)
    {
        string url = _options.BaseUrl + "/Book/Create";
        HttpRequestMessage request = Http.CreateRequest("GET", url);
        return await _httpClient.SendRequest(request);
    }

    private async Task<IResponse> GetBookIndexPage(IScenarioContext context)
    {
        string url = _options.BaseUrl + "/Book/Index";
        HttpRequestMessage request = Http.CreateRequest("GET", url);
        return await _httpClient.SendRequest(request);
    }
}