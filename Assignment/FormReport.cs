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
    public partial class FormReport : Form
    {
        public FormReport()
        {
            InitializeComponent();
        }

        private void btnRefreshData_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                // This is a LINQ "Select" that joins the two tables
                var reportData = db.Students.Select(s => new {
                    ID = s.StudentId,
                    Student_Name = s.FullName,
                    Department = s.Department.Name // This comes from the Department entity
                }).ToList();

                dgvreports.DataSource = reportData;
            }
        }
    }
}
