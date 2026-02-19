using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AIStoryBuilders.Models
{
    public class RouterModelsResponse
    {
        [JsonPropertyName("data")]
        public List<RouterModelEntry> Data { get; set; }
    }

    public class RouterModelEntry
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("architecture")]
        public RouterModelArchitecture Architecture { get; set; }

        [JsonPropertyName("pricing")]
        public RouterModelPricing Pricing { get; set; }

        [JsonPropertyName("input_price")]
        public double? InputPrice { get; set; }

        [JsonPropertyName("output_price")]
        public double? OutputPrice { get; set; }
    }

    public class RouterModelArchitecture
    {
        [JsonPropertyName("output_modalities")]
        public List<string> OutputModalities { get; set; }

        [JsonPropertyName("modality")]
        public string Modality { get; set; }
    }

    public class RouterModelPricing
    {
        [JsonPropertyName("prompt")]
        public string Prompt { get; set; }

        [JsonPropertyName("completion")]
        public string Completion { get; set; }
    }

    public class RouterModelsFetcher
    {
        private readonly HttpClient _http;
        private readonly string _baseUrl;

        public RouterModelsFetcher(string baseUrl, string apiKey = null)
        {
            _baseUrl = baseUrl.TrimEnd('/');
            _http = new HttpClient();
            if (!string.IsNullOrWhiteSpace(apiKey))
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        }

        public async Task<RouterModelsResponse> GetModelsAsync()
        {
            var url = _baseUrl + "/models";
            using var resp = await _http.GetAsync(url);
            resp.EnsureSuccessStatusCode();
            var stream = await resp.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<RouterModelsResponse>(stream,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public async Task<RouterModelsResponse> GetEmbeddingModelsAsync()
        {
            var url = _baseUrl + "/embeddings/models";
            using var resp = await _http.GetAsync(url);
            resp.EnsureSuccessStatusCode();
            var stream = await resp.Content.ReadAsStreamAsync();
            return await JsonSerializer.DeserializeAsync<RouterModelsResponse>(stream,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        public static string FormatPricing(RouterModelEntry m)
        {
            if (m.Pricing != null)
                return FormatPricingPerMillion(m.Pricing.Prompt, m.Pricing.Completion);
            if (m.InputPrice.HasValue || m.OutputPrice.HasValue)
                return FormatPricingPerMillion(m.InputPrice, m.OutputPrice);
            return null;
        }

        public static string FormatPricingPerMillion(string promptPerToken, string completionPerToken)
        {
            if (string.IsNullOrEmpty(promptPerToken) && string.IsNullOrEmpty(completionPerToken))
                return null;
            return FormatPricingPerMillion(ParseTokenPrice(promptPerToken), ParseTokenPrice(completionPerToken));
        }

        public static string FormatPricingPerMillion(double? promptPerToken, double? completionPerToken)
        {
            if (promptPerToken == null && completionPerToken == null) return null;
            const double oneM = 1_000_000;
            string inStr = promptPerToken.HasValue ? $"${promptPerToken.Value * oneM:F2}/M in" : null;
            string outStr = completionPerToken.HasValue ? $"${completionPerToken.Value * oneM:F2}/M out" : null;
            return inStr != null && outStr != null ? $"{inStr}, {outStr}" : (inStr ?? outStr);
        }

        private static double? ParseTokenPrice(string v)
        {
            if (string.IsNullOrWhiteSpace(v)) return null;
            return double.TryParse(v, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var d) ? d : (double?)null;
        }
    }
}
