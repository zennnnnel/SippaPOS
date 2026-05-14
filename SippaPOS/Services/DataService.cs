using SippaPOS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SippaPOS.Services
{
    public static class DataService
    {
        public static List<Product> Products = new()
    {
        new Product { Name = "Espresso", Price = 120 },
        new Product { Name = "Latte", Price = 150 },
        new Product { Name = "Cappuccino", Price = 140 },
        new Product { Name = "Sandwich", Price = 100 }
    };

        public static List<CartItem> Cart = new();

        public static List<Order> Orders = new();

        public static double GetTotal()
        {
            return Cart.Sum(x => x.Price);
        }
    }
}
