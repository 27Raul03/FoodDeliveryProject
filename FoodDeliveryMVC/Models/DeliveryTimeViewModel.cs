namespace FoodDeliveryMVC.Models
{
    public class DeliveryTimeViewModel
    {
        public float Distance_km { get; set; }
        public string Weather { get; set; }
        public string Traffic_Level { get; set; }
        public string Time_of_Day { get; set; }
        public string Vehicle_Type { get; set; }
        public float Preparation_Time_min { get; set; }

        public float? Predicted_Delivery_Time_min { get; set; }
    }
}
