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
    public partial class FalsePoitionForm : UserControl
    {
        public FalsePoitionForm()
        {
            InitializeComponent();
        }

        double EvaluateFunction(string expression, double x)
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

        private double FPosition(double xl, double xu, string equation, DataGridView grid, double eps)
        {
            double xr = 0, xrOld , error = 100;
            int iter = 0;

            // نحضّر الجدول
            grid.Rows.Clear();
            grid.Columns.Clear();

            grid.Columns.Add("Iter", "I");
            grid.Columns.Add("xl", "xl");
            grid.Columns.Add("f_xl", "f(xl)");
            grid.Columns.Add("xu", "xu");
            grid.Columns.Add("f_xu", "f(xu)");
            grid.Columns.Add("xr", "xr");
            grid.Columns.Add("f_xr", "f(xr)");
            grid.Columns.Add("err", "Error");

            while (error > eps)
            {
                xrOld = xr;

                // حساب الجذر باستخدام طريقة التموقع الخاطئ
                xr = xu - (EvaluateFunction(equation, xu) * (xl - xu)) / (EvaluateFunction(equation, xl) - EvaluateFunction(equation, xu));

                double fxl = EvaluateFunction(equation, xl);
                double fxu = EvaluateFunction(equation, xu);
                double fxr = EvaluateFunction(equation, xr);

                // حساب الخطأ النسبي
                if (iter > 0)
                    error = Math.Abs((xr - xrOld) / xr) * 100;

                // نضيف السطر للجدول
                grid.Rows.Add(iter, xl.ToString("f3"), fxl.ToString("f3"), xu.ToString("f3"), fxu.ToString("f3"), xr.ToString("f3"), fxr.ToString("f3"), iter == 0 ? "-" : error.ToString("F3"));

                // تحديث الحدود بناءً على نتيجة f(xl) و f(xr)
                if (fxl * fxr < 0)
                    xu = xr;
                else
                    xl = xr;

                iter++;

                // إذا تجاوزنا 100 تكرار، نتوقف لمنع حدوث حلقة لانهائية
                if (iter > 100) break;
            }

            return xr;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string equation = txtEquation.Text;
            string eqcopy = equation;

            double eps;

            if (!double.TryParse(Errorbox.Text, out eps) || eps <= 0)
            {
                MessageBox.Show("من فضلك أدخل قيمة خطأ (error) صحيحة وأكبر من 0");
                return;
            }

            if (double.TryParse(txtXL.Text, out double xl) && double.TryParse(txtXU.Text, out double xu))
            {
                // استبدال Bisection بـ FalsePosition
                double root = FPosition(xl, xu, equation, dataGridView1, eps);
                double rootround = Math.Round(root, 3);
                label2.Text = "Equation: " + eqcopy + " >>>" + "   The Root = " + rootround.ToString();
            }
            else
            {
                MessageBox.Show("من فضلك أدخل قيم صحيحة لـ XL و XU.");
            }
        }
    }
}
