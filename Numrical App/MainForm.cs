using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Numrical_App
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void LoadControl(UserControl control)
        {
            mainPanel.Controls.Clear();       // 1
            control.Dock = DockStyle.Fill;    // 2
            mainPanel.Controls.Add(control);  // 3
        }


        private void Bisection_Click(object sender, EventArgs e)
        {
            LoadControl(new BisectionForm());
        }

        private void FalsePoition_Click(object sender, EventArgs e)
        {
            LoadControl(new FalsePoitionForm());
        }

        private void SimpleFixed_Click(object sender, EventArgs e)
        {
            LoadControl(new SimpleFixedForm());
        }

        private void Newton_Click(object sender, EventArgs e)
        {
            LoadControl(new NewtonForm());
        }

        private void Secant_Click(object sender, EventArgs e)
        {
            LoadControl(new SecantForm());
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            MainFormCh2 form = new MainFormCh2();
            form.Show();
            this.Hide();

        }

        private void label5_Click(object sender, EventArgs e)
        {
            MainFormCh2 form = new MainFormCh2();
            form.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
