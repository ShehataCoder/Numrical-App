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
    public partial class SimpleFixedForm : UserControl
    {
        public SimpleFixedForm()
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

            // 2. Replace powers like (expr)^n (can be fraction like 1/5)
            expression = Regex.Replace(expression, @"\(([^()]+)\)\^([-\d./]+)", match =>
            {
                string baseExpr = match.Groups[1].Value;
                string exponent = match.Groups[2].Value;

                // Evaluate base and exponent separately
                double baseVal = EvaluateFunction(baseExpr, x);
                double expVal;

                if (exponent.Contains("/"))
                {
                    var parts = exponent.Split('/');
                    double num = double.Parse(parts[0]);
                    double denom = double.Parse(parts[1]);
                    expVal = num / denom;
                }
                else
                {
                    expVal = double.Parse(exponent);
                }

                // Calculate power using Math.Pow
                return Math.Pow(baseVal, expVal).ToString();
            });

            // 12. Evaluate the final expression
            return Convert.ToDouble(new DataTable().Compute(expression, null));
        }

        private double SimpleFixedPoint(double x0, string equation, DataGridView grid, double eps)
        {
            // Initialize variables
            double xi = x0;
            double xiPlus1 = EvaluateFunction(equation,x0);
            double error = 100;
            int iter = 0;

            // Setup DataGridView columns
            grid.Rows.Clear();
            grid.Columns.Clear();

            grid.Columns.Add("Iter", "I");
            grid.Columns.Add("Xi", "Xi");
            grid.Columns.Add("xiPlus1", "Xi+1");
            grid.Columns.Add("Error", "Error");

            // Main loop
            do
            {
                // Store old xi value
                double xiOld = xi;
                
                // Evaluate the function at xi (this is the g(x))
                xiPlus1 = EvaluateFunction(equation, xi);

                // Calculate relative error (except on first iteration)
                if (iter > 0)
                    error = Math.Abs((xiPlus1 - xiOld) / xiPlus1) * 100;

                // Add row to DataGridView
                grid.Rows.Add(iter, xi.ToString("F3"), xiPlus1.ToString("F3"), iter == 0 ? "-" : error.ToString("F3"));

                // Prepare for next iteration
                xi = xiPlus1;
                iter++;

                if (iter > 100) break; // Avoid infinite loop
            }
            while (error >= eps); // Keep running until error < eps

            return xi;
        }



        private void button1_Click(object sender, EventArgs e)
        {
            
            try
            {
                // Read inputs from textboxes
                double x0 = double.Parse(txtX0.Text);
                double eps = double.Parse(Errorbox.Text);
                string equation = txtEquation.Text;
                string eqcopy = equation;
              

                // Call the Simple Fixed Point method
                double root = SimpleFixedPoint(x0, equation, dataGridView1, eps);
                double rootround = Math.Round(root,3);
                // Display the result
                rootbox.Text = "Equation g(x): " + eqcopy + " >>>" + "   The Root = " + rootround.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtX0_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
