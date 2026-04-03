using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using TKPIT;

namespace UnitTestProject
{
    [TestClass]
    public class UnitTest1
    {
        MainWindow _mainWindow = new MainWindow();

        // 1. Обычный тест (Normal)
        [TestMethod]
        public void TicketPrice_Normal_Distance100_Tickets2_Comfort1_1()
        {
            // Arrange
            double km = 100;
            int tickets = 2;
            double comfort = 1.1;

            // Act
            double result = _mainWindow.TotalCount(km, tickets, comfort);

            // Assert
            double expected = 100 * 8 * 2 * 1.1; // 1760
            Assert.AreEqual(expected, result, 0.001);
        }

        // 2. Граничный тест (Boundary) - минимальные значения
        [TestMethod]
        public void TicketPrice_Boundary_MinimumValues()
        {
            // Arrange
            double km = 0.1;
            int tickets = 1;
            double comfort = 1.0;

            // Act
            double result = _mainWindow.TotalCount(km, tickets, comfort);

            // Assert
            double expected = 0.1 * 8 * 1 * 1.0; // 0.8
            Assert.AreEqual(expected, result, 0.0001);
        }

        // 3. Граничный тест (Boundary) - максимальные значения
        [TestMethod]
        public void TicketPrice_Boundary_MaximumValues()
        {
            // Arrange
            double km = 10000;
            int tickets = 1000;
            double comfort = 1.3;

            // Act
            double result = _mainWindow.TotalCount(km, tickets, comfort);

            // Assert
            double expected = 10000 * 8 * 1000 * 1.3; // 104,000,000
            Assert.AreEqual(expected, result, 0.001);
        }

        // 4. Негативный тест (Negative) - нулевое расстояние
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TicketPrice_Negative_ZeroDistance_ThrowsException()
        {
            _mainWindow.TotalCount(0, 1, 1.0);
        }

        // 5. Негативный тест (Negative) - отрицательное количество билетов
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TicketPrice_Negative_NegativeTickets_ThrowsException()
        {
            _mainWindow.TotalCount(100, -5, 1.0);
        }

        // 6. Комбинаторный тест (Combinatorial) - все классы комфорта
        [TestMethod]
        public void TicketPrice_Combination_AllComfortTypes()
        {
            // Arrange
            double km = 100;
            int tickets = 1;

            // Act & Assert
            Assert.AreEqual(800, _mainWindow.TotalCount(km, tickets, 1.0), 0.001);  // Эконом
            Assert.AreEqual(880, _mainWindow.TotalCount(km, tickets, 1.1), 0.001);  // Комфорт
            Assert.AreEqual(960, _mainWindow.TotalCount(km, tickets, 1.2), 0.001);  // Бизнес
            Assert.AreEqual(1040, _mainWindow.TotalCount(km, tickets, 1.3), 0.001); // Люкс
        }

        // 7. Тест на корректность формулы (Formula correctness)
        [TestMethod]
        public void TicketPrice_Formula_LinearDependence()
        {
            // Arrange
            int tickets = 1;
            double comfort = 1.0;

            // Act
            double result100 = _mainWindow.TotalCount(100, tickets, comfort);
            double result200 = _mainWindow.TotalCount(200, tickets, comfort);

            // Assert - при увеличении расстояния в 2 раза, результат увеличивается в 2 раза
            Assert.AreEqual(result100 * 2, result200, 0.001);
        }
    }
}