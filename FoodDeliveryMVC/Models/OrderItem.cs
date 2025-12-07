namespace FoodDeliveryMVC.Models
{
    public class OrderItem
    {
        public int ID { get; set; }
        public int Quantity { get; set; }
        public int OrderId { get; set; }
        public int DishId { get; set; }

        public Order? Order { get; set; }
        public Dish? Dish { get; set; }
    }
}
