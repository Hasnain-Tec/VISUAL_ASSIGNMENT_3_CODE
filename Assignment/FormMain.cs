using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            new FormReport().ShowDialog();
        }

        private void btnGoDept_Click(object sender, EventArgs e)
        {
            new FormDepartment().ShowDialog();

        }

        private void btnGoStudent_Click(object sender, EventArgs e)
        {
            new FormStudent().ShowDialog();
        }
    }
}
