using Microsoft.AspNetCore.Mvc;
using FoodDeliveryMVC.Models;
using FoodDeliveryMVC.Services;
using System.Threading.Tasks;

namespace FoodDeliveryMVC.Controllers
{
    public class DeliveryTimePredictionController : Controller
    {
        private readonly IDeliveryTimeService _deliveryTimeService;

        public DeliveryTimePredictionController(IDeliveryTimeService deliveryTimeService)
        {
            _deliveryTimeService = deliveryTimeService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var model = new DeliveryTimeViewModel();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(DeliveryTimeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);

            }

            var input = new DeliveryTimeInput
            {
                Distance_km = model.Distance_km,
                Weather = model.Weather,
                Traffic_Level = model.Traffic_Level,
                Time_of_Day = model.Time_of_Day,
                Vehicle_Type = model.Vehicle_Type,
                Preparation_Time_min = model.Preparation_Time_min
            };

            var prediction = await _deliveryTimeService.PredictDeliveryTimeAsync(input);
            
            model.Predicted_Delivery_Time_min = prediction;

            return View(model);
        }
    }
}
