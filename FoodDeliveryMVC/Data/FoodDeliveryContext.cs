using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FoodDeliveryMVC.Models;

namespace FoodDeliveryMVC.Data
{
    public class FoodDeliveryContext : DbContext
    {
        public FoodDeliveryContext (DbContextOptions<FoodDeliveryContext> options)
            : base(options)
        {
        }

        public DbSet<FoodDeliveryMVC.Models.Customer> Customer { get; set; } = default!;
        public DbSet<FoodDeliveryMVC.Models.Restaurant> Restaurant { get; set; } = default!;
        public DbSet<FoodDeliveryMVC.Models.Dish> Dish { get; set; } = default!;
        public DbSet<FoodDeliveryMVC.Models.Order> Order { get; set; } = default!;
        public DbSet<FoodDeliveryMVC.Models.OrderItem> OrderItem { get; set; } = default!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>().ToTable("[Order]");
            modelBuilder.Entity<OrderItem>().ToTable("OrderItem");

            base.OnModelCreating(modelBuilder);
        }
    }
}
