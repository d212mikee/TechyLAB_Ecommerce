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
    public partial class CreateAccountcs : Form
    {
        private readonly IuserManagement userManagement;
        
        public CreateAccountcs(IuserManagement userManagement)
        {
            this.userManagement = userManagement;
            InitializeComponent();
        }




    }
}
