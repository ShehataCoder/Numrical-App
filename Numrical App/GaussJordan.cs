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
    public partial class GaussJordan : UserControl
    {
        public GaussJordan()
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
            double[] row = new double[numVariables + 1];

            for (int i = 0; i < numVariables; i++)
                row[i] = 0;

            var matches = Regex.Matches(left, @"([+-]?\d*\.?\d*)x(\d+)");

            foreach (Match match in matches)
            {
                string coefStr = match.Groups[1].Value;
                int index = int.Parse(match.Groups[2].Value) - 1;

                if (index >= numVariables)
                    throw new Exception("المعادلة تحتوي على متغير غير مدعوم");

                double coef = string.IsNullOrEmpty(coefStr) || coefStr == "+" ? 1 :
                              coefStr == "-" ? -1 :
                              double.Parse(coefStr);

                row[index] = coef;
            }

            row[numVariables] = double.Parse(right);
            return row;
        }

        private void GaussJordanElimination(double[,] mat)
        {
            int n = 3;
            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            for (int i = 0; i < 4; i++)
                dataGridView1.Columns.Add($"col{i}", i == 3 ? "B" : $"X{i + 1}");

            dataGridView1.Rows.Add("Start Matrix : ");
            for (int i = 0; i < n; i++)
                dataGridView1.Rows.Add(mat[i, 0], mat[i, 1], mat[i, 2], mat[i, 3]);

            for (int i = 0; i < n; i++)
            {
                // Apply Partial Pivoting
                if (chkPivoting.Checked)
                {
                    int maxRow = i;
                    for (int k = i + 1; k < n; k++)
                    {
                        if (Math.Abs(mat[k, i]) > Math.Abs(mat[maxRow, i]))
                            maxRow = k;
                    }
                    if (maxRow != i)
                    {
                        for (int j = 0; j < 4; j++)
                        {
                            double temp = mat[i, j];
                            mat[i, j] = mat[maxRow, j];
                            mat[maxRow, j] = temp;
                        }

                        dataGridView1.Rows.Add($"Swap R{i + 1} with R{maxRow + 1}");
                        for (int r = 0; r < n; r++)
                            dataGridView1.Rows.Add(mat[r, 0], mat[r, 1], mat[r, 2], mat[r, 3]);
                    }
                }

                double pivot = mat[i, i];
                for (int j = 0; j < 4; j++)
                    mat[i, j] /= pivot;

                dataGridView1.Rows.Add($"R{i + 1} ÷ {pivot}");
                for (int r = 0; r < n; r++)
                    dataGridView1.Rows.Add(mat[r, 0], mat[r, 1], mat[r, 2], mat[r, 3]);

                for (int k = 0; k < n; k++)
                {
                    if (k == i) continue;
                    double factor = mat[k, i];
                    for (int j = 0; j < 4; j++)
                        mat[k, j] -= factor * mat[i, j];

                    dataGridView1.Rows.Add($"R{k + 1} - ({factor}) * R{i + 1}");
                    for (int r = 0; r < n; r++)
                        dataGridView1.Rows.Add(mat[r, 0], mat[r, 1], mat[r, 2], mat[r, 3]);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double[,] matrix = new double[3, 4];

                var row1 = ParseSingleEquation(txtEquation_1.Text, 3);
                var row2 = ParseSingleEquation(txtEquation_2.Text, 3);
                var row3 = ParseSingleEquation(txtEquation_3.Text, 3);

                for (int i = 0; i < 4; i++)
                {
                    matrix[0, i] = row1[i];
                    matrix[1, i] = row2[i];
                    matrix[2, i] = row3[i];
                }

                GaussJordanElimination(matrix);

                richTextBox1.Clear();
                richTextBox1.AppendText("Gauss Jordan Solve:\n\n");

                string result = $"\r\n x = {matrix[0, 3]}\r\n  y = {matrix[1, 3]}\r\n  z = {matrix[2, 3]}";
                richTextBox1.AppendText(result + "\n");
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

