namespace FoodDeliveryMVC.Models
{
    public class Dish
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int RestaurantID { get; set; }

        public Restaurant? Restaurant { get; set; }
    }
}
