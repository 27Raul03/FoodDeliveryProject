using Grpc.Net.Client;
using GrpcRestaurantsService;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliveryMVC.Controllers
{
    public class RestaurantsGrpcController : Controller
    {
        private readonly GrpcChannel channel;

        public RestaurantsGrpcController()
        {
            channel = GrpcChannel.ForAddress("https://localhost:7286");
        }

        [HttpGet]
        public IActionResult Index()
        {
            var client = new RestaurantService.RestaurantServiceClient(channel);
            RestaurantList restaurants = client.GetAll(new Empty());
            return View(restaurants);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(FoodDeliveryMVC.Models.Restaurant restaurant)
        {
            if (ModelState.IsValid)
            {
                var client = new RestaurantService.RestaurantServiceClient(channel);

                var grpcRestaurant = new GrpcRestaurantsService.Restaurant
                {
                    Name = restaurant.Name,
                    Address = restaurant.Address,
                    Rating = restaurant.Rating
                };

                client.Insert(grpcRestaurant);

                return RedirectToAction(nameof(Index));
            }

            return View(restaurant);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();

            var client = new RestaurantService.RestaurantServiceClient(channel);
            GrpcRestaurantsService.Restaurant restaurant = client.Get(new RestaurantId { Id = (int)id });

            if (restaurant == null) return NotFound();

            return View(restaurant);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var client = new RestaurantService.RestaurantServiceClient(channel);
            client.Delete(new RestaurantId { Id = id });
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var client = new RestaurantService.RestaurantServiceClient(channel);
            var grpcRestaurant = client.Get(new RestaurantId { Id = (int)id });

            if (grpcRestaurant == null) return NotFound();

            return View(grpcRestaurant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(GrpcRestaurantsService.Restaurant restaurant)
        {
            if (ModelState.IsValid)
            {
                var client = new RestaurantService.RestaurantServiceClient(channel);
                client.Update(restaurant);
                return RedirectToAction(nameof(Index));
            }
            return View(restaurant);
        }
    }
}
