using System.Drawing;
using System.Windows.Forms;

namespace MatrixApp
{
    partial class Form1
    {
        private NumericUpDown txtRows, txtCols;
        private TextBox txtOriginal, txtResult;
        private Label lblMetrics;

        private void InitializeComponent()
        {
            txtRows = new NumericUpDown { Minimum = 1, Maximum = 100, Value = 4, Location = new Point(105, 15), Width = 65 };
            txtCols = new NumericUpDown { Minimum = 1, Maximum = 100, Value = 4, Location = new Point(265, 15), Width = 65 };
            txtOriginal = new TextBox { Location = new Point(15, 105), Size = new Size(420, 290), Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false, Font = new Font("Consolas", 11) };
            txtResult = new TextBox { Location = new Point(450, 105), Size = new Size(420, 290), Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false, Font = new Font("Consolas", 11) };
            lblMetrics = new Label { Location = new Point(15, 410), Size = new Size(855, 120), Font = new Font("Segoe UI", 10) };
            Button generate = new Button { Text = "Заполнить", Location = new Point(15, 45), Size = new Size(145, 30) };
            Button before = new Button { Text = "До оптимизации", Location = new Point(175, 45), Size = new Size(170, 30) };
            Button after = new Button { Text = "После оптимизации", Location = new Point(360, 45), Size = new Size(180, 30) };
            Button compare = new Button { Text = "Сравнить (10 запусков)", Location = new Point(555, 45), Size = new Size(220, 30) };
            generate.Click += Generate_Click;
            before.Click += Before_Click;
            after.Click += After_Click;
            compare.Click += Compare_Click;
            Controls.AddRange(new Control[] {
                new Label { Text = "Строки:", Location = new Point(15, 17), AutoSize = true },
                txtRows,
                new Label { Text = "Столбцы:", Location = new Point(180, 17), AutoSize = true },
                txtCols, generate, before, after, compare,
                new Label { Text = "Исходная матрица", Location = new Point(15, 85), AutoSize = true },
                new Label { Text = "Результат", Location = new Point(450, 85), AutoSize = true },
                txtOriginal, txtResult, lblMetrics
            });
            Text = "ПМ 03 — обработка матрицы";
            ClientSize = new Size(885, 540);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
        }
    }
}
