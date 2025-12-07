using System.Threading.Tasks;
using FoodDeliveryMVC.Models;

namespace FoodDeliveryMVC.Services
{
    public interface IDeliveryTimeService
    {
        Task<float> PredictDeliveryTimeAsync(DeliveryTimeInput input);
    }
}
