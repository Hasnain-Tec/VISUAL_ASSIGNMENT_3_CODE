using Assignment3.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using YourProjectName.Data;

namespace Assignment
{
    public partial class FormStudent : Form
    {
        public FormStudent()
        {
            InitializeComponent();
        }

        private void FormStudent_Load(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                dgvStudents.DataSource = db.Students.ToList();

                // Fill the Dropdown with Departments
                cmbDepts.DataSource = db.Departments.ToList();
                cmbDepts.DisplayMember = "Name";
                cmbDepts.ValueMember = "DepartmentId";
            }
        }

        private void btnStudentSave_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                var std = new Student
                {
                    FullName = txtStdName.Text,
                    DepartmentId = (int)cmbDepts.SelectedValue
                };
                db.Students.Add(std);
                db.SaveChanges();
                dgvStudents.DataSource = db.Students.ToList(); // Refresh
            }
        }

        private void btnStudentUpdate_Click(object sender, EventArgs e)
        {
            if (dgvStudents.CurrentRow == null) return;

            // Get the Student ID from the selected row
            int id = (int)dgvStudents.CurrentRow.Cells["StudentId"].Value;

            using (var db = new AppDbContext())
            {
                var student = db.Students.Find(id);
                if (student != null)
                {
                    // Update values from the UI
                    student.FullName = txtStdName.Text;
                    student.DepartmentId = (int)cmbDepts.SelectedValue;

                    db.SaveChanges();

                    // Refresh the grid to show changes
                    dgvStudents.DataSource = db.Students.ToList();
                    MessageBox.Show("Student details updated successfully!");
                }
            }
        }

        private void btnStudentupDelete_Click(object sender, EventArgs e)
        {
            {
                if (dgvStudents.CurrentRow == null) return;

                int id = (int)dgvStudents.CurrentRow.Cells["StudentId"].Value;

                var result = MessageBox.Show("Are you sure you want to delete this student?", "Confirm", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    using (var db = new AppDbContext())
                    {
                        var student = db.Students.Find(id);
                        if (student != null)
                        {
                            db.Students.Remove(student);
                            db.SaveChanges();

                            // Refresh the grid
                            dgvStudents.DataSource = db.Students.ToList();
                            txtStdName.Clear();
                        }
                    }
                }
            }
        }

        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvStudents.CurrentRow != null)
            {
                txtStdName.Text = dgvStudents.CurrentRow.Cells["FullName"].Value.ToString();
                cmbDepts.SelectedValue = dgvStudents.CurrentRow.Cells["DepartmentId"].Value;
            }
        }
    }
}
