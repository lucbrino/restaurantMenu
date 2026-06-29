using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Models
{
    public class Order
    {
        public int Id { get; set; }

        public List<Dish> Items { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalPrice { get; set; }

        public Order(int id, string customerName, List<Dish> items)
        {
            Id = id;
            CustomerName = customerName;
            Items = items;

            TotalPrice = 0;
            foreach (var dish in items)
            {
                TotalPrice += dish.Price;
            }
        }
    }    
}
