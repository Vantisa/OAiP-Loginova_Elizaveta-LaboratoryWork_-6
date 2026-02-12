using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;

namespace t2._5
{
    public partial class MainWindow : Window
    {
        private Random random = new Random();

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
                    ResultTextBlock.Text = "Ошибка: введите размеры матрицы";
                    return;
                }

                int[] dimensions = input.Split(new char[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                                       .Select(s => int.Parse(s))
                                       .ToArray();

                if (dimensions.Length < 2)
                {
                    ResultTextBlock.Text = "Ошибка: введите два числа";
                    return;
                }

                int rows = dimensions[0];
                int cols = dimensions[1];

                if (rows <= 0 || cols <= 0)
                {
                    ResultTextBlock.Text = "Ошибка:числа должны быть положительными";
                    return;
                }

                if (rows > 50 || cols > 50)
                {
                    ResultTextBlock.Text = "Ошибка: максимальный размер 50x50";
                    return;
                }

                int[,] originalMatrix = new int[rows, cols];
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        originalMatrix[i, j] = random.Next(-50, 51);
                    }
                }

                int[,] rotatedMatrix = RotateMatrixCounterClockwise(originalMatrix, rows, cols);

                StringBuilder result = new StringBuilder();

                result.AppendLine(FormatMatrix(originalMatrix, rows, cols));
                result.AppendLine();
                result.AppendLine(FormatMatrix(rotatedMatrix, cols, rows));

                ResultTextBlock.Text = result.ToString();
                ResultTextBlock.TextWrapping = TextWrapping.NoWrap;
                ResultTextBlock.FontSize = CalculateFontSize(rows, cols); 
                ResultTextBlock.HorizontalAlignment = HorizontalAlignment.Left;
                ResultTextBlock.VerticalAlignment = VerticalAlignment.Top;

                AdaptWindowSize(rows, cols);
            }
            catch (FormatException)
            {
                ResultTextBlock.Text = "Ошибка: числа некорректные";
                ResultTextBlock.FontSize = 18;
                ResultTextBlock.TextWrapping = TextWrapping.Wrap;
            }
            catch (Exception ex)
            {
                ResultTextBlock.Text = $"Ошибка: {ex.Message}";
                ResultTextBlock.FontSize = 18;
                ResultTextBlock.TextWrapping = TextWrapping.Wrap;
            }
        }

        private double CalculateFontSize(int rows, int cols)
        {
            int maxDimension = Math.Max(rows, cols);

            if (maxDimension <= 10)
                return 16;
            else if (maxDimension <= 15)
                return 14;
            else if (maxDimension <= 20)
                return 12;
            else if (maxDimension <= 25)
                return 10;
            else if (maxDimension <= 30)
                return 9;
            else if (maxDimension <= 40)
                return 8;
            else
                return 7;
        }

        private void AdaptWindowSize(int rows, int cols)
        {
            int maxDimension = Math.Max(rows, cols);

            int charWidth = (int)(ResultTextBlock.FontSize * 0.6);
            int charHeight = (int)(ResultTextBlock.FontSize * 1.5);

            int maxNumberLength = 4;
            int matrixWidth = cols * (maxNumberLength + 1) * charWidth + 100;
            int matrixHeight = (rows + cols + 5) * charHeight + 150;

            matrixWidth = Math.Max(600, Math.Min(1200, matrixWidth));
            matrixHeight = Math.Max(400, Math.Min(900, matrixHeight));

            this.Width = matrixWidth;
            this.Height = matrixHeight;

            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        private int[,] RotateMatrixCounterClockwise(int[,] matrix, int rows, int cols)
        {
            int[,] rotated = new int[cols, rows];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    rotated[cols - 1 - j, i] = matrix[i, j];
                }
            }

            return rotated;
        }

        private string FormatMatrix(int[,] matrix, int rows, int cols)
        {
            StringBuilder sb = new StringBuilder();

            int maxLength = 0;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    maxLength = Math.Max(maxLength, matrix[i, j].ToString().Length);
                }
            }

            for (int i = 0; i < rows; i++)
            {
                sb.Append("[");
                for (int j = 0; j < cols; j++)
                {
                    sb.Append(matrix[i, j].ToString().PadLeft(maxLength));

                    if (j < cols - 1)
                        sb.Append(", ");
                }
                sb.AppendLine("]");
            }

            return sb.ToString();
        }
    }
}