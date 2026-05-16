using System;
using System.IO;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
namespace messFeedback2
{
    public partial class Form1 : Form
    {
        // Use AttachDbFilename so app can create and attach a local MDF in the app folder
        string connectionString =
@"Server=(localdb)\MSSQLLocalDB;
Database=MessFeedbackDB;
Trusted_Connection=True;";

        public Form1()
        {
            InitializeComponent();
            InitializeFormDesign();
        }

        // Form Design
        private void InitializeFormDesign()
        {
            // Form Settings
            this.BackColor = System.Drawing.Color.White;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Header Panel Color
            if (roundedPanel1 != null)
            {
                roundedPanel1.BackColor =
                    System.Drawing.Color.FromArgb(255, 107, 53);
            }

            // Submit Button Style
            if (btnSubmit != null)
            {
                btnSubmit.BackColor =
                    System.Drawing.Color.FromArgb(255, 107, 53);

                btnSubmit.ForeColor = System.Drawing.Color.White;

                btnSubmit.FlatStyle = FlatStyle.Flat;
                btnSubmit.FlatAppearance.BorderSize = 0;
                btnSubmit.Cursor = Cursors.Hand;
            }

            // Clear Button Style
            if (btnClear != null)
            {
                btnClear.BackColor =
                    System.Drawing.Color.FromArgb(240, 240, 240);

                btnClear.FlatStyle = FlatStyle.Flat;
                btnClear.FlatAppearance.BorderSize = 0;
                btnClear.Cursor = Cursors.Hand;
            }

            // ComboBox Default Empty
            if (cmbRating != null)
            {
                cmbRating.SelectedIndex = -1;
            }

            if (cmbCategory != null)
            {
                cmbCategory.SelectedIndex = -1;
            }
        }

        // Submit Button Click
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // Validate Form
            if (!ValidateForm())
            {
                return;
            }

            // Get Form Values
            string studentName = textBox1.Text.Trim();

            string mealType = GetSelectedMealType();

            // Use null-safe retrieval for SelectedItem
            string rating = cmbRating.SelectedItem?.ToString() ?? string.Empty;

            string category = cmbCategory.SelectedItem?.ToString() ?? string.Empty;

            string comments = txtComments.Text.Trim();

            // Save Feedback
            bool isSaved = SaveFeedback(
                studentName,
                mealType,
                rating,
                category,
                comments);

            // Success Message
            if (isSaved)
            {
                MessageBox.Show(
                    "Feedback Submitted Successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Close the feedback form to return to welcome page so stats refresh
                this.Close();
            }
        }

        // Save Feedback into Database
        private bool SaveFeedback(
            string studentName,
            string mealType,
            string rating,
            string category,
            string comments)
        {
            try
            {
                using (SqlConnection con = DbHelper.GetOpenConnection())
                {
                    // Ensure Feedback table exists; create if missing.
                    string checkTable =
                        "IF OBJECT_ID('dbo.Feedback','U') IS NULL BEGIN " +
                        "CREATE TABLE dbo.Feedback (" +
                        "Id INT IDENTITY(1,1) PRIMARY KEY, " +
                        "StudentName NVARCHAR(200), " +
                        "MealType NVARCHAR(50), " +
                        "Rating NVARCHAR(50), " +
                        "Category NVARCHAR(100), " +
                        "Comments NVARCHAR(MAX), " +
                        "SubmittedAt DATETIME DEFAULT(GETDATE())" +
                        "); END";

                    using (SqlCommand chkCmd = new SqlCommand(checkTable, con))
                    {
                        chkCmd.ExecuteNonQuery();
                    }

                    string query =
                        "INSERT INTO dbo.Feedback " +
                        "(StudentName, MealType, Rating, Category, Comments) " +
                        "VALUES " +
                        "(@StudentName, @MealType, @Rating, @Category, @Comments)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Use explicit parameter types and sizes
                        cmd.Parameters.Add("@StudentName", System.Data.SqlDbType.NVarChar, 200).Value = (object)studentName ?? DBNull.Value;
                        cmd.Parameters.Add("@MealType", System.Data.SqlDbType.NVarChar, 50).Value = (object)mealType ?? DBNull.Value;
                        cmd.Parameters.Add("@Rating", System.Data.SqlDbType.NVarChar, 50).Value = (object)rating ?? DBNull.Value;
                        cmd.Parameters.Add("@Category", System.Data.SqlDbType.NVarChar, 100).Value = (object)category ?? DBNull.Value;
                        cmd.Parameters.Add("@Comments", System.Data.SqlDbType.NVarChar, -1).Value = (object)comments ?? DBNull.Value;

                        int rows = cmd.ExecuteNonQuery();

                        // Diagnostic: show which DB and how many rows were inserted
                        string dataDir = AppDomain.CurrentDomain.GetData("DataDirectory")?.ToString() ?? AppDomain.CurrentDomain.BaseDirectory;
                        string mdf = Path.Combine(dataDir, "MessFeedbackDB.mdf");
                        MessageBox.Show($"RowsInserted={rows}\nDatabase={con.Database}\nDataSource={con.DataSource}\nMdfPath={mdf}", "Insert Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        if (rows > 0)
                        {
                            return true;
                        }

                        MessageBox.Show("Data not saved.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error:\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Validate Form
        private bool ValidateForm()
        {
            // Student Name Validation
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show(
                    "Enter student name",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            // Meal Type Validation
            if (!rbBreakfast.Checked &&
                !rbLunch.Checked &&
                !rbDinner.Checked)
            {
                MessageBox.Show(
                    "Select meal type",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            // Rating Validation
            if (cmbRating.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Select rating",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            // Category Validation
            if (cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Select category",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            return true;
        }

        // Get Selected Meal Type
        private string GetSelectedMealType()
        {
            if (rbBreakfast.Checked)
            {
                return "Breakfast";
            }

            if (rbLunch.Checked)
            {
                return "Lunch";
            }

            if (rbDinner.Checked)
            {
                return "Dinner";
            }

            return "";
        }

        // Clear Form
        private void ClearForm()
        {
            textBox1.Clear();

            txtComments.Clear();

            rbBreakfast.Checked = false;
            rbLunch.Checked = false;
            rbDinner.Checked = false;

            cmbRating.SelectedIndex = -1;

            cmbCategory.SelectedIndex = -1;
        }

        // Clear Button
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // Open Admin Form
        private void button1_Click(object sender, EventArgs e)
        {
            Form2 adminForm = new Form2();

            adminForm.Show();

            this.Hide();
        }

        // Label Click Events
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        // ComboBox Event
        private void cmbRating_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }
    }
}