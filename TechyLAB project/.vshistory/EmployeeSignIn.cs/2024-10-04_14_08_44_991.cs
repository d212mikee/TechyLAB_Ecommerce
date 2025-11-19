using LogicLayer;
using LogicLayer.ManagementInterfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TechyLAB_project
{
    public partial class EmployeeSignIn : Form
    {
        private readonly IuserManagement userManagement;
        public EmployeeSignIn(IuserManagement userManagement)
        {
            this.userManagement = userManagement;
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CreateAccountcs createAccountcs = new CreateAccountcs(userManagement);
            createAccountcs.Show();
        }
    }
}
