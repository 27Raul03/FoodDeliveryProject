using System;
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

            var result = await response.Content.ReadFromJsonAsync<DeliveryTimePredictionResult>();

            return result.PredictedDeliveryTime_min;
        }

        private class DeliveryTimePredictionResult
        {
            public float PredictedDeliveryTime_min { get; set; }
        }
    }
}
