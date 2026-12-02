using System;

namespace ProjectA_OOP
{
    public class Customer
    {
        private string _name;
        private string _phone;

        public int Id { get => throw new NotImplementedException(); private set => throw new NotImplementedException(); }
        public string Name { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string Phone { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public int BonusPoints { get => throw new NotImplementedException(); private set => throw new NotImplementedException(); }

        public Customer(int id, string name, string phone)
        {
            throw new NotImplementedException();
        }

        public void AddBonusPoints(decimal orderAmount)
        {
            throw new NotImplementedException();
        }
    }
}
