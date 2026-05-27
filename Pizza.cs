using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_ex2_pizzeria_nr4
{
    internal class Pizza
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public List<Topping> Toppings { get; set; }

        public Pizza(string name, decimal price)
        {
            Name = name;
            Price = price;
            Toppings = new List<Topping>();
        }

        public void AddTopping(Topping topping)
        {
            Toppings.Add(topping);
        }

        public decimal PizzaPrice()
        {
            decimal toppingsSum = 0;
            foreach (var topping in Toppings)
            {
                toppingsSum += topping.Price;
            }
            decimal totalPrice = Price + toppingsSum;

            return totalPrice;
        }

        public void ShowPizza()
        {
            Console.WriteLine($"Pizza: {Name} (Basic price: {Price} zł)");
            if (Toppings.Count > 0)
            {
                Console.WriteLine("Toppings:");
                foreach (var topping in Toppings)
                {
                    Console.WriteLine($"- {topping.Name}: {topping.Price} zł");
                }
            }

            Console.WriteLine($"/// Pizza total: {PizzaPrice()} zł \n");
        }
    }
}
