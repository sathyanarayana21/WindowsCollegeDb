using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsCollegeDb.Admin;

namespace WindowsCollegeDb
{
    public partial class DashBoard : Form
    {
        public DashBoard()
        {
            InitializeComponent();
        }

        private void btnAdmin(object sender, EventArgs e)
        {
            AdminLoginForm ObjAdminLogin=new AdminLoginForm();
            ObjAdminLogin.ShowDialog(this);
        }

        private void btnTeacher(object sender, EventArgs e)
        {

        }

        private void btnStudent(object sender, EventArgs e)
        {

        }
    }
}
