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

namespace _2._1
{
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
                if (string.IsNullOrWhiteSpace(Number1TextBox.Text) || string.IsNullOrWhiteSpace(Number2TextBox.Text) || string.IsNullOrWhiteSpace(Number3TextBox.Text))
                {
                    ResultTextBlock.Text = "Заполните все поля!";
                    return;
                }

                double num1 = double.Parse(Number1TextBox.Text);
                double num2 = double.Parse(Number2TextBox.Text);
                double num3 = double.Parse(Number3TextBox.Text);

                double max = num1;

                if (num2 > max)
                    max = num2;

                if (num3 > max)
                    max = num3;

                ResultTextBlock.Text = max.ToString();
            }
            catch (FormatException)
            {
                ResultTextBlock.Text = "Ошибка! Введите числа";
            }
            catch (OverflowException)
            {
                ResultTextBlock.Text = "Число вне допустимого диапазона!";
            }
            catch (Exception ex)
            {
                ResultTextBlock.Text = $"Ошибка: {ex.Message}";
            }
        }
        }
}
