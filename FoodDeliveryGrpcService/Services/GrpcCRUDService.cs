using Grpc.Core;
using DataAccess = FoodDeliveryMVC.Data;
using ModelAccess = FoodDeliveryMVC.Models;
using GrpcRestaurantsService;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace GrpcRestaurantsService.Services
{
    public class GrpcCRUDService : RestaurantService.RestaurantServiceBase
    {
        private DataAccess.FoodDeliveryContext db = null;

        public GrpcCRUDService(DataAccess.FoodDeliveryContext db)
        {
            this.db = db;
        }

        public override Task<RestaurantList> GetAll(Empty empty, ServerCallContext context)
        {
            RestaurantList list = new RestaurantList();

            var query = from r in db.Restaurant
                        select new Restaurant
                        {
                            Id = r.ID,
                            Name = r.Name,
                            Address = r.Address,
                            Rating = r.Rating
                        };

            list.Item.AddRange(query.ToArray());
            return Task.FromResult(list);
        }

        public override Task<Restaurant> Get(RestaurantId request, ServerCallContext context)
        {
            var r = db.Restaurant.Find(request.Id);

            if (r == null)
                return Task.FromResult<Restaurant>(null);

            return Task.FromResult(new Restaurant
            {
                Id = r.ID,
                Name = r.Name,
                Address = r.Address,
                Rating = r.Rating
            });
        }

        public override Task<Empty> Insert(Restaurant requestData, ServerCallContext context)
        {
            db.Restaurant.Add(new ModelAccess.Restaurant
            {
                ID = requestData.Id,
                Name = requestData.Name,
                Address = requestData.Address,
                Rating = requestData.Rating
            });

            db.SaveChanges();
            return Task.FromResult(new Empty());
        }

        public override Task<Restaurant> Update(Restaurant requestData, ServerCallContext context)
        {
            var r = db.Restaurant.Find(requestData.Id);

            if (r == null)
                return Task.FromResult<Restaurant>(null);

            r.Name = requestData.Name;
            r.Address = requestData.Address;
            r.Rating = requestData.Rating;

            db.SaveChanges();
            return Task.FromResult(requestData);
        }

        public override Task<Empty> Delete(RestaurantId requestData, ServerCallContext context)
        {
            var r = db.Restaurant.Find(requestData.Id);

            if (r != null)
            {
                db.Restaurant.Remove(r);
                db.SaveChanges();
            }

            return Task.FromResult(new Empty());
        }
    }
}
