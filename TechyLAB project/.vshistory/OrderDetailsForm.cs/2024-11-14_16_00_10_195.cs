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
    public partial class OrderDetailsForm : Form
    {
        private readonly int orderID;
        private readonly IOrderManagement orderManagement;
        public OrderDetailsForm(int orderID, IOrderManagement orderManagement)
        {
            this.orderID = orderID;
            this.orderManagement = orderManagement;
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
