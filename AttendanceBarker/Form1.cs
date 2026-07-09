using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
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

            //Set image to default
            imgStudent.Image = Properties.Resources.defaultpfp_furry;

            //Clear Labels
            lblStudentNumber.Text = string.Empty;
            lblName.Text = string.Empty;
            lblProgram.Text = string.Empty;

            //Set In/Out Label to Ready 
            lblInOut.Text = "READY";
            lblInOut.ForeColor = Color.Blue;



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
            }
            else
            {
                // Call the CheckCardInput method with the entered ID
                CheckCardInput(txtID.Text);
            }
            // Clear the input after processing
            txtID.Clear();
            txtID.Focus();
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
                grpStudentID.Enabled = true;
            }
            catch (Exception)
            {
                lblSqlStatus.Text = "Disconnected";
                lblSqlStatus.ForeColor = Color.Red;
                grpStudentID.Enabled = false;
                txtID.Clear();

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

        private void CheckCardInput(string cardID)
        {
            // Implement the logic to handle student check-in/check-out here
            // This is a placeholder for your actual implementation

            // Do an RFID UID or Student Number check
            string query = "SELECT studentnumber from rfid where uid = @userID or studentnumber = @userID";
            string connstring = new ReadConfig().readMySql();

            using (MySqlConnection conn = new MySqlConnection(connstring))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue(@"userID", cardID);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string studentNumber = reader.GetString("studentnumber");
                            lblInOut.Text = "Student found!";
                            lblInOut.ForeColor = Color.Green;
                            lblStudentNumber.Text = studentNumber;

                            // Call the InOutStudent method with the retrieved student number)
                            InOutStudent(studentNumber);
                        }
                        else
                        {
                            lblInOut.Text = "Student not found";
                            lblInOut.ForeColor = Color.Red;
                            lblStudentNumber.Text = string.Empty;
                            lblName.Text = string.Empty;
                            lblProgram.Text = string.Empty;
                        }
                    }
                }
            }


        }

        private void InOutStudent(string studentNumber)
        {
            // Implement the logic to handle student check-in/check-out here
            string sn, name, program;
            bool hasData = false;
            string query = "SELECT lastname, firstname, program, image from students where studentnumber = @studentNumber";

            using (MySqlConnection conn = new MySqlConnection(new ReadConfig().readMySql()))
            {
                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@studentNumber", studentNumber);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            sn = studentNumber;
                            name = $"{reader.GetString("lastname")}, {reader.GetString("firstname")}";
                            program = reader.GetString("program");
                            // Update UI or perform further actions with the retrieved data
                            lblStudentNumber.Text = sn;
                            lblName.Text = name;
                            lblProgram.Text = program;
                            hasData = true;

                            // Check if the student has an image blob. If not, leave the PictureBox blank.
                            if (!reader.IsDBNull(reader.GetOrdinal("image")))
                            {
                                try
                                {
                                    byte[] imgBytes = reader["image"] as byte[];
                                    if (imgBytes != null && imgBytes.Length > 4)
                                    {
                                        bool isJpeg = (imgBytes[0] == 0xFF && imgBytes[1] == 0xD8);
                                        bool isBmp = (imgBytes[0] == 0x42 && imgBytes[1] == 0x4D);

                                        if (isJpeg || isBmp)
                                        {
                                            using (var ms = new MemoryStream(imgBytes))
                                            {
                                                using (var tmp = Image.FromStream(ms))
                                                {
                                                    imgStudent.Image = new Bitmap(tmp);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            // Print the first 4 bytes as hex so we can identify the file type
                                            string hexString = $"{imgBytes[0]:X2} {imgBytes[1]:X2} {imgBytes[2]:X2} {imgBytes[3]:X2}";
                                            Debug.WriteLine($"Student {studentNumber} unrecognized format. Hex Header: {hexString}");
                                            imgStudent.Image = null;
                                        }
                                    }
                                    else
                                    {
                                        // Empty or null blob
                                        imgStudent.Image = null;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    // If image decoding fails, clear the PictureBox and log the error
                                    Debug.WriteLine($"Failed to load image for student {studentNumber}: {ex.Message}");
                                    imgStudent.Image = null;
                                }
                            }
                            else
                            {
                                // No image stored for this student — leave blank
                                imgStudent.Image = null;
                            }

                        }
                        else
                        {
                            lblInOut.Text = "MISSING RECORD";
                            lblInOut.ForeColor = Color.Red;
                        }
                    }
                }
                if (hasData)
                {
                    // Check if the student has already checked in today
                    query = "SELECT idattendance, studentnumber, time, isIn FROM attendance " +
                            "WHERE studentnumber = @studentNumber " +
                            "AND time >= CURDATE() " +
                            "AND time < DATE_ADD(CURDATE(), INTERVAL 1 DAY) " +
                            "ORDER BY idattendance DESC " +
                            "LIMIT 1";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@studentNumber", studentNumber);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Student has already checked in today
                                int idattendance = reader.GetInt32("idattendance");
                                DateTime timein = reader.GetDateTime("time");
                                bool isIn = reader.GetBoolean("isIn");
                                if (isIn)
                                {
                                    // Student is currently checked in, so check them out
                                    reader.Close(); // Close the reader before executing another command
                                    query = "INSERT INTO attendance (studentnumber, time, isIn) VALUES (@studentNumber, NOW(), 0)";
                                    using (MySqlCommand insertCmd = new MySqlCommand(query, conn))
                                    {
                                        insertCmd.Parameters.AddWithValue("@studentnumber", studentNumber);
                                        insertCmd.ExecuteNonQuery();
                                        lblInOut.Text = "CHECKED OUT";
                                        lblInOut.ForeColor = Color.Red;
                                    }
                                }
                                else
                                {
                                    // Student is currently checked out, so check them in
                                    reader.Close(); // Close the reader before executing another command
                                    query = "INSERT INTO attendance (studentnumber, time, isIn) VALUES (@studentNumber, NOW(), 1)";
                                    using (MySqlCommand insertCmd = new MySqlCommand(query, conn))
                                    {
                                        insertCmd.Parameters.AddWithValue("@studentNumber", studentNumber);
                                        insertCmd.ExecuteNonQuery();
                                        lblInOut.Text = "CHECKED IN";
                                        lblInOut.ForeColor = Color.Green;
                                    }
                                }
                            }
                            else
                            {
                                // No record for today, so check the student in
                                reader.Close(); // Close the reader before executing another command
                                query = "INSERT INTO attendance (studentnumber, time, isIn) VALUES (@studentNumber, NOW(), 1)";
                                using (MySqlCommand insertCmd = new MySqlCommand(query, conn))
                                {
                                    insertCmd.Parameters.AddWithValue("@studentNumber", studentNumber);
                                    insertCmd.ExecuteNonQuery();
                                    lblInOut.Text = "CHECKED IN";
                                    lblInOut.ForeColor = Color.Green;
                                }
                            }
                        }
                    }

                }

            }
        }

        private void txtID_KeyDown(object sender, KeyEventArgs e)
        {
            // If Enter key is pressed, trigger the OK button click event
            if (e.KeyCode == Keys.Enter)
            {
                btnOK.PerformClick();
                e.Handled = true; // Mark the event as handled
                e.SuppressKeyPress = true; // Prevent the ding sound)
            }
        }

        private void MainWindow_Load(object sender, EventArgs e)
        {
            //Make the window full screen and topmost

            //Remove the title bar and borders
            this.FormBorderStyle = FormBorderStyle.None;

            //Maximize the window to full screen
            this.WindowState = FormWindowState.Maximized;

            //Make it topmost
            this.TopMost = true;
        }
    }
}
