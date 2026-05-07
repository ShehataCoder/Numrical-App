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
    public partial class Cramer : UserControl
    {
        public Cramer()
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

            // نبدأ بكل المعاملات بصفر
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

        private double Determinant3x3(double[,] matrix)
        {
            return matrix[0, 0] * (matrix[1, 1] * matrix[2, 2] - matrix[1, 2] * matrix[2, 1])
                 - matrix[0, 1] * (matrix[1, 0] * matrix[2, 2] - matrix[1, 2] * matrix[2, 0])
                 + matrix[0, 2] * (matrix[1, 0] * matrix[2, 1] - matrix[1, 1] * matrix[2, 0]);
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

                double D = Determinant3x3(A);

                

                double[,] Ax = (double[,])A.Clone();
                double[,] Ay = (double[,])A.Clone();
                double[,] Az = (double[,])A.Clone();

                for (int i = 0; i < 3; i++)
                {
                    Ax[i, 0] = B[i];
                    Ay[i, 1] = B[i];
                    Az[i, 2] = B[i];
                }

                double Dx = Determinant3x3(Ax);
                double Dy = Determinant3x3(Ay);
                double Dz = Determinant3x3(Az);

                double x = Dx / D;
                double y = Dy / D;
                double z = Dz / D;

                // عرض الجدول
                dataGridView1.Columns.Clear();
                dataGridView1.Rows.Clear();

                dataGridView1.Columns.Add("Step", "Steps");
                dataGridView1.Columns.Add("C1", "C1");
                dataGridView1.Columns.Add("C2", "C2");
                dataGridView1.Columns.Add("C3", "C3");

                dataGridView1.Rows.Add("Matrix A");
                for (int i = 0; i < 3; i++)
                    dataGridView1.Rows.Add("", A[i, 0], A[i, 1], A[i, 2]);

                dataGridView1.Rows.Add("");
                dataGridView1.Rows.Add("Matrix Ax (استبدال العمود 1 بـ B)");
                for (int i = 0; i < 3; i++)
                    dataGridView1.Rows.Add("", Ax[i, 0], Ax[i, 1], Ax[i, 2]);

                dataGridView1.Rows.Add("");
                dataGridView1.Rows.Add("Matrix Ay (استبدال العمود 2 بـ B)");
                for (int i = 0; i < 3; i++)
                    dataGridView1.Rows.Add("", Ay[i, 0], Ay[i, 1], Ay[i, 2]);

                dataGridView1.Rows.Add("");
                dataGridView1.Rows.Add("Matrix Az (استبدال العمود 3 بـ B)");
                for (int i = 0; i < 3; i++)
                    dataGridView1.Rows.Add("", Az[i, 0], Az[i, 1], Az[i, 2]);

                dataGridView1.Rows.Add("");
                dataGridView1.Rows.Add("Determinants");
                dataGridView1.Rows.Add("A", D.ToString());
                dataGridView1.Rows.Add("A1", Dx.ToString());
                dataGridView1.Rows.Add("A2", Dy.ToString());
                dataGridView1.Rows.Add("A3", Dz.ToString());

                dataGridView1.Rows.Add("");
                dataGridView1.Rows.Add("Solution");
                dataGridView1.Rows.Add("x1 = A1 / A", $"{Dx} / {D} = {x.ToString("F3")}");
                dataGridView1.Rows.Add("x2 = A2 / A", $"{Dy} / {D} = {y.ToString("F3")}");
                dataGridView1.Rows.Add("x3 = A3 / A", $"{Dz} / {D} = {z.ToString("F3")}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }
    }
}

