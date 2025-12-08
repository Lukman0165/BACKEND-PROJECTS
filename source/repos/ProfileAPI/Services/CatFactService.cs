using System.Text.Json;
using ProfileAPI.Interfaces;

namespace ProfileAPI.Services
{
    public class CatFactService : ICatFactService
    {
        private readonly HttpClient _httpClient;
        private const string CatFactApiUrl = "https://catfact.ninja/fact";

        public CatFactService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.Timeout = TimeSpan.FromSeconds(5); // 5 seconds timeout
        }
        public async Task<string> GetRandomCatFactAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync(CatFactApiUrl);
                if (!response.IsSuccessStatusCode)
                    throw new Exception($"Cat Fact API returned {response.StatusCode}");

                using var responseStream = await response.Content.ReadAsStreamAsync();
                var doc = await JsonDocument.ParseAsync(responseStream);
                var fact = doc.RootElement.GetProperty("fact").GetString() ?? "Cats are amazing";
                return fact;
            }
            catch (Exception ex)
            {
                return "Cats purr at a frequency that promotes bone and tissue healing!"; // Fallback fact
            }
         }
    }
}
