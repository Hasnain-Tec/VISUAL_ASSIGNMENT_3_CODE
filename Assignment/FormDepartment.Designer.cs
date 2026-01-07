namespace Assignment
{
    partial class FormDepartment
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
            btnDeptSave = new Button();
            label1 = new Label();
            txtDeptName = new TextBox();
            btnDeptUpdate = new Button();
            btnDeptDelete = new Button();
            dgvDepts = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDepts).BeginInit();
            SuspendLayout();
            // 
            // btnDeptSave
            // 
            btnDeptSave.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeptSave.Location = new Point(358, 287);
            btnDeptSave.Name = "btnDeptSave";
            btnDeptSave.Size = new Size(114, 53);
            btnDeptSave.TabIndex = 0;
            btnDeptSave.Text = "Save";
            btnDeptSave.UseVisualStyleBackColor = true;
            btnDeptSave.Click += btnDeptSave_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(358, 186);
            label1.Name = "label1";
            label1.Size = new Size(163, 25);
            label1.TabIndex = 1;
            label1.Text = "Department Name:";
            label1.Click += label1_Click;
            // 
            // txtDeptName
            // 
            txtDeptName.Location = new Point(538, 183);
            txtDeptName.Name = "txtDeptName";
            txtDeptName.Size = new Size(471, 31);
            txtDeptName.TabIndex = 2;
            // 
            // btnDeptUpdate
            // 
            btnDeptUpdate.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeptUpdate.Location = new Point(588, 287);
            btnDeptUpdate.Name = "btnDeptUpdate";
            btnDeptUpdate.Size = new Size(141, 53);
            btnDeptUpdate.TabIndex = 3;
            btnDeptUpdate.Text = "Update";
            btnDeptUpdate.UseVisualStyleBackColor = true;
            btnDeptUpdate.Click += btnDeptUpdate_Click;
            // 
            // btnDeptDelete
            // 
            btnDeptDelete.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeptDelete.Location = new Point(868, 287);
            btnDeptDelete.Name = "btnDeptDelete";
            btnDeptDelete.Size = new Size(141, 53);
            btnDeptDelete.TabIndex = 4;
            btnDeptDelete.Text = "Delete";
            btnDeptDelete.UseVisualStyleBackColor = true;
            btnDeptDelete.Click += btnDeptDelete_Click;
            // 
            // dgvDepts
            // 
            dgvDepts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDepts.Location = new Point(300, 378);
            dgvDepts.Name = "dgvDepts";
            dgvDepts.RowHeadersWidth = 62;
            dgvDepts.Size = new Size(796, 332);
            dgvDepts.TabIndex = 5;
            dgvDepts.CellClick += dgvDepts_CellClick;
            // 
            // FormDepartment
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1396, 733);
            Controls.Add(dgvDepts);
            Controls.Add(btnDeptDelete);
            Controls.Add(btnDeptUpdate);
            Controls.Add(txtDeptName);
            Controls.Add(label1);
            Controls.Add(btnDeptSave);
            Name = "FormDepartment";
            Text = "FormDepartment";
            Load += FormDepartment_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDepts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDeptSave;
        private Label label1;
        private TextBox txtDeptName;
        private Button btnDeptUpdate;
        private Button btnDeptDelete;
        private DataGridView dgvDepts;
    }
}