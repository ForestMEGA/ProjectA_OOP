using System;

namespace ProjectA_OOP
{
    public class Pizza : IOrderable
    {
        private string _title;
        private decimal _price;

        public string Title
        {
            get => throw new NotImplementedException();
            set => throw new NotImplementedException();
        }

        public decimal Price
        {
            get => throw new NotImplementedException();
            set => throw new NotImplementedException();
        }

        public PizzaSize Size
        {
            get => throw new NotImplementedException();
            set => throw new NotImplementedException();
        }

        public Pizza(string title, PizzaSize size, decimal price)
        {
            throw new NotImplementedException();
        }

        public string GetDescription()
        {
            throw new NotImplementedException();
        }
    }
}
