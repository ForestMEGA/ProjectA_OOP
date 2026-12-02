using System;
using System.Collections.Generic;

namespace ProjectA_OOP
{
    public class Order
    {
        private List<IOrderable> _items;

        public int OrderId { get => throw new NotImplementedException(); private set => throw new NotImplementedException(); }
        public DateTime CreatedAt { get => throw new NotImplementedException(); private set => throw new NotImplementedException(); }
        public OrderStatus Status { get => throw new NotImplementedException(); private set => throw new NotImplementedException(); }
        public Customer Client { get => throw new NotImplementedException(); private set => throw new NotImplementedException(); }
        public Pizzaiolo Chef { get => throw new NotImplementedException(); private set => throw new NotImplementedException(); }
        public List<IOrderable> Items { get => throw new NotImplementedException(); }

        public Order(int orderId, Customer client, Pizzaiolo chef)
        {
            throw new NotImplementedException();
        }

        public void AddItem(IOrderable item)
        {
            throw new NotImplementedException();
        }

        public decimal CalculateTotalPrice()
        {
            throw new NotImplementedException();
        }

        public void ChangeStatus(OrderStatus newStatus)
        {
            throw new NotImplementedException();
        }
    }
}

