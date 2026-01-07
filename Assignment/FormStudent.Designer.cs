namespace Assignment
{
    partial class FormStudent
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
            StudentName = new Label();
            txtStdName = new TextBox();
            dgvStudents = new DataGridView();
            Label2 = new Label();
            cmbDepts = new ComboBox();
            btnStudentupDelete = new Button();
            btnStudentUpdate = new Button();
            btnStudentSave = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // StudentName
            // 
            StudentName.AutoSize = true;
            StudentName.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            StudentName.Location = new Point(84, 33);
            StudentName.Name = "StudentName";
            StudentName.Size = new Size(290, 45);
            StudentName.TabIndex = 0;
            StudentName.Text = "Student Full Name:";
            // 
            // txtStdName
            // 
            txtStdName.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStdName.Location = new Point(448, 33);
            txtStdName.Name = "txtStdName";
            txtStdName.Size = new Size(302, 50);
            txtStdName.TabIndex = 2;
            // 
            // dgvStudents
            // 
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(12, 444);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.RowHeadersWidth = 62;
            dgvStudents.Size = new Size(1007, 332);
            dgvStudents.TabIndex = 3;
            dgvStudents.CellClick += dgvStudents_CellClick;
            // 
            // Label2
            // 
            Label2.AutoSize = true;
            Label2.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Label2.Location = new Point(84, 156);
            Label2.Name = "Label2";
            Label2.Size = new Size(291, 45);
            Label2.TabIndex = 4;
            Label2.Text = "Select Department:";
            // 
            // cmbDepts
            // 
            cmbDepts.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepts.FormattingEnabled = true;
            cmbDepts.Location = new Point(448, 169);
            cmbDepts.Name = "cmbDepts";
            cmbDepts.Size = new Size(300, 33);
            cmbDepts.TabIndex = 5;
            // 
            // btnStudentupDelete
            // 
            btnStudentupDelete.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStudentupDelete.Location = new Point(724, 331);
            btnStudentupDelete.Name = "btnStudentupDelete";
            btnStudentupDelete.Size = new Size(129, 53);
            btnStudentupDelete.TabIndex = 6;
            btnStudentupDelete.Text = "Delete";
            btnStudentupDelete.UseVisualStyleBackColor = true;
            btnStudentupDelete.Click += btnStudentupDelete_Click;
            // 
            // btnStudentUpdate
            // 
            btnStudentUpdate.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStudentUpdate.Location = new Point(412, 331);
            btnStudentUpdate.Name = "btnStudentUpdate";
            btnStudentUpdate.Size = new Size(147, 53);
            btnStudentUpdate.TabIndex = 7;
            btnStudentUpdate.Text = "Update";
            btnStudentUpdate.UseVisualStyleBackColor = true;
            btnStudentUpdate.Click += btnStudentUpdate_Click;
            // 
            // btnStudentSave
            // 
            btnStudentSave.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStudentSave.Location = new Point(120, 331);
            btnStudentSave.Name = "btnStudentSave";
            btnStudentSave.Size = new Size(114, 53);
            btnStudentSave.TabIndex = 8;
            btnStudentSave.Text = "Save";
            btnStudentSave.UseVisualStyleBackColor = true;
            btnStudentSave.Click += btnStudentSave_Click;
            // 
            // FormStudent
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1020, 795);
            Controls.Add(btnStudentSave);
            Controls.Add(btnStudentUpdate);
            Controls.Add(btnStudentupDelete);
            Controls.Add(cmbDepts);
            Controls.Add(Label2);
            Controls.Add(dgvStudents);
            Controls.Add(txtStdName);
            Controls.Add(StudentName);
            Name = "FormStudent";
            Text = "FormStudent";
            Load += FormStudent_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label StudentName;
        private Button button1;
        private TextBox txtStdName;
        private DataGridView dgvStudents;
        private Label Label2;
        private ComboBox cmbDepts;
        private Button btnStudentupDelete;
        private Button btnStudentUpdate;
        private Button btnStudentSave;
    }
}