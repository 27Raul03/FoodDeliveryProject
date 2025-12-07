using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FoodDeliveryMVC.Models;

namespace FoodDeliveryMVC.Services
{
    public class DeliveryTimeService : IDeliveryTimeService
    {
        private readonly HttpClient _httpClient;

        public DeliveryTimeService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<float> PredictDeliveryTimeAsync(DeliveryTimeInput input)
        {
            var response = await _httpClient.PostAsJsonAsync("/predict", input);
            response.EnsureSuccessStatusCode();

            // THIS IS THE KEY CHANGE
            var result = await response.Content.ReadFromJsonAsync<PredictionResult>();
            return result.Score;
        }

        private class PredictionResult
        {
            public float Score { get; set; }
        }
    }
}