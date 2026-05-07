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
    public partial class MainFormCh2 : Form
    {
        public MainFormCh2()
        {
            InitializeComponent();
        }


        private void LoadControl(UserControl control)
        {
            mainPanel.Controls.Clear();       // 1
            control.Dock = DockStyle.Fill;    // 2
            mainPanel.Controls.Add(control);  // 3
        }

        private void Gauss_Click(object sender, EventArgs e)
        {
            LoadControl(new Gauss());
        }

        private void LU_Click(object sender, EventArgs e)
        {
            LoadControl(new LUdocomposition());
        }

        private void Gauss_Jordon_Click(object sender, EventArgs e)
        {
            LoadControl(new GaussJordan());
        }

        private void Cramer_Click(object sender, EventArgs e)
        {
            LoadControl(new Cramer());
        }

        private void label5_Click(object sender, EventArgs e)
        {
            MainFormCh3 form = new MainFormCh3();
            form.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            MainForm form = new MainForm();
            form.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
