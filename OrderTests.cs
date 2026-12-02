using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProjectA_OOP;

namespace ProjectA_OOP.Tests
{
    [TestClass]
    public class OrderTests
    {
        [TestMethod]
        public void CalculateTotalPrice_MultiplePizzas_ShouldReturnCorrectSum()
        {
            Customer client = new Customer(1, "Олександр", "+380991112233");
            Pizzaiolo chef = new Pizzaiolo(1, "Маріо", 5);
            Order order = new Order(101, client, chef);

            order.AddItem(new Pizza("Маргарита", PizzaSize.Small, 180m));
            order.AddItem(new Pizza("Гавайська", PizzaSize.Large, 270m));

            decimal total = order.CalculateTotalPrice();

            Assert.AreEqual(450m, total);
        }

        [TestMethod]
        public void ChangeStatus_ValidStatus_ShouldUpdateOrderStatus()
        {
            Customer client = new Customer(1, "Олена", "+380671112233");
            Pizzaiolo chef = new Pizzaiolo(1, "Луїджі", 3);
            Order order = new Order(102, client, chef);

            order.ChangeStatus(OrderStatus.Cooking);

            Assert.AreEqual(OrderStatus.Cooking, order.Status);
        }
    }
}
