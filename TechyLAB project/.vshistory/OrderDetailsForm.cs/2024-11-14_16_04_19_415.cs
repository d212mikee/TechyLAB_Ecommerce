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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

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
            LoadOrderInfo();
        }

        private void LoadOrderInfo()
        {
            DataRow orderDataRow = orderManagement.GetOrderDetailsById(orderID);

            if (orderDataRow != null)
            {
                label17.Text = orderDataRow["userName"].ToString();
                label18.Text = orderDataRow["address"].ToString();
                label19.Text = orderDataRow["city"].ToString();
                label20.Text = orderDataRow["zipCode"].ToString();
                label21.Text = orderDataRow["country"].ToString();
                label22.Text = orderDataRow["phoneNumber"].ToString();
                
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
