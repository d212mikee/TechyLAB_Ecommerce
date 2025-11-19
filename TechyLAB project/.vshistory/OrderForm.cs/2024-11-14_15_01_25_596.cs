using DomainLayer;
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
    public partial class OrderForm : Form
    {
        private readonly IOrderManagement orderManagement;
        private readonly IUserManagement userManagement;
        private readonly IStoreManagement storeManagement;
        public OrderForm(IOrderManagement orderManagement, IUserManagement userManagement, IStoreManagement storeManagement)
        {
            this.orderManagement = orderManagement;
            this.userManagement = userManagement;
            this.storeManagement = storeManagement;
            InitializeComponent();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
