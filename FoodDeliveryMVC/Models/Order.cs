namespace FoodDeliveryMVC.Models
{
    public class Order
    {
        public int ID { get; set; }
        public DateTime OrderDate { get; set; }
        public int DeliveryDistanceKm { get; set; }
        public int CustomerId { get; set; }
        public int RestaurantId { get; set; }

        public Customer? Customer { get; set; }
        public Restaurant? Restaurant { get; set; }
    }
}
