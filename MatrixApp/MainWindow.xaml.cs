using System;
using System.Windows;

namespace MatrixApp
{
    public partial class MainWindow : Window
    {
        private int[,] matrix;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Generate_Click(object sender, RoutedEventArgs e)
        {
            int rows, cols;
            if (!int.TryParse(txtRows.Text, out rows) ||
                !int.TryParse(txtCols.Text, out cols) ||
                rows < 1 || cols < 2 || rows > 100 || cols > 100)
            {
                MessageBox.Show("Введите от 1 до 100 строк и от 2 до 100 столбцов.");
                return;
            }

            matrix = new int[rows, cols];
            Random random = new Random();

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    matrix[i, j] = random.Next(1, 100);

            txtOriginal.Text = MatrixToString(matrix);
            txtResult.Clear();
        }

        public static int[,] DoubleColumn(int[,] input)
        {
            int[,] result = (int[,])input.Clone();
            int rows = result.GetLength(0);
            int cols = result.GetLength(1);
            int min = result[0, 0];
            int max = result[0, 0];
            int minCol = 0;
            int maxCol = 0;

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    if (result[i, j] < min)
                    {
                        min = result[i, j];
                        minCol = j;
                    }

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    if (result[i, j] > max)
                    {
                        max = result[i, j];
                        maxCol = j;
                    }

            // Копируем столбец с минимумом на место столбца с максимумом.
            for (int i = 0; i < rows; i++)
                result[i, maxCol] = result[i, minCol];

            return result;
        }

        private void Process_Click(object sender, RoutedEventArgs e)
        {
            if (matrix == null)
            {
                MessageBox.Show("Сначала заполните матрицу.");
                return;
            }

            txtResult.Text = MatrixToString(DoubleColumn(matrix));
        }

        private string MatrixToString(int[,] data)
        {
            string text = "";
            for (int i = 0; i < data.GetLength(0); i++)
            {
                for (int j = 0; j < data.GetLength(1); j++)
                    text += data[i, j].ToString().PadLeft(4);

                text += "\n";
            }
            return text;
        }
    }
}
