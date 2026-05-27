using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_ex2_pizzeria_nr4
{
    internal class Topping
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public Topping(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
    }
}
