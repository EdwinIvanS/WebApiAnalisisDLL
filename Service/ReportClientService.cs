using AnalisisDLL.Service.Contract;
using System.Text;
using System.Text.Json;

namespace AnalisisDLL.Service
{
    public class ReportClientService : IReportClientService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public ReportClientService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        public async Task<byte[]> GenetatorReportAsync(Object reportJson)
        {
            var client = _httpClientFactory.CreateClient();
            var url = _configuration["ReportGenerate:BaseUrl"];

            var jsonContent = new StringContent(JsonSerializer.Serialize(reportJson), Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, jsonContent);

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Error al generar el reporte: {response.ReasonPhrase}");

            return await response.Content.ReadAsByteArrayAsync();
        }
    }
}
