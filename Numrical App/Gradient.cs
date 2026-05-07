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

namespace Numrical_App
{
    public partial class Gradient : UserControl
    {
        public Gradient()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
                try
                {
                    // إدخال المعادلة من المستخدم
                    string expression = txtEquation.Text; // مثل: x * y^2
                    var entity = expression.ToEntity();

                    // قيم x و y
                    double x = double.Parse(txtX.Text);
                    double y = double.Parse(txtY.Text);

                    // حساب قيمة f(x, y)
                    double f = (double)entity.Substitute("x", x).Substitute("y", y).EvalNumerical();

                    // حساب المشتقات الجزئية
                    var dfdxExpr = entity.Differentiate("x").Simplify();
                    var dfdyExpr = entity.Differentiate("y").Simplify();

                    double dfdx = (double)dfdxExpr.Substitute("x", x).Substitute("y", y).EvalNumerical();
                    double dfdy = (double)dfdyExpr.Substitute("x", x).Substitute("y", y).EvalNumerical();

                    // التدرج والزاوية والميل
                    double theta = Math.Atan2(dfdy, dfdx);
                    double thetaDeg = theta * 180 / Math.PI;
                    double magnitude = Math.Sqrt(Math.Pow(dfdx, 2) + Math.Pow(dfdy, 2));

                    // عرض النتائج في RichTextBox (WinForms)
                    txtResult.Clear();
                    txtResult.AppendText($"f({x}, {y}) = {f}\n");
                    txtResult.AppendText($"∇f = {dfdx:F3} i + {dfdy:F3} j\n");
                    txtResult.AppendText($"θ = {theta:F3} rad = {thetaDeg:F2}°\n");
                    txtResult.AppendText($"‖∇f‖ = {magnitude:F3}\n");

                    // عرض البيانات في DataGridView
                    DataTable table = new DataTable();
                    table.Columns.Add("x");
                    table.Columns.Add("y");
                    table.Columns.Add("f(x,y)");
                    table.Columns.Add("∂f/∂x (Value)");
                    table.Columns.Add("∂f/∂y (Value)");
                    table.Columns.Add("∂f/∂x (Expr)");
                    table.Columns.Add("∂f/∂y (Expr)");
                    table.Columns.Add("θ (deg)");
                    table.Columns.Add("‖∇f‖");

                    table.Rows.Add(x, y, f, dfdx, dfdy, dfdxExpr.ToString(), dfdyExpr.ToString(), thetaDeg.ToString("F2"), magnitude.ToString("F3"));

                    dataGrid.DataSource = table; // WinForms binding
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ: " + ex.Message);
                }
            }
    }
}
