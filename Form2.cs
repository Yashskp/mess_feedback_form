using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.IO;

namespace messFeedback2
{
    public partial class Form2 : Form
    {
        private readonly string? adminUser;

        public Form2()
        {
            InitializeComponent();
            SetupDataGridView();
            LoadDataFromDb();
        }

        public Form2(string username) : this()
        {
            adminUser = username;
            // Show username on the header
            if (!string.IsNullOrEmpty(username))
            {
                lblTitle.Text = $"ADMIN DASHBOARD - {username}";
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();

            try
            {
                using (var con = DbHelper.GetOpenConnection())
                using (var cmd = new Microsoft.Data.SqlClient.SqlCommand())
                {
                    cmd.Connection = con;
                    var where = new System.Text.StringBuilder();

                    if (comboBox1.SelectedItem != null && comboBox1.SelectedItem.ToString() != "All")
                    {
                        where.Append("MealType = @meal");
                        cmd.Parameters.AddWithValue("@meal", comboBox1.SelectedItem.ToString());
                    }

                    if (comboBox2.SelectedItem != null && comboBox2.SelectedItem.ToString() != "All")
                    {
                        if (where.Length > 0) where.Append(" AND ");
                        // Assuming comboBox2 value like '5 Stars' -> extract numeric
                        var val = comboBox2.SelectedItem.ToString().Split(' ')[0];
                        where.Append("LEFT(Rating, CHARINDEX(' ', Rating + ' ') - 1) = @rating");
                        cmd.Parameters.AddWithValue("@rating", val);
                    }

                    if (comboBox3.SelectedItem != null && comboBox3.SelectedItem.ToString() != "All")
                    {
                        if (where.Length > 0) where.Append(" AND ");
                        where.Append("Category = @cat");
                        cmd.Parameters.AddWithValue("@cat", comboBox3.SelectedItem.ToString());
                    }

                    string sql = "SELECT StudentName, MealType, Rating, Category, Comments, SubmittedAt FROM dbo.Feedback";
                    if (where.Length > 0) sql += " WHERE " + where.ToString();
                    sql += " ORDER BY SubmittedAt DESC";

                    cmd.CommandText = sql;
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var student = reader["StudentName"]?.ToString();
                            var meal = reader["MealType"]?.ToString();
                            var rating = reader["Rating"]?.ToString();
                            var category = reader["Category"]?.ToString();
                            var comments = reader["Comments"]?.ToString();
                            var dt = reader["SubmittedAt"] == DBNull.Value ? string.Empty : Convert.ToDateTime(reader["SubmittedAt"]).ToString("dd/MM/yyyy hh:mm tt");

                            dataGridView1.Rows.Add(student, meal, rating, category, comments, dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form2_Shown(object sender, EventArgs e)
        {
            LoadDataFromDb();
        }

        // Setup DataGridView columns
        private void SetupDataGridView()
        {
            // Clear any existing columns
            dataGridView1.Columns.Clear();

            // Add columns
            dataGridView1.Columns.Add("StudentName", "Student Name");
            dataGridView1.Columns.Add("MealType", "Meal Type");
            dataGridView1.Columns.Add("Rating", "Rating");
            dataGridView1.Columns.Add("Category", "Category");
            dataGridView1.Columns.Add("Comments", "Comments");
            dataGridView1.Columns.Add("DateTime", "Date & Time");

            // Set column widths
            dataGridView1.Columns["StudentName"].Width = 120;
            dataGridView1.Columns["MealType"].Width = 80;
            dataGridView1.Columns["Rating"].Width = 80;
            dataGridView1.Columns["Category"].Width = 100;
            dataGridView1.Columns["Comments"].Width = 200;
            dataGridView1.Columns["DateTime"].Width = 140;
        }

        private void LoadDataFromDb()
        {
            dataGridView1.Rows.Clear();

            try
            {
                using (var con = DbHelper.GetOpenConnection())
                using (var cmd = new SqlCommand("SELECT StudentName, MealType, Rating, Category, Comments, SubmittedAt FROM dbo.Feedback ORDER BY SubmittedAt DESC", con))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var student = reader["StudentName"]?.ToString();
                        var meal = reader["MealType"]?.ToString();
                        var rating = reader["Rating"]?.ToString();
                        var category = reader["Category"]?.ToString();
                        var comments = reader["Comments"]?.ToString();
                        var dt = reader["SubmittedAt"] == DBNull.Value ? string.Empty : Convert.ToDateTime(reader["SubmittedAt"]).ToString("dd/MM/yyyy hh:mm tt");

                        dataGridView1.Rows.Add(student, meal, rating, category, comments, dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Back button - close this form and show feedback form
        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 feedbackForm = new Form1();
            feedbackForm.Show(); // Show feedback form
            this.Close(); // Close admin form
        }

        // Refresh button
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDataFromDb(); // Reload data
            MessageBox.Show("Data refreshed!", "Success");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}