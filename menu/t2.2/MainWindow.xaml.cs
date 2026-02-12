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

namespace t2_2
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
                double x = double.Parse(Number1TextBox.Text)

                double numerator = 1.0;
                double denominator = 1.0;

                for (int power = 1; power <= 7; power++)
                {
                    int a = (int)Math.Pow(2, power);
                    numerator *= (x - a);
                    denominator *= (x - (a - 1));
                }

                double result = numerator / denominator;
                ResultTextBlock.Text = result.ToString("F4");
            }
            catch (FormatException)
            {
                ResultTextBlock.Text = "Ошибка: введите число";
            }
            catch (DivideByZeroException)
            {
                ResultTextBlock.Text = "Ошибка: деление на ноль";
            }
        }
    }
}
