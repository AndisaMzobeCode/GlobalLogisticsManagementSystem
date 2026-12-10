using Newtonsoft.Json.Linq;

namespace GLMS.Web.Services
{
    public class LiveCurrencyStrategy : ICurrencyStrategy
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public LiveCurrencyStrategy(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<decimal> GetUsdToZarRateAsync()
        {
            var apiKey = _config["CurrencyApi:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new Exception("Currency API key missing.");

            var url = $"https://v6.exchangerate-api.com/v6/{apiKey}/latest/USD";

            var response = await _httpClient.GetStringAsync(url);

            var data = JObject.Parse(response);

            var zarToken = data["conversion_rates"]?["ZAR"];

            if (zarToken == null)
                throw new Exception("ZAR rate not found.");

            return zarToken.Value<decimal>();
        }
    }
}