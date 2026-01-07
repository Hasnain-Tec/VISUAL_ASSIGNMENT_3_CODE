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
    public partial class FormDepartment : Form
    {
        public FormDepartment()
        {
            InitializeComponent();
        }
        private void LoadDepts()
        {
            using (var db = new AppDbContext())
            {
                dgvDepts.DataSource = db.Departments.ToList();
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FormDepartment_Load(object sender, EventArgs e)
        {

        }

        private void btnDeptSave_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                db.Departments.Add(new Department { Name = txtDeptName.Text });
                db.SaveChanges();
                LoadDepts();
                txtDeptName.Clear();
            }
        }

        private void btnDeptDelete_Click(object sender, EventArgs e)
        {
            if (dgvDepts.CurrentRow == null) return;

            int id = (int)dgvDepts.CurrentRow.Cells["DepartmentId"].Value;

            var confirm = MessageBox.Show("Are you sure you want to delete this department?", "Confirm", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                using (var db = new AppDbContext())
                {
                    var dept = db.Departments.Find(id);
                    if (dept != null)
                    {
                        db.Departments.Remove(dept);
                        db.SaveChanges();

                        // Refresh grid
                        dgvDepts.DataSource = db.Departments.ToList();
                        txtDeptName.Clear();
                    }
                }
            }
        }

        private void btnDeptUpdate_Click(object sender, EventArgs e)
        {
            if (dgvDepts.CurrentRow == null) return;

            // Get the ID of the selected department from the DataGridView
            int id = (int)dgvDepts.CurrentRow.Cells["DepartmentId"].Value;

            using (var db = new AppDbContext())
            {
                var dept = db.Departments.Find(id);
                if (dept != null)
                {
                    dept.Name = txtDeptName.Text; // Update name from textbox
                    db.SaveChanges();

                    // Refresh grid
                    dgvDepts.DataSource = db.Departments.ToList();
                    MessageBox.Show("Department Updated!");
                }
            }
        }

        private void dgvDepts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDepts.CurrentRow != null)
            {
                txtDeptName.Text = dgvDepts.CurrentRow.Cells["Name"].Value.ToString();
            }
        }
    }
}
