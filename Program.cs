using System;
using System.Collections.Generic;

namespace oop_ex2_pizzeria_nr4;

class Program
{
    static void Main(string[] args)
    {
        Customer customer = new Customer("Adam", "Smith", "Przygodzka 43, Jaworzno", "503784580", "adam.smith2006@gmail.com");
        customer.ShowCustomer();

        Topping cheese = new Topping("Cheese", 3m);
        Topping mushrooms = new Topping("Mushrooms", 3m);
        Topping ham = new Topping("Ham", 5m);

        Pizza pizza1 = new Pizza("Margarita", 25m);
        Pizza pizza2 = new Pizza("Caprisiosa", 31m);

        pizza1.AddTopping(ham);
        pizza1.AddTopping(mushrooms);
        pizza2.AddTopping(cheese);

        Order order1 = new Order(customer);
        order1.AddPizza(pizza1);
        order1.AddPizza(pizza2);

        order1.ShowOrder();
    }
}
