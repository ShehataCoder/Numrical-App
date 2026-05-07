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
using AngouriMath;  // Importing the AngouriMath library for symbolic mathematics
using AngouriMath.Extensions;  // Importing extensions for easier handling of expressions

namespace Numrical_App
{
    public partial class NewtonForm : UserControl
    {
        public NewtonForm()
        {
            InitializeComponent();
        }


        // Evaluate the function
        private double EvaluateFunction(string expression, double x)
        {
            expression = expression.Replace(" ", "");

            expression = Regex.Replace(expression, @"x\^(\d+)", match =>
            {
                int power = int.Parse(match.Groups[1].Value);
                return string.Join("*", Enumerable.Repeat("x", power));
            });

            expression = Regex.Replace(expression, @"(\d)(x)", "$1*$2");

            expression = Regex.Replace(expression, @"sin\((.*?)\)", match =>
            {
                string inner = match.Groups[1].Value;
                double val = EvaluateFunction(inner, x);
                return Math.Sin(val).ToString();
            });

            expression = Regex.Replace(expression, @"cos\((.*?)\)", match =>
            {
                string inner = match.Groups[1].Value;
                double val = EvaluateFunction(inner, x);
                return Math.Cos(val).ToString();
            });

            expression = Regex.Replace(expression, @"tan\((.*?)\)", match =>
            {
                string inner = match.Groups[1].Value;
                double val = EvaluateFunction(inner, x);
                return Math.Tan(val).ToString();
            });

            expression = Regex.Replace(expression, @"log\((.*?)\)", match =>
            {
                string inner = match.Groups[1].Value;
                double val = EvaluateFunction(inner, x);
                return Math.Log(val).ToString();
            });

            expression = Regex.Replace(expression, @"sqrt\((.*?)\)", match =>
            {
                string inner = match.Groups[1].Value;
                double val = EvaluateFunction(inner, x);
                return Math.Sqrt(val).ToString();
            });

            expression = Regex.Replace(expression, @"abs\((.*?)\)", match =>
            {
                string inner = match.Groups[1].Value;
                double val = EvaluateFunction(inner, x);
                return Math.Abs(val).ToString();
            });

            expression = Regex.Replace(expression, @"exp\((.*?)\)", match =>
            {
                string inner = match.Groups[1].Value;
                double val = EvaluateFunction(inner, x);
                return Math.Exp(val).ToString();
            });

            expression = expression.Replace("x", x.ToString());

            return Convert.ToDouble(new DataTable().Compute(expression, null));
        }

        // Evaluate the derivative
        private double DeriveAndEvaluate(string expression, double xValue)
        {
            var x = MathS.Var("x");
            var expr = expression.ToEntity();
            var derivative = expr.Derive("x");
            var value = derivative.Substitute("x", xValue).EvalNumerical();
            return (double)value;
        }

        private string GetDerivativeExpression(string expression)
        {
            var expr = expression.ToEntity();
            return expr.Derive("x").ToString();
        }


        private double NewtonMethod(string equation, double x0, double epsilon, int maxIter, DataGridView grid)
        {
            double xi = x0;
            double xiPlus1, error = 100;
            int iter = 1;

            // نجهز الجدول
            grid.Rows.Clear();
            grid.Columns.Clear();

            grid.Columns.Add("Iter", "I");
            grid.Columns.Add("Xi", "Xi");
            grid.Columns.Add("Fxi", "f(Xi)");
            grid.Columns.Add("FdashXi", "f'(Xi)");
            grid.Columns.Add("XiPlus1", "Xi+1");
            grid.Columns.Add("Error", "Error (%)");

            while (error >= epsilon && iter <= maxIter)
            {
                double fxi = EvaluateFunction(equation, xi);
                double fDashXi = DeriveAndEvaluate(equation, xi);

                if (fDashXi == 0)
                    throw new Exception("المشتقة = 0، لا يمكن القسمة على صفر!");

                xiPlus1 = xi - (fxi / fDashXi);
                error = iter == 1 ? 100 : Math.Abs((xiPlus1 - xi) / xiPlus1) * 100;

                // نضيف خطوة التكرار في الجدول
                grid.Rows.Add(
                    iter,
                    xi.ToString("F3"),
                    fxi.ToString("F3"),
                    fDashXi.ToString("F3"),
                    xiPlus1.ToString("F3"),
                    iter == 1 ? "-" : error.ToString("F3")
                );

                xi = xiPlus1;
                iter++;
            }

            return xi;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string function = txtEquation.Text;
                double x0 = double.Parse(txtX0.Text);
                double epsilon = double.Parse(Errorbox.Text);
                int maxIterations = 100;

                string derivativeString = GetDerivativeExpression(function);

                // نحسب الجذر ونعرض الجدول
                var root = NewtonMethod(function, x0, epsilon, maxIterations, dataGridView1);
                double rootround = Math.Round(root, 5);
                rootbox.Text =
                    $"F(x): {function}\r\n" +
                    $"FD(x): {derivativeString}>>" +
                    $"Root ≈ {rootround}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }
    }
}






