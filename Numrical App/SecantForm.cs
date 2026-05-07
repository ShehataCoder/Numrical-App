using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Numrical_App
{
    public partial class SecantForm : UserControl
    {
        public SecantForm()
        {
            InitializeComponent();
        }

        private double EvaluateFunction(string expression, double x)
        {
            // 0. Remove all spaces
            expression = expression.Replace(" ", "");

            // 1. Replace x^n with x*x*... based on the power
            expression = Regex.Replace(expression, @"x\^(\d+)", match =>
            {
                int power = int.Parse(match.Groups[1].Value);
                return string.Join("*", Enumerable.Repeat("x", power));
            });

            // 2. Replace implicit multiplication (e.g., 2x → 2*x)
            expression = Regex.Replace(expression, @"(\d)(x)", "$1*$2");

            // 3. Handle sin(x)
            expression = Regex.Replace(expression, @"sin\((.*?)\)", match =>
            {
                string inner = match.Groups[1].Value;
                double val = EvaluateFunction(inner, x);
                return Math.Sin(val).ToString();
            });

            // 4. Handle cos(x)
            expression = Regex.Replace(expression, @"cos\((.*?)\)", match =>
            {
                string inner = match.Groups[1].Value;
                double val = EvaluateFunction(inner, x);
                return Math.Cos(val).ToString();
            });

            // 5. Handle tan(x)
            expression = Regex.Replace(expression, @"tan\((.*?)\)", match =>
            {
                string inner = match.Groups[1].Value;
                double val = EvaluateFunction(inner, x);
                return Math.Tan(val).ToString();
            });

            // 6. Handle log(x) - natural logarithm
            expression = Regex.Replace(expression, @"log\((.*?)\)", match =>
            {
                string inner = match.Groups[1].Value;
                double val = EvaluateFunction(inner, x);
                return Math.Log(val).ToString(); // Natural log (base e)
            });

            // 7. Handle sqrt(x)
            expression = Regex.Replace(expression, @"sqrt\((.*?)\)", match =>
            {
                string inner = match.Groups[1].Value;
                double val = EvaluateFunction(inner, x);
                return Math.Sqrt(val).ToString();
            });

            // 8. Handle abs(x)
            expression = Regex.Replace(expression, @"abs\((.*?)\)", match =>
            {
                string inner = match.Groups[1].Value;
                double val = EvaluateFunction(inner, x);
                return Math.Abs(val).ToString();
            });

            // 9. Handle exp(x)
            expression = Regex.Replace(expression, @"exp\((.*?)\)", match =>
            {
                string inner = match.Groups[1].Value;
                double val = EvaluateFunction(inner, x);
                return Math.Exp(val).ToString(); // e^x
            });

            // 10. Replace x with its actual value
            expression = expression.Replace("x", x.ToString());

            // 11. Evaluate the final expression
            return Convert.ToDouble(new DataTable().Compute(expression, null));
        }
        private double SecantMethod(double xi, double xiMinus1, string equation, double epsilon, int maxIter, DataGridView grid)
        {
            double xiNew = xi;
            double error = 100;
            int iter = 0;

            grid.Rows.Clear();
            grid.Columns.Clear();

            grid.Columns.Add("Iter", "I");
            grid.Columns.Add("XiMinus1", "Xi-1");
            grid.Columns.Add("FxiMinus1", "f(Xi-1)");
            grid.Columns.Add("Xi", "Xi");
            grid.Columns.Add("Fxi", "f(Xi)");
            grid.Columns.Add("XiNew", "Xi+1");
            grid.Columns.Add("Error", "Error (%)");

            do
            {
                double fxiMinus1 = EvaluateFunction(equation, xiMinus1);
                double fxi = EvaluateFunction(equation, xi);

                if (fxi - fxiMinus1 == 0)
                    throw new Exception("Division by zero in secant formula");

                xiNew = xi - (fxi * (xiMinus1 - xi)) / (fxiMinus1 - fxi);
                error = iter == 0 ? 100 : Math.Abs((xiNew - xi) / xiNew) * 100;

                grid.Rows.Add(
                    iter,
                    xiMinus1.ToString("F3"),
                    fxiMinus1.ToString("F3"),
                    xi.ToString("F3"),
                    fxi.ToString("F3"),
                    xiNew.ToString("F3"),
                    iter == 0 ? "-" : error.ToString("F4")
                );

                xiMinus1 = xi;
                xi = xiNew;
                iter++;
            } while (error >= epsilon && iter < maxIter);

            // Add the final iteration
            if (error < epsilon && iter <= maxIter)
            {
                double fxiMinus1 = EvaluateFunction(equation, xiMinus1);
                double fxi = EvaluateFunction(equation, xi);
                xiNew = xi - (fxi * (xiMinus1 - xi)) / (fxiMinus1 - fxi);
                error = Math.Abs((xiNew - xi) / xiNew) * 100;

                grid.Rows.Add(
                    iter,
                    xiMinus1.ToString("F3"),
                    fxiMinus1.ToString("F3"),
                    xi.ToString("F3"),
                    fxi.ToString("F3"),
                    xiNew.ToString("F3"),
                    error.ToString("F3")
                );
            }

            return xiNew;
        }


        private void button1_Click(object sender, EventArgs e)
        {


            string Eqution = txtEquation.Text;
            string EqutionCopy = Eqution;
       
          
            int maxIter = 100;

            double eps;
            // تحقق من قيمة الخطأ
            if (!double.TryParse(Errorbox.Text, out eps) || eps <= 0)
            {
                MessageBox.Show("من فضلك أدخل قيمة خطأ (error) صحيحة وأكبر من 0");
                return;
            }

            // تحقق من X0 و Xi-1
            if (!double.TryParse(txtXi.Text, out double x0))
            {
                MessageBox.Show("من فضلك أدخل قيمة صحيحة لـ X0");
                return;
            }

            if (!double.TryParse(txtXiMinus1.Text, out double xiMinus1))
            {
                MessageBox.Show("من فضلك أدخل قيمة صحيحة لـ Xi-1");
                return;
            }

            try
            {
                double root = SecantMethod(x0, xiMinus1, Eqution, eps, maxIter, dataGridView1);
                double rootround = Math.Round(root, 3);
                rootbox.Text = "Equation: " + Eqution + " >>>" + "   The Root = " + rootround.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء الحساب: " + ex.Message);
            }
        }

        private void txtX0_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
