using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SippaPOS.Models
{
    public class Order
    {
        public List<CartItem> Items { get; set; }
        public double Total { get; set; }
        public DateTime Date { get; set; }
    }
}
