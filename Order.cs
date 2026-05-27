using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_ex2_pizzeria_nr4
{
    internal class Order
    {
        public Customer Customer { get; set; }
        public List<Pizza> Pizzas { get; set; }

        public Order(Customer customer)
        {
            Customer = customer;
            Pizzas = new List<Pizza>();
        }

        public void AddPizza(Pizza pizza)
        {
            Pizzas.Add(pizza);
        }

        public decimal OrderPrice()
        {
            decimal totalOrderPrice = 0;
            foreach (var pizza in Pizzas)
            {
                totalOrderPrice += pizza.PizzaPrice();
            }

            return totalOrderPrice;
        }

        public void ShowOrder()
        {
            Console.WriteLine("Order summary");
            Console.WriteLine($"/// Customer: {Customer.Name} {Customer.Surname} \n");
            foreach (var pizza in Pizzas)
            {
                pizza.ShowPizza();
            }
            Console.WriteLine($"/// Total order price {OrderPrice()} zł \n");
        }
    }
}
