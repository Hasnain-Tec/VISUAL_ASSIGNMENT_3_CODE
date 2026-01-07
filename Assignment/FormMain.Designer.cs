namespace Assignment
{
    partial class FormMain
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
            SMS = new Label();
            btnGoDept = new Button();
            btnGoStudent = new Button();
            btnGoReport = new Button();
            SuspendLayout();
            // 
            // SMS
            // 
            SMS.AutoSize = true;
            SMS.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SMS.Location = new Point(469, 118);
            SMS.Name = "SMS";
            SMS.Size = new Size(443, 45);
            SMS.TabIndex = 0;
            SMS.Text = "School Management System";
            SMS.Click += label1_Click;
            // 
            // btnGoDept
            // 
            btnGoDept.Location = new Point(313, 246);
            btnGoDept.Name = "btnGoDept";
            btnGoDept.Size = new Size(205, 75);
            btnGoDept.TabIndex = 1;
            btnGoDept.Text = "Manage Departments";
            btnGoDept.UseVisualStyleBackColor = true;
            btnGoDept.Click += btnGoDept_Click;
            // 
            // btnGoStudent
            // 
            btnGoStudent.Location = new Point(603, 246);
            btnGoStudent.Name = "btnGoStudent";
            btnGoStudent.Size = new Size(205, 75);
            btnGoStudent.TabIndex = 2;
            btnGoStudent.Text = "Manage Students";
            btnGoStudent.UseVisualStyleBackColor = true;
            btnGoStudent.Click += btnGoStudent_Click;
            // 
            // btnGoReport
            // 
            btnGoReport.Location = new Point(960, 246);
            btnGoReport.Name = "btnGoReport";
            btnGoReport.Size = new Size(205, 75);
            btnGoReport.TabIndex = 3;
            btnGoReport.Text = "View Summary Report";
            btnGoReport.UseVisualStyleBackColor = true;
            btnGoReport.Click += button3_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1749, 638);
            Controls.Add(btnGoReport);
            Controls.Add(btnGoStudent);
            Controls.Add(btnGoDept);
            Controls.Add(SMS);
            Name = "FormMain";
            Text = "FormMain";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label SMS;
        private Button btnGoDept;
        private Button btnGoStudent;
        private Button btnGoReport;
    }
}