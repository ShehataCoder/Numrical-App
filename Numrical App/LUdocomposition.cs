using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Numrical_App
{
    public partial class LUdocomposition : UserControl
    {
        public LUdocomposition()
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
            var matches = Regex.Matches(left, @"([+-]?\d*\.?\d*)x(\d+)");
            double[] row = new double[numVariables + 1];

            foreach (Match match in matches)
            {
                string coefStr = match.Groups[1].Value;
                int index = int.Parse(match.Groups[2].Value) - 1;

                double coef = string.IsNullOrEmpty(coefStr) || coefStr == "+" ? 1 :
                              coefStr == "-" ? -1 :
                              double.Parse(coefStr);

                row[index] = coef;
            }

            row[numVariables] = double.Parse(right);
            return row;
        }

        private void ApplyPartialPivoting(double[,] A, double[] B, int n, int currentRow)
        {
            int maxRow = currentRow;
            double maxVal = Math.Abs(A[currentRow, currentRow]);
            for (int i = currentRow + 1; i < n; i++)
            {
                if (Math.Abs(A[i, currentRow]) > maxVal)
                {
                    maxVal = Math.Abs(A[i, currentRow]);
                    maxRow = i;
                }
            }
            if (maxRow != currentRow)
            {
                for (int j = 0; j < n; j++)
                {
                    double temp = A[currentRow, j];
                    A[currentRow, j] = A[maxRow, j];
                    A[maxRow, j] = temp;
                }
                double tempB = B[currentRow];
                B[currentRow] = B[maxRow];
                B[maxRow] = tempB;
            }
        }

        private void LU_Decomposition(double[,] A, double[] B, out double[,] L, out double[,] U, out double[] X)
        {
            int n = 3;
            L = new double[n, n];
            U = new double[n, n];
            X = new double[n];
            double[] Y = new double[n];

            for (int i = 0; i < n; i++)
                L[i, i] = 1;

            for (int k = 0; k < n; k++)
            {
                if (chkPivotingLU.Checked)
                    ApplyPartialPivoting(A, B, n, k);


                for (int j = k; j < n; j++)
                {
                    double sum = 0;
                    for (int s = 0; s < k; s++)
                        sum += L[k, s] * U[s, j];
                    U[k, j] = A[k, j] - sum;
                }

                for (int i = k + 1; i < n; i++)
                {
                    double sum = 0;
                    for (int s = 0; s < k; s++)
                        sum += L[i, s] * U[s, k];
                    L[i, k] = (A[i, k] - sum) / U[k, k];
                }
            }

            for (int i = 0; i < n; i++)
            {
                double sum = 0;
                for (int j = 0; j < i; j++)
                    sum += L[i, j] * Y[j];
                Y[i] = B[i] - sum;
            }

            for (int i = n - 1; i >= 0; i--)
            {
                double sum = 0;
                for (int j = i + 1; j < n; j++)
                    sum += U[i, j] * X[j];
                X[i] = (Y[i] - sum) / U[i, i];
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double[,] A = new double[3, 3];
                double[] B = new double[3];

                var row1 = ParseSingleEquation(txtEquation_1.Text, 3);
                var row2 = ParseSingleEquation(txtEquation_2.Text, 3);
                var row3 = ParseSingleEquation(txtEquation_3.Text, 3);

                for (int j = 0; j < 3; j++)
                {
                    A[0, j] = row1[j];
                    A[1, j] = row2[j];
                    A[2, j] = row3[j];
                }
                B[0] = row1[3];
                B[1] = row2[3];
                B[2] = row3[3];

                LU_Decomposition(A, B, out double[,] L, out double[,] U, out double[] X);

                dataGridView1.Columns.Clear();
                dataGridView1.Rows.Clear();

                dataGridView1.Columns.Add("Mat", "Matrix");
                for (int i = 0; i < 3; i++)
                    dataGridView1.Columns.Add($"C{i}", $"C{i + 1}");

                dataGridView1.Rows.Add("Matrix A");
                for (int i = 0; i < 3; i++)
                {
                    var row = new List<string> { "" };
                    for (int j = 0; j < 3; j++)
                        row.Add(A[i, j].ToString("0.###"));
                    dataGridView1.Rows.Add(row.ToArray());
                }

                dataGridView1.Rows.Add("");
                dataGridView1.Rows.Add("Matrix L");
                for (int i = 0; i < 3; i++)
                {
                    var row = new List<string> { "" };
                    for (int j = 0; j < 3; j++)
                        row.Add(L[i, j].ToString("0.###"));
                    dataGridView1.Rows.Add(row.ToArray());
                }

                dataGridView1.Rows.Add("");
                dataGridView1.Rows.Add("Matrix U");
                for (int i = 0; i < 3; i++)
                {
                    var row = new List<string> { "" };
                    for (int j = 0; j < 3; j++)
                        row.Add(U[i, j].ToString("0.###"));
                    dataGridView1.Rows.Add(row.ToArray());
                }

                dataGridView1.Rows.Add("");
                dataGridView1.Rows.Add("Matrix B");
                for (int i = 0; i < 3; i++)
                {
                    dataGridView1.Rows.Add("", B[i].ToString("0.###"));
                }

                dataGridView1.Rows.Add("");
                dataGridView1.Rows.Add("Solution");
                for (int i = 0; i < 3; i++)
                {
                    dataGridView1.Rows.Add($"x{i + 1}", X[i].ToString("0.###"));
                }
                richTextBoxSteps.Clear();
                richTextBoxSteps.AppendText("LU Decomposition Steps:\n\n");

                richTextBoxSteps.AppendText("Solution (X):\n");
                for (int i = 0; i < 3; i++)
                {
                    richTextBoxSteps.AppendText($"x{i + 1} = {X[i]:0.###}\n");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }

        private void chkPivotingLU_CheckedChanged(object sender, EventArgs e)
        {
            button1_Click(sender, e);
        }
    }
}
