using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace messFeedback2
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            StyleForm(); // Apply colors and styling
            LoadStats();
            this.VisibleChanged += Form3_VisibleChanged;
        }

        private void Form3_VisibleChanged(object? sender, EventArgs e)
        {
            if (this.Visible)
            {
                LoadStats();
            }
        }

        // Method to make form look beautiful
        private void StyleForm()
        {
            // Set form background to white
            this.BackColor = Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Style the header panel (if you named it panel1)
            // Check your panel name in Properties window!
            try
            {
                // Try to find the header panel by name
                foreach (Control ctrl in this.Controls)
                {
                    if (ctrl is Panel && ctrl.Name.Contains("panel"))
                    {
                        ctrl.BackColor = Color.FromArgb(255, 107, 53); // Orange color
                        break;
                    }
                }

                // Style all labels in header to white text
                foreach (Control ctrl in this.Controls)
                {
                    if (ctrl is Panel)
                    {
                        foreach (Control innerCtrl in ctrl.Controls)
                        {
                            if (innerCtrl is Label)
                            {
                                innerCtrl.ForeColor = Color.White;
                                innerCtrl.BackColor = Color.Transparent;
                            }
                        }
                    }
                }

                // Style button1 (Student Feedback button) - Orange
                foreach (Control ctrl in this.Controls)
                {
                    if (ctrl.Name == "button1")
                    {
                        ctrl.BackColor = Color.FromArgb(255, 107, 53);
                        ctrl.ForeColor = Color.White;
                        ((Button)ctrl).FlatStyle = FlatStyle.Flat;
                        ((Button)ctrl).FlatAppearance.BorderSize = 0;
                        ctrl.Cursor = Cursors.Hand;
                    }
                }

                // Style button2 (Admin Dashboard button) - Blue
                foreach (Control ctrl in this.Controls)
                {
                    if (ctrl.Name == "button2")
                    {
                        ctrl.BackColor = Color.FromArgb(46, 58, 140);
                        ctrl.ForeColor = Color.White;
                        ((Button)ctrl).FlatStyle = FlatStyle.Flat;
                        ((Button)ctrl).FlatAppearance.BorderSize = 0;
                        ctrl.Cursor = Cursors.Hand;
                    }
                }

                // Style button3 (Exit button) - Gray
                foreach (Control ctrl in this.Controls)
                {
                    if (ctrl.Name == "button3")
                    {
                        ctrl.BackColor = Color.FromArgb(220, 220, 220);
                        ctrl.ForeColor = Color.Black;
                        ((Button)ctrl).FlatStyle = FlatStyle.Flat;
                        ((Button)ctrl).FlatAppearance.BorderSize = 0;
                        ctrl.Cursor = Cursors.Hand;
                    }
                }
            }
            catch
            {
                // If styling fails, it's okay - form will still work
            }
        }

        // label1_Click - Not needed, can leave empty
        private void label1_Click(object sender, EventArgs e)
        {
            // Label click - usually not used
        }

        // button1_Click - Student Feedback Button
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Open the student feedback form (Form1)
                Form1 feedbackForm = new Form1();
                feedbackForm.Show();

                // Hide this welcome form
                this.Hide();

                // When Form1 closes, show this form again
                feedbackForm.FormClosed += (s, args) => this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening feedback form: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // button2_Click - Admin Dashboard Button
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (var login = new AdminLogin())
                {
                    var res = login.ShowDialog(this);
                    if (res == DialogResult.OK && !string.IsNullOrEmpty(login.LoggedInUsername))
                    {
                        Form2 adminForm = new Form2(login.LoggedInUsername);
                        adminForm.Show();
                        this.Hide();
                        adminForm.FormClosed += (s, args) => this.Show();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error opening admin dashboard: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // button3_Click - Exit Button
        private void button3_Click(object sender, EventArgs e)
        {
            // Ask user if they really want to exit
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit the Mess Feedback System?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            // If user clicks Yes, close the entire application
            if (result == DialogResult.Yes)
            {
                Application.Exit(); // Close everything
            }
        }

        // Form Load event - runs when form first opens
        private void Form3_Load(object sender, EventArgs e)
        {
            // Set the title bar text with current date
            this.Text = "Mess Feedback System - " + DateTime.Now.ToString("dd MMM yyyy");

            // You can add more initialization code here
            // For example: Load statistics, check database connection, etc.
        }

        private void LoadStats()
        {
            try
            {
                var stats = DbHelper.GetStats();
                if (lblTotalValue != null) lblTotalValue.Text = stats.total.ToString();
                if (lblAvgValue != null) lblAvgValue.Text = stats.average.ToString("0.##");
                if (lblWeekValue != null) lblWeekValue.Text = stats.weekCount.ToString();

                // Safely set top header labels by name (avoid direct field reference)
                var topTotal = this.Controls.Find("lblTotalTop", true);
                if (topTotal.Length > 0 && topTotal[0] is Label lt) lt.Text = stats.total.ToString();

                var topAvg = this.Controls.Find("lblAvgTop", true);
                if (topAvg.Length > 0 && topAvg[0] is Label la) la.Text = stats.average.ToString("0.##");

                var topWeek = this.Controls.Find("lblWeekTop", true);
                if (topWeek.Length > 0 && topWeek[0] is Label lw) lw.Text = stats.weekCount.ToString();
            }
            catch
            {
                // If stats cannot be loaded, leave defaults (0)
            }
        }

        private void lblWeekTop_Click(object sender, EventArgs e)
        {

        }
    }
}