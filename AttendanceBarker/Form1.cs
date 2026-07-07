using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace AttendanceBarker
{
    public partial class MainWindow : Form
    {
        private MySqlConnection _pingConn; // Add as a private field in the form class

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
            //Update Date and Time
            lblDate.Text = DateTime.Now.ToString("dddd, MMMM dd, yyyy");
            lblTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        private void timerFocus_Tick(object sender, EventArgs e)
        {
            //Clear and Focus cursor to txtID
            txtID.Clear();
            txtID.Focus();
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {
            //Restart timer every time the text changes
            timerFocus.Stop();
            timerFocus.Start();
        }

        private void txtID_Leave(object sender, EventArgs e)
        {
            //Focus back to txtID when it loses focus
            txtID.Focus();
        }

        private void txtID_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Check if the character is a control character (like Backspace) or a digit
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                // Cancel the key press event if it's not a number
                e.Handled = true;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            // If a certain code is entered, ask if you want to exit the program, else, just continue.
            if (txtID.Text == "000067")
            {
                DialogResult result = MessageBox.Show("Are you sure you want to 6 ¯\\_(ツ)_/¯ 7 ?", "6 ¯\\_(ツ)_/¯ 7", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    Application.Exit();
                }
            else
            {
                
            }
            
        }
    }

        private void timerSqlPing_Tick(object sender, EventArgs e)
        {
            try
            {
                if (_pingConn == null)
                    _pingConn = new MySqlConnection(new ReadConfig().readMySql());

                if (_pingConn.State != ConnectionState.Open)
                    _pingConn.Open();

                // Lightweight server check - avoids creating a new connection each tick
                using (var cmd = new MySqlCommand("SELECT 1", _pingConn))
                {
                    cmd.ExecuteScalar();
                }

                lblSqlStatus.Text = "Connected";
                lblSqlStatus.ForeColor = Color.Green;
            }
            catch (Exception)
            {
                lblSqlStatus.Text = "Disconnected";
                lblSqlStatus.ForeColor = Color.Red;

                // Ensure we reset the connection so next tick will recreate it
                if (_pingConn != null)
                {
                    try { _pingConn.Close(); _pingConn.Dispose(); } catch { }
                    _pingConn = null;
                }
            }
        }

        // Dispose the persistent connection when the form closes
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_pingConn != null)
            {
                try { _pingConn.Close(); _pingConn.Dispose(); } catch { }
                _pingConn = null;
            }
            base.OnFormClosing(e);
        }
    }
}
