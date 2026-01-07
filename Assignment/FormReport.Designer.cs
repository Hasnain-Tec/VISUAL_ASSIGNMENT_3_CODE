namespace Assignment
{
    partial class FormReport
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
            label1 = new Label();
            btnRefreshData = new Button();
            dgvreports = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvreports).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(343, 81);
            label1.Name = "label1";
            label1.Size = new Size(397, 45);
            label1.TabIndex = 2;
            label1.Text = "Student Enrollment Report";
            // 
            // btnRefreshData
            // 
            btnRefreshData.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefreshData.Location = new Point(392, 165);
            btnRefreshData.Name = "btnRefreshData";
            btnRefreshData.Size = new Size(291, 53);
            btnRefreshData.TabIndex = 9;
            btnRefreshData.Text = "Refresh Data";
            btnRefreshData.UseVisualStyleBackColor = true;
            btnRefreshData.Click += btnRefreshData_Click;
            // 
            // dgvreports
            // 
            dgvreports.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvreports.Location = new Point(83, 244);
            dgvreports.Name = "dgvreports";
            dgvreports.RowHeadersWidth = 62;
            dgvreports.Size = new Size(1007, 332);
            dgvreports.TabIndex = 10;
            // 
            // FormReport
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1140, 656);
            Controls.Add(dgvreports);
            Controls.Add(btnRefreshData);
            Controls.Add(label1);
            Name = "FormReport";
            Text = "FormReport";
            ((System.ComponentModel.ISupportInitialize)dgvreports).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Button btnRefreshData;
        private DataGridView dgvreports;
    }
}