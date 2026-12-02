using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProjectA_OOP;

namespace ProjectA_OOP.Tests
{
    [TestClass]
    public class PizzeriaTests
    {
        [TestMethod]
        public void AddPizzaToMenu_NewPizza_ShouldIncreaseMenuCount()
        {
            Pizzeria pizzeria = new Pizzeria("Bella Napoli", "вул. Хрещатик, 10");
            Pizza pizza = new Pizza("Діабло", PizzaSize.Medium, 260m);

            pizzeria.AddPizzaToMenu(pizza);

            Assert.AreEqual(1, pizzeria.Menu.Count);
        }

        [TestMethod]
        public void CreateOrder_ValidClientAndChef_ShouldAddOrderToPizzeria()
        {
            Pizzeria pizzeria = new Pizzeria("Bella Napoli", "вул. Хрещатик, 10");
            Customer client = new Customer(1, "Іван", "+380501234567");
            Pizzaiolo chef = new Pizzaiolo(1, "Антоніо", 7);

            Order createdOrder = pizzeria.CreateOrder(client, chef);

            Assert.IsNotNull(createdOrder);
            Assert.AreEqual(1, pizzeria.Orders.Count);
        }

        [TestMethod]
        public void GetTotalRevenue_DeliveredOrders_ShouldCalculateOnlyDeliveredSum()
        {
            Pizzeria pizzeria = new Pizzeria("Bella Napoli", "вул. Хрещатик, 10");
            Customer client = new Customer(1, "Іван", "+380501234567");
            Pizzaiolo chef = new Pizzaiolo(1, "Антоніо", 7);

            Order order1 = pizzeria.CreateOrder(client, chef);
            order1.AddItem(new Pizza("Маргарита", PizzaSize.Medium, 200m));
            order1.ChangeStatus(OrderStatus.Delivered);

            Order order2 = pizzeria.CreateOrder(client, chef);
            order2.AddItem(new Pizza("Пепероні", PizzaSize.Large, 300m));
            order2.ChangeStatus(OrderStatus.Cancelled); 

            decimal revenue = pizzeria.GetTotalRevenue();

            Assert.AreEqual(200m, revenue);
        }
    }
}
