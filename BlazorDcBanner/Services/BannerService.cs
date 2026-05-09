using System.Text.Json;
using System.Text.Json.Nodes;

namespace BlazorDcBanner.Services
{
    public class BannerService : IBannerService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public BannerService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<List<string>> GetBanners()
        {
            using (var httpClient = _httpClientFactory.CreateClient())
            {
                var response = await httpClient.GetStringAsync("https://raw.githubusercontent.com/danhpaiva/files-for-classes/refs/heads/main/banner/dc/data.json");
                var itens = JsonNode.Parse(response)?.AsObject()["itens"];
                return JsonSerializer.Deserialize<List<string>>(itens);
            }
        }
    }
}