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
using _2._1;
using t2._2;
using t2._3;
using t2._4;
using t2._5;
using t2._6;
namespace menu
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void OpenProject1(object sender, RoutedEventArgs e)
        {
            try
            {
                var projectWindow = new _2._1.MainWindow();
                projectWindow.Show();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии проекта 2.1: {ex.Message}\n\n" +
                               "Убедитесь, что проект добавлен в ссылки!",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenProject2(object sender, RoutedEventArgs e)
        {
            try
            {
                var projectWindow = new t2_2.MainWindow();
                projectWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии проекта 2.5: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenProject3(object sender, RoutedEventArgs e)
        {
            try
            {
                var projectWindow = new t2._3.MainWindow();
                projectWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии проекта 2.3: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenProject4(object sender, RoutedEventArgs e)
        {
            try
            {
                var projectWindow = new t2._4.MainWindow();
                projectWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии проекта 2.4: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenProject5(object sender, RoutedEventArgs e)
        {
            try
            {
                var projectWindow = new t2._5.MainWindow();
                projectWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии проекта 2.5: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenProject6(object sender, RoutedEventArgs e)
        {
            try
            {
                var projectWindow = new t2._6.MainWindow();
                projectWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии проекта 2.6: {ex.Message}",
                               "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}