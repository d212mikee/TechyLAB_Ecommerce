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

            if (productDataRow != null)
            {
                textBox1.Text = productDataRow["productName"].ToString();
                textBox2.Text = productDataRow["dimensions"].ToString();
                textBox3.Text = productDataRow["price"].ToString();
                richTextBox1.Text = productDataRow["description"].ToString();
                if (decimal.TryParse(productDataRow["stockAmount"].ToString(), out decimal stockAmount))
                {
                    numericUpDown1.Value = stockAmount;
                }
                else
                {
                    MessageBox.Show("Invalid stock amount.");
                }
                textBox12.Text = productDataRow["image"].ToString();
                textBox4.Text = productDataRow["screenSize"].ToString();
                textBox5.Text = productDataRow["resolution"].ToString();
                textBox6.Text = productDataRow["storage"].ToString();
                textBox7.Text = productDataRow["RAM"].ToString();
                textBox8.Text = productDataRow["CPU"].ToString();
                textBox9.Text = productDataRow["GPU"].ToString();
                //string jobTitle = employeeDataRow["jobTitle"].ToString();
                //comboBox2.SelectedItem = jobTitle;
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
