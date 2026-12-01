using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace MatrixApp
{
    public partial class Form1 : Form
    {
        private int[,] matrix;

        public Form1()
        {
            InitializeComponent();
        }

        private void Generate_Click(object sender, EventArgs e)
        {
            int rows = (int)txtRows.Value, cols = (int)txtCols.Value;
            matrix = new int[rows, cols];
            Random random = new Random(123);
            for (int i = 0; i < rows; i++)
                for (int j = 0; j < cols; j++)
                    matrix[i, j] = random.Next(1, 100);
            txtOriginal.Text = MatrixProcessor.MatrixToString(matrix);
            txtResult.Clear();
            lblMetrics.Text = "";
        }

        private bool CheckMatrix()
        {
            if (matrix != null) return true;
            MessageBox.Show("Сначала заполните матрицу.");
            return false;
        }

        private void Before_Click(object sender, EventArgs e)
        {
            if (!CheckMatrix()) return;
            txtResult.Text = MatrixProcessor.RunBefore(matrix);
            lblMetrics.Text = "Выполнена исходная версия.";
        }

        private void After_Click(object sender, EventArgs e)
        {
            if (!CheckMatrix()) return;
            txtResult.Text = MatrixProcessor.RunAfter(matrix);
            lblMetrics.Text = "Выполнена оптимизированная версия.";
        }

        private static (double time, double cpu, double bytes) Measure(
            Func<int[,], string> action, int[,] input, int repeats)
        {
            using (Process process = Process.GetCurrentProcess())
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                TimeSpan cpuStart = process.TotalProcessorTime;
                long allocated = GC.GetAllocatedBytesForCurrentThread();
                Stopwatch timer = Stopwatch.StartNew();
                string output = null;
                for (int i = 0; i < repeats; i++)
                    output = action(input);
                timer.Stop();
                long bytes = GC.GetAllocatedBytesForCurrentThread() - allocated;
                TimeSpan cpu = process.TotalProcessorTime - cpuStart;
                GC.KeepAlive(output);
                return (timer.Elapsed.TotalMilliseconds / repeats,
                    cpu.TotalMilliseconds / repeats, (double)bytes / repeats);
            }
        }

        private void Compare_Click(object sender, EventArgs e)
        {
            if (!CheckMatrix()) return;
            string before = MatrixProcessor.RunBefore(matrix);
            string after = MatrixProcessor.RunAfter(matrix);
            if (before != after)
            {
                MessageBox.Show("Результаты версий не совпадают!");
                return;
            }
            const int repeats = 10;
            var a = Measure(MatrixProcessor.RunBefore, matrix, repeats);
            var b = Measure(MatrixProcessor.RunAfter, matrix, repeats);
            txtResult.Text = after;
            lblMetrics.Text =
                $"Среднее за {repeats} запусков; результаты совпадают.\r\n" +
                $"Время: {a.time:F3} → {b.time:F3} мс\r\n" +
                $"CPU (процессорное время процесса): {a.cpu:F3} → {b.cpu:F3} мс\r\n" +
                $"Выделено в текущем потоке: {a.bytes:N0} → {b.bytes:N0} байт\r\n" +
                (a.time > 0 ? $"Снижение времени: {(a.time - b.time) / a.time * 100:F1}%" : "");
        }
    }
}
