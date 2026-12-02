using System;
using System.Collections.Generic;

namespace ProjectA_OOP
{
    public class Pizzeria
    {
        private List<Pizza> _menu;
        private List<Customer> _customers;
        private List<Pizzaiolo> _staff;
        private List<Order> _orders;

        public string Name { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string Address { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public List<Pizza> Menu { get => throw new NotImplementedException(); }
        public List<Customer> Customers { get => throw new NotImplementedException(); }
        public List<Pizzaiolo> Staff { get => throw new NotImplementedException(); }
        public List<Order> Orders { get => throw new NotImplementedException(); }

        public Pizzeria(string name, string address)
        {
            throw new NotImplementedException();
        }

        public void AddPizzaToMenu(Pizza pizza)
        {
            throw new NotImplementedException();
        }

        public void RegisterCustomer(Customer customer)
        {
            throw new NotImplementedException();
        }

        public void HirePizzaiolo(Pizzaiolo chef)
        {
            throw new NotImplementedException();
        }

        public Order CreateOrder(Customer customer, Pizzaiolo chef)
        {
            throw new NotImplementedException();
        }

        public decimal GetTotalRevenue()
        {
            throw new NotImplementedException();
        }
    }
}
