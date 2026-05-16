namespace messFeedback2
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            roundedPanel1 = new RoundedPanel();
            label3 = new Label();
            label1 = new Label();
            lblTitle = new Label();
            lblAvgTop = new Label();
            lblSubtitle = new Label();
            label2 = new Label();
            button1 = new Button();
            button2 = new Button();
            panel1 = new Panel();
            label5 = new Label();
            label4 = new Label();
            lblTotalValue = new Label();
            lblAvgValue = new Label();
            lblWeekValue = new Label();
            button3 = new Button();
            roundedPanel1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // roundedPanel1
            // 
            roundedPanel1.BackColor = Color.FromArgb(255, 128, 0);
            roundedPanel1.BorderColor = Color.Black;
            roundedPanel1.BorderWidth = 1;
            roundedPanel1.Controls.Add(label3);
            roundedPanel1.Controls.Add(label1);
            roundedPanel1.Controls.Add(lblTitle);
            roundedPanel1.Controls.Add(lblAvgTop);
            roundedPanel1.CornerRadius = 20;
            roundedPanel1.Location = new Point(1, 15);
            roundedPanel1.Margin = new Padding(4);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Size = new Size(1585, 178);
            roundedPanel1.TabIndex = 14;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(639, 109);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(211, 32);
            label3.TabIndex = 3;
            label3.Text = "Cafe By The Valley";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(265, 44);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(94, 65);
            label1.TabIndex = 2;
            label1.Text = "🍽️";
            label1.Click += label1_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(355, 44);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(797, 65);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Mess Feedback System - Welcome";
            // 
            // lblAvgTop
            // 
            lblAvgTop.BackColor = Color.Transparent;
            lblAvgTop.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblAvgTop.ForeColor = Color.White;
            lblAvgTop.Location = new Point(558, 244);
            lblAvgTop.Margin = new Padding(4, 0, 4, 0);
            lblAvgTop.Name = "lblAvgTop";
            lblAvgTop.Size = new Size(250, 62);
            lblAvgTop.TabIndex = 10;
            lblAvgTop.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.FromArgb(128, 128, 255);
            lblSubtitle.Location = new Point(673, 0);
            lblSubtitle.Margin = new Padding(4, 0, 4, 0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(189, 32);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Average Rating";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(25, 209);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(479, 32);
            label2.TabIndex = 3;
            label2.Text = "Welcome! Please select an option below:";
            // 
            // button1
            // 
            button1.BackColor = Color.RoyalBlue;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(255, 271);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(554, 125);
            button1.TabIndex = 15;
            button1.Text = "Submit Feedback";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(255, 128, 0);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Location = new Point(816, 271);
            button2.Margin = new Padding(4);
            button2.Name = "button2";
            button2.Size = new Size(559, 125);
            button2.TabIndex = 16;
            button2.Text = "Admin Dashboard";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.LightGray;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(lblSubtitle);
            panel1.Controls.Add(lblTotalValue);
            panel1.Controls.Add(lblAvgValue);
            panel1.Controls.Add(lblWeekValue);
            panel1.Location = new Point(39, 438);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1510, 214);
            panel1.TabIndex = 18;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Green;
            label5.Location = new Point(1148, 0);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(129, 32);
            label5.TabIndex = 5;
            label5.Text = "This Week";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Red;
            label4.Location = new Point(126, 0);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(194, 32);
            label4.TabIndex = 4;
            label4.Text = "Total Feedbacks";
            // 
            // lblTotalValue
            // 
            lblTotalValue.AutoSize = true;
            lblTotalValue.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTotalValue.ForeColor = Color.Black;
            lblTotalValue.Location = new Point(175, 50);
            lblTotalValue.Margin = new Padding(4, 0, 4, 0);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Size = new Size(64, 74);
            lblTotalValue.TabIndex = 6;
            lblTotalValue.Text = "0";
            // 
            // lblAvgValue
            // 
            lblAvgValue.AutoSize = true;
            lblAvgValue.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblAvgValue.ForeColor = Color.Black;
            lblAvgValue.Location = new Point(700, 50);
            lblAvgValue.Margin = new Padding(4, 0, 4, 0);
            lblAvgValue.Name = "lblAvgValue";
            lblAvgValue.Size = new Size(111, 74);
            lblAvgValue.TabIndex = 7;
            lblAvgValue.Text = "0.0";
            // 
            // lblWeekValue
            // 
            lblWeekValue.AutoSize = true;
            lblWeekValue.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblWeekValue.ForeColor = Color.Black;
            lblWeekValue.Location = new Point(1200, 50);
            lblWeekValue.Margin = new Padding(4, 0, 4, 0);
            lblWeekValue.Name = "lblWeekValue";
            lblWeekValue.Size = new Size(64, 74);
            lblWeekValue.TabIndex = 8;
            lblWeekValue.Text = "0";
            // 
            // button3
            // 
            button3.BackColor = Color.LightGray;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Location = new Point(692, 681);
            button3.Margin = new Padding(4);
            button3.Name = "button3";
            button3.Size = new Size(188, 44);
            button3.TabIndex = 19;
            button3.Text = "Exit";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1586, 754);
            Controls.Add(button3);
            Controls.Add(panel1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(roundedPanel1);
            Cursor = Cursors.Hand;
            Margin = new Padding(4);
            Name = "Form3";
            Text = "Form3";
            roundedPanel1.ResumeLayout(false);
            roundedPanel1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RoundedPanel roundedPanel1;
        private Label lblSubtitle;
        private Label lblTitle;
        private Label label1;
        private Label label2;
        private Button button1;
        private Button button2;
        private Panel panel1;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button button3;
        private Label lblTotalValue;
        private Label lblAvgValue;
        private Label lblWeekValue;
        private Label lblTotalTop;
        private Label lblAvgTop;
    }
}