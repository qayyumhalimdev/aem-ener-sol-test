using AemEnersolTest.Interfaces;
using AemEnersolTest.Models.Dtos;
using AemEnersolTest.Models.Entities;
using System.Net.Http.Headers;
using System.Text.Json;

namespace AemEnersolTest.Services
{
    public class AemApiClient : IAemApiClient
    {
        private const string LoginPath = "api/Account/Login";
        private const string ActualPath = "api/PlatformWell/GetPlatformWellActual";
        private const string DummyPath = "api/PlatformWell/GetPlatformWellDummy";

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly AemApiConfig _aemApiConfig;
        private readonly ILogger<AemApiClient> _logger;

        public AemApiClient(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<AemApiClient> logger
            )
        {
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _logger = logger;

            _aemApiConfig = new AemApiConfig();
            configuration.Bind("AemApi", _aemApiConfig);
        }

        public async Task<string> Login()
        {
            if (string.IsNullOrWhiteSpace(_aemApiConfig.Username) || string.IsNullOrWhiteSpace(_aemApiConfig.Password))
            {
                throw new InvalidOperationException("API credentials are missing. Set AemApi:Username and AemApi:Password.");
            }

            HttpClient client = _httpClientFactory.CreateClient("AemApiClient");

            DTOLogin data = new DTOLogin()
            {
                Username = _aemApiConfig.Username,
                Password = _aemApiConfig.Password
            };

            _logger.LogInformation("Logging in to {BaseUrl} as {Username}", client.BaseAddress, data.Username);

            using HttpResponseMessage response = await client.PostAsJsonAsync(LoginPath, data);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Login failed with HTTP {(int)response.StatusCode} ({response.ReasonPhrase}).", null, response.StatusCode);
            }

            string body = (await response.Content.ReadAsStringAsync()).Trim();

            string? token = body.StartsWith('"') ? JsonSerializer.Deserialize<string>(body) : body;

            if (string.IsNullOrWhiteSpace(token))
            {
                throw new InvalidOperationException("Login succeeded but no token was returned.");
            }

            return token;
        }

        public async Task<string> GetPlatformWell(string token, PlatformWellSource source)
        {
            string path = source == PlatformWellSource.Dummy ? DummyPath : ActualPath;

            HttpClient client = _httpClientFactory.CreateClient("AemApiClient");

            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, path);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            _logger.LogInformation("Calling {Path}", path);

            using HttpResponseMessage response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"{path} failed with HTTP {(int)response.StatusCode} ({response.ReasonPhrase}).", null, response.StatusCode);
            }

            return await response.Content.ReadAsStringAsync();
        }
    }
}
