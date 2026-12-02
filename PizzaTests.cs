using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProjectA_OOP;
using System;

namespace ProjectA_OOP.Tests
{
    [TestClass]
    public class PizzaTests
    {
        [TestMethod]
        public void Constructor_ValidParameters_ShouldSetPropertiesCorrectly()
        {
            // arrange & act
            Pizza pizza = new Pizza("Маргарита", PizzaSize.Medium, 220m);

            // assert
            Assert.AreEqual("Маргарита", pizza.Title);
            Assert.AreEqual(PizzaSize.Medium, pizza.Size);
            Assert.AreEqual(220m, pizza.Price);
        }

        [TestMethod]
        public void Price_NegativeValue_ShouldThrowArgumentException()
        {
            Pizza pizza = new Pizza("Пепероні", PizzaSize.Large, 300m);

            try
            {
                pizza.Price = -50m;
                Assert.Fail("Мав вилетіти виняток при від'ємній ціні!");
            }
            catch (ArgumentException)
            {
                
            }
        }

        [TestMethod]
        public void GetDescription_ValidPizza_ShouldReturnFormattedString()
        {
            Pizza pizza = new Pizza("Чотири сири", PizzaSize.Large, 350m);
            string desc = pizza.GetDescription();

            Assert.IsTrue(desc.Contains("Чотири сири"));
            Assert.IsTrue(desc.Contains("350"));
        }
    }
}
