using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;

namespace t2._4
{
    public partial class MainWindow : Window
    {
        private List<double[]> matrixRows = new List<double[]>();
        private int currentRowIndex = 0;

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
                    ResultTextBlock.Text = "Ошибка: введите строку массива";
                    return;
                }

                input = input.Trim('(', ')');

                double[] row = input.Split(',')
                                  .Select(s => s.Trim())
                                  .Where(s => !string.IsNullOrEmpty(s))
                                  .Select(s => double.Parse(s, CultureInfo.InvariantCulture))
                                  .ToArray();

                if (row.Length == 0)
                {
                    ResultTextBlock.Text = "Ошибка: строка не может быть пустой";
                    return;
                }

                if (matrixRows.Count > 0 && row.Length != matrixRows[0].Length)
                {
                    ResultTextBlock.Text = $"Ошибка: количество элементов должно быть {matrixRows[0].Length}";
                    return;
                }

                matrixRows.Add(row);
                currentRowIndex++;

                Number1TextBox.Clear();
            }
            catch (FormatException)
            {
                ResultTextBlock.Text = "Ошибка: введите корректные числа";
            }
            catch (Exception ex)
            {
                ResultTextBlock.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void FindMaxButton2_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (matrixRows.Count == 0)
                {
                    ResultTextBlock.Text = "Ошибка: добавьте хотя бы одну строку матрицы";
                    return;
                }

                int m = matrixRows.Count;
                int n = matrixRows[0].Length;

                double[,] matrix = new double[m, n];
                for (int i = 0; i < m; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        matrix[i, j] = matrixRows[i][j];
                    }
                }

                double[] maxInRows = new double[m];
                int[] maxIndicesInRows = new int[m];

                for (int i = 0; i < m; i++)
                {
                    double max = matrix[i, 0];
                    int maxIndex = 0;

                    for (int j = 1; j < n; j++)
                    {
                        if (matrix[i, j] > max)
                        {
                            max = matrix[i, j];
                            maxIndex = j;
                        }
                    }
                    maxInRows[i] = max;
                    maxIndicesInRows[i] = maxIndex;
                }

                double minOfMax = maxInRows[0];
                int minOfMaxRowIndex = 0;

                for (int i = 1; i < m; i++)
                {
                    if (maxInRows[i] < minOfMax)
                    {
                        minOfMax = maxInRows[i];
                        minOfMaxRowIndex = i;
                    }
                }
                StringBuilder result = new StringBuilder();

                result.AppendLine($"Число: {minOfMax:F2} [{minOfMaxRowIndex + 1}, {maxIndicesInRows[minOfMaxRowIndex] + 1}]");

                ResultTextBlock.Text = result.ToString();
                ResultTextBlock.TextWrapping = TextWrapping.Wrap;

                matrixRows.Clear();
                currentRowIndex = 0;
            }
            catch (Exception ex)
            {
                ResultTextBlock.Text = $"Ошибка: {ex.Message}";
            }
        }
    }
}