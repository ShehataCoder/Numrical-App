using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AngouriMath.Extensions;
using AngouriMath;

namespace Numrical_App
{
    public partial class GoldenSection : UserControl
    {
        public GoldenSection()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string exprStr = txtEquation.Text; // المعادلة مثل: (x - 2)^2
                double a = double.Parse(txtXL.Text); // xl
                double b = double.Parse(txtXU.Text); // xu
                int maxIterations = int.Parse(txtIterations.Text); // عدد التكرارات

                var expr = exprStr.ToEntity();
                double phi = (Math.Sqrt(5) - 1) / 2;

                dataGridViewSteps.Columns.Clear();
                dataGridViewSteps.Rows.Clear();
                dataGridViewSteps.Columns.Add("Iteration", "Iteration");
                dataGridViewSteps.Columns.Add("a", "a");
                dataGridViewSteps.Columns.Add("b", "b");
                dataGridViewSteps.Columns.Add("x1", "x1");
                dataGridViewSteps.Columns.Add("f1", "f(x1)");
                dataGridViewSteps.Columns.Add("x2", "x2");
                dataGridViewSteps.Columns.Add("f2", "f(x2)");

                double x1 = b - (b - a) * phi;
                double x2 = a + (b - a) * phi;

                double f1 = Evaluate(expr, x1);
                double f2 = Evaluate(expr, x2);

                richTextBoxSteps.Clear();
                int iteration = 1;

                while (iteration <= maxIterations)
                {
                    dataGridViewSteps.Rows.Add(iteration, a.ToString("F5"), b.ToString("F5"), x1.ToString("F5"), f1.ToString("F5"), x2.ToString("F5"), f2.ToString("F5"));

                    if (chkMax.Checked) // نبحث عن maximum
                    {
                        if (f1 < f2)
                        {
                            a = x1;
                            x1 = x2;
                            f1 = f2;
                            x2 = a + (b - a) * phi;
                            f2 = Evaluate(expr, x2);
                        }
                        else
                        {
                            b = x2;
                            x2 = x1;
                            f2 = f1;
                            x1 = b - (b - a) * phi;
                            f1 = Evaluate(expr, x1);
                        }
                    }
                    else if (chkMin.Checked) // نبحث عن minimum
                    {
                        if (f1 > f2)
                        {
                            a = x1;
                            x1 = x2;
                            f1 = f2;
                            x2 = a + (b - a) * phi;
                            f2 = Evaluate(expr, x2);
                        }
                        else
                        {
                            b = x2;
                            x2 = x1;
                            f2 = f1;
                            x1 = b - (b - a) * phi;
                            f1 = Evaluate(expr, x1);
                        }
                    }
                    else
                    {
                        MessageBox.Show("اختر إما Maximum أو Minimum");
                        return;
                    }

                    iteration++;
                }

                double resultX = (a + b) / 2;
                double resultF = Evaluate(expr, resultX);

                if (chkMax.Checked)
                    richTextBoxSteps.AppendText($"\nMaximum at x = {resultX:F5}, f(x) = {resultF:F5}\n");
                else
                    richTextBoxSteps.AppendText($"\nMinimum at x = {resultX:F5}, f(x) = {resultF:F5}\n");
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }

        private double Evaluate(Entity expr, double x)
        {
            var result = expr.Substitute("x", x).EvalNumerical();
            if (!result.EvaluableNumerical)
                throw new Exception("الدالة غير قابلة للتقييم العددي عند x = " + x);

            return (double)result;
        }

    }
}

