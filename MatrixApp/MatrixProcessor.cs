using System;
using System.Text;

namespace MatrixApp
{
    public static class MatrixProcessor
    {
        // Исходная версия: два прохода.
        public static int[,] EnterPointBefore(int[,] input)
        {
            int[,] result = (int[,])input.Clone();
            int rows = result.GetLength(0), cols = result.GetLength(1);
            int min = result[0, 0], max = result[0, 0];
            int minRow = 0, maxRow = 0;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    if (result[i, j] < min)
                    {
                        min = result[i, j];
                        minRow = i;
                    }
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    if (result[i, j] > max)
                    {
                        max = result[i, j];
                        maxRow = i;
                    }
            SwapRows(result, minRow, maxRow);
            return result;
        }

        // Оптимизированная версия: один проход.
        public static int[,] EnterPoint(int[,] input)
        {
            int[,] result = (int[,])input.Clone();
            int rows = result.GetLength(0), cols = result.GetLength(1);
            int min = result[0, 0], max = result[0, 0];
            int minRow = 0, maxRow = 0;
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                {
                    int value = result[i, j];
                    if (value < min)
                    {
                        min = value;
                        minRow = i;
                    }
                    if (value > max)
                    {
                        max = value;
                        maxRow = i;
                    }
                }
            if (minRow != maxRow)
                SwapRows(result, minRow, maxRow);
            return result;
        }

        private static void SwapRows(int[,] data, int first, int second)
        {
            for (int j = 0; j < data.GetLength(1); j++)
            {
                int temp = data[first, j];
                data[first, j] = data[second, j];
                data[second, j] = temp;
            }
        }

        public static string MatrixToStringBefore(int[,] data)
        {
            string text = "";
            for (int i = 0; i < data.GetLength(0); i++)
            {
                for (int j = 0; j < data.GetLength(1); j++)
                    text += data[i, j].ToString().PadLeft(4);
                text += Environment.NewLine;
            }
            return text;
        }

        public static string MatrixToString(int[,] data)
        {
            StringBuilder text = new StringBuilder();
            int rows = data.GetLength(0), cols = data.GetLength(1);
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                    text.Append(data[i, j].ToString().PadLeft(4));
                text.AppendLine();
            }
            return text.ToString();
        }

        public static string RunBefore(int[,] input)
        {
            return MatrixToStringBefore(EnterPointBefore(input));
        }

        public static string RunAfter(int[,] input)
        {
            return MatrixToString(EnterPoint(input));
        }
    }
}
