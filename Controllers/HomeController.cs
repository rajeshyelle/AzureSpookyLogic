using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AzureSpookyLogic.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace AzureSpookyLogic.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public HomeController(
        ILogger<HomeController> logger,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Register(
    RegistrationModel model)
{
    if (!ModelState.IsValid)
    {
        return View(model);
    }

    try
    {
        // Get Azure Logic App URL
        string? logicAppUrl = "https://prod-92.eastus.logic.azure.com:443/workflows/5fba684abe944bc6a8001206c02f09a9/triggers/When_an_HTTP_request_is_received/paths/invoke?api-version=2016-10-01&sp=%2Ftriggers%2FWhen_an_HTTP_request_is_received%2Frun&sv=1.0&sig=HmOzL2Fj4kLAZmUgDZYSTF7tH_DVZgMpMJzax4rRLjM";

        if (string.IsNullOrWhiteSpace(logicAppUrl))
        {
            ModelState.AddModelError(
                "",
                "Logic App URL is not configured.");

            return View(model);
        }

        // Create HTTP client
        var client = _httpClientFactory.CreateClient();

        // Send form data to Azure Logic App
        // var response = await client.PostAsJsonAsync(
        //     logicAppUrl,
        //     model);
var options = new JsonSerializerOptions
{
    PropertyNamingPolicy = null
};

// Convert MVC model to JSON
string json = JsonSerializer.Serialize(model, options);

// Display JSON in terminal
_logger.LogInformation("JSON SENT TO LOGIC APP: {Json}", json);

// Send JSON to Logic App
var content = new StringContent(
    json,
    System.Text.Encoding.UTF8,
    "application/json"
);

var response = await client.PostAsync(logicAppUrl, content);

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] =
                "Data submitted successfully!";

            return RedirectToAction("Register");
        }

        ModelState.AddModelError(
            "",
            $"Logic App returned status: {(int)response.StatusCode}");
    }
    catch (HttpRequestException ex)
    {
        _logger.LogError(ex, "Logic App HTTP request failed");

        ModelState.AddModelError(
            "",
            "Unable to connect to Azure Logic App.");
    }
    catch (TaskCanceledException ex)
    {
        _logger.LogError(ex, "Logic App request timed out");

        ModelState.AddModelError(
            "",
            "Logic App request timed out.");
    }

    return View(model);
}
}
