using System;
using System.Collections.Generic;
using System.Globalization;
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

namespace t2._3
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

        private void FindMaxButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string input = Number1TextBox.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    ResultTextBlock.Text = "Ошибка: введите массив чисел";
                    return;
                }

                double[] array = input.Split(',')
                                  .Select(s => s.Trim())
                                  .Where(s => !string.IsNullOrEmpty(s))
                                  .Select(s => double.Parse(s, CultureInfo.InvariantCulture))
                                  .ToArray();

                if (array.Length == 0)
                {
                    ResultTextBlock.Text = "Ошибка: массив не может быть пустым";
                    return;
                }

                bool isIncreasing = true;

                for (int i = 1; i < array.Length; i++)
                {
                    if (array[i] <= array[i - 1])
                    {
                        isIncreasing = false;
                        break;
                    }
                }

                if (isIncreasing)
                {
                    ResultTextBlock.Text = "Массив является строго возрастающим";
                }
                else
                {
                    ResultTextBlock.Text = "Массив НЕ является строго возрастающим";
                }
            }
            catch (FormatException)
            {
                ResultTextBlock.Text = "Ошибка: введите корректные числа";
            }
        }
    }
}
