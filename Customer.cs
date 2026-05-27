using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_ex2_pizzeria_nr4
{
    internal class Customer
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public Customer(string name, string surname, string address, string phone, string email)
        {
            Name = name;
            Surname = surname;
            Address = address;
            Phone = phone;
            Email = email;
        }

        public void ShowCustomer()
        {
            Console.WriteLine(
                $"Name: {Name}\nSurname: {Surname}\nAddress: {Address} \nPhone: {Phone} \nEmail: {Email} \n");
        }
    }
}
