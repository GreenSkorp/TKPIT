using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TKPIT
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private double x,z;
        private int y;
        private void Count_Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Jorney.Text))
                    throw new Exception("Введите расстояние");

                if (string.IsNullOrWhiteSpace(Ticket_Count.Text))
                    throw new Exception("Введите количество билетов");

                
                if (!double.TryParse(Jorney.Text, out x))
                    throw new Exception("Введите корректное расстояние");

                if (!int.TryParse(Ticket_Count.Text, out y))
                    throw new Exception("Введите корректное целочисленное количество билетов");

                
                if (double.IsNaN(x) || double.IsInfinity(x))
                    throw new Exception("Расстояние содержит некорректное значение");

                if (x <= 0)
                    throw new ArgumentException("Расстояние должно быть больше нуля");

                if (y <= 0)
                    throw new ArgumentException("Количество билетов должно быть больше нуля");

                if (Rad1.IsChecked == true) z = 1;
                else if (Rad2.IsChecked == true) z = 1.1;
                else if (Rad3.IsChecked == true) z = 1.2;
                else z = 1.3;

                double res = TotalCount(x, y, z);

                if (double.IsNaN(res) || double.IsInfinity(res))
                    throw new Exception("Результат вычисления не определен");

                TotalResult.Text = res.ToString("F3");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                TotalResult.Text = "Ошибка";

            }
        }

        /// <summary>
        /// Вычисляет общую стоимость билетов: расстояние * 8 * количество билетов * коэффициент комфортабельности
        /// </summary>
        /// <param name="km">Расстояние поездки в километрах. Должно быть положительным числом</param>
        /// <param name="count">Количество билетов. Должно быть положительным целым числом</param>
        /// <param name="komfort">Коэффициент комфорта (1.0 - Плацкарт, 1.1 - Купе, 1.2 - Полулюкс, 1.3 - Люкс)</param>
        /// <returns>Общая стоимость билетов в рублях</returns>
        /// <exception cref="ArgumentException">Выбрасывается, если km <= 0, count <= 0, или km равно NaN/Infinity</exception>
        public double TotalCount(double km, int count, double komfort)
        {
            if (double.IsNaN(km) || double.IsInfinity(km))
                throw new ArgumentException("Расстояние содержит некорректное значение");

            if (km <= 0)
                throw new ArgumentException("Расстояние должно быть больше нуля");

            if (count <= 0)
                throw new ArgumentException("Количество билетов должно быть больше нуля");

            return km * 8 * count * komfort;
        }

        private void Clear_button_Click(object sender, RoutedEventArgs e)
        {
            Jorney.Text = "";
            Ticket_Count.Text = "";
            TotalResult.Text = "";
            Rad1.IsChecked = true;
        }
    }
}
