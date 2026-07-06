using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AttendanceBarker
{
    public partial class MainWindow : Form
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            txtID.AppendText("1");
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            txtID.AppendText("2");
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            txtID.AppendText("3");
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            txtID.AppendText("4");
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            txtID.AppendText("5");
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            txtID.AppendText("6");
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            txtID.AppendText("7");
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            txtID.AppendText("8");
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            txtID.AppendText("9");
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            txtID.AppendText("0");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtID.Clear();
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            lblDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy");
            lblTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }
    }
}
