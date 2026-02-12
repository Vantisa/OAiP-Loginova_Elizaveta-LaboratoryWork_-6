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

namespace t2._6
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
                if (string.IsNullOrEmpty(Number2TextBox.Text) ||
                    string.IsNullOrEmpty(Number3TextBox.Text))
                {
                    ResultTextBlock.Text = "Ошибка: заполните все поля";
                    return;
                }

                if (!int.TryParse(Number2TextBox.Text.Trim(), out int minutes))
                {
                    ResultTextBlock.Text = "Ошибка: продолжительность должна быть целым числом";
                    return;
                }

                if (!double.TryParse(Number3TextBox.Text.Trim(), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out double rate))
                {
                    if (!double.TryParse(Number3TextBox.Text.Trim(), NumberStyles.Float,
                        CultureInfo.GetCultureInfo("ru-RU"), out rate))
                    {
                        ResultTextBlock.Text = "Ошибка: стоимость должна быть числом";
                        return;
                    }
                }

                if (minutes <= 0)
                {
                    ResultTextBlock.Text = "Ошибка: продолжительность должна быть положительной";
                    return;
                }

                if (rate <= 0)
                {
                    ResultTextBlock.Text = "Ошибка: стоимость должна быть положительной";
                    return;
                }

                var call = new { first = minutes, second = rate };
                double cost = call.first * call.second;

                ResultTextBlock.Text = $"Стоимость разговора: {cost:F2} руб.";
            }
            catch (Exception ex)
            {
                ResultTextBlock.Text = $"Ошибка: {ex.Message}";
            }
        }
    }
}