using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Numrical_App
{
    public partial class Gauss : UserControl
    {
        public Gauss()
        {
            InitializeComponent();
        }

        private double[] ParseSingleEquation(string equation, int numVariables)
        {
            string clean = equation.Replace(" ", "");
            var parts = clean.Split('=');
            if (parts.Length != 2)
                throw new Exception("المعادلة غير صحيحة");

            string left = parts[0];
            string right = parts[1];
            MatchCollection matches = Regex.Matches(left, @"([+-]?\d*\.?\d*)x(\d+)");
            double[] row = new double[numVariables + 1];

            foreach (Match match in matches)
            {
                string coefStr = match.Groups[1].Value;
                int index = int.Parse(match.Groups[2].Value) - 1;

                double coef;
                if (string.IsNullOrEmpty(coefStr) || coefStr == "+")
                    coef = 1;
                else if (coefStr == "-")
                    coef = -1;
                else
                    coef = double.Parse(coefStr);

                row[index] = coef;
            }

            row[numVariables] = double.Parse(right);
            return row;
        }

        private void ApplyPartialPivoting(double[,] a, int n, int currentRow)
        {
            int maxRow = currentRow;
            double maxValue = Math.Abs(a[currentRow, currentRow]);

            for (int k = currentRow + 1; k < n; k++)
            {
                if (Math.Abs(a[k, currentRow]) > maxValue)
                {
                    maxValue = Math.Abs(a[k, currentRow]);
                    maxRow = k;
                }
            }

            if (maxRow != currentRow)
            {
                for (int j = 0; j <= n; j++)
                {
                    double temp = a[currentRow, j];
                    a[currentRow, j] = a[maxRow, j];
                    a[maxRow, j] = temp;
                }
            }
        }

        private void UpdateDataGridView(double[,] matrix, int n, bool showSolution = false, double[] solution = null)
        {
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            for (int j = 0; j <= n; j++)
            {
                dataGridView1.Columns.Add($"Col{j}", j == n ? "Const" : $"x{j + 1}");
            }

            for (int i = 0; i < n; i++)
            {
                var row = new List<string>();
                for (int j = 0; j <= n; j++)
                {
                    row.Add(Math.Round(matrix[i, j], 4).ToString());
                }
                dataGridView1.Rows.Add(row.ToArray());
            }

            if (showSolution && solution != null)
            {
                dataGridView1.Rows.Add(); // blank row
                dataGridView1.Rows.Add("Solution:");
                for (int i = 0; i < n; i++)
                {
                    dataGridView1.Rows.Add($"x{i + 1}", Math.Round(solution[i], 4));
                }
            }
        }

        private double[] GaussEliminate(double[,] a, int n, ref List<string> steps)
        {
            double[] x = new double[n];
            UpdateDataGridView(a, n);

            for (int i = 0; i < n; i++)
            {
                if (chkPivoting.Checked)
                    ApplyPartialPivoting(a, n, i);

                for (int k = i + 1; k < n; k++)
                {
                    if (chkPivoting.Checked)
                        ApplyPartialPivoting(a, n, k);

                    double factor = a[k, i] / a[i, i];
                    for (int j = 0; j <= n; j++)
                    {
                        a[k, j] -= factor * a[i, j];
                    }
                    steps.Add($"E{k + 1} - ({Math.Round(factor, 4)})E{i + 1} >> E{k + 1}");
                    UpdateDataGridView(a, n);
                }
            }

            for (int i = n - 1; i >= 0; i--)
            {
                x[i] = a[i, n];
                for (int j = i + 1; j < n; j++)
                {
                    x[i] -= a[i, j] * x[j];
                }
                x[i] /= a[i, i];
            }

            return x;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int n = 3;
                double[,] matrix = new double[n, n + 1];

                var row1 = ParseSingleEquation(txtEquation_1.Text, n);
                var row2 = ParseSingleEquation(txtEquation_2.Text, n);
                var row3 = ParseSingleEquation(txtEquation_3.Text, n);

                for (int j = 0; j <= n; j++)
                {
                    matrix[0, j] = row1[j];
                    matrix[1, j] = row2[j];
                    matrix[2, j] = row3[j];
                }

                dataGridView1.Rows.Clear();
                richTextBox1.Clear();

                List<string> steps = new List<string>();
                var solution = GaussEliminate(matrix, n, ref steps);

                foreach (var step in steps)
                {
                    richTextBox1.AppendText(step + "\n");
                }

                richTextBox1.AppendText("\nFinal Solution:\n");
                for (int i = 0; i < n; i++)
                {
                    richTextBox1.AppendText($"x{i + 1} = {Math.Round(solution[i], 4)}\n");
                }

                UpdateDataGridView(matrix, n, true, solution);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void chkPivoting_CheckedChanged(object sender, EventArgs e)
        {
            button1_Click(sender, e);
        }
    }
}