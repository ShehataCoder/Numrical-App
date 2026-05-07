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
    public partial class MainFormCh3 : Form
    {
        public MainFormCh3()
        {
            InitializeComponent();
        }

        private void LoadControl(UserControl control)
        {
            mainPanel.Controls.Clear();       // 1
            control.Dock = DockStyle.Fill;    // 2
            mainPanel.Controls.Add(control);  // 3
        }


        private void label7_Click(object sender, EventArgs e)
        {
            MainFormCh2 form = new MainFormCh2();
            form.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Golden_Section_Click(object sender, EventArgs e)
        {
            LoadControl(new GoldenSection());
        }

        private void Gradient_Click(object sender, EventArgs e)
        {
            LoadControl(new Gradient());
        }
    }
}
