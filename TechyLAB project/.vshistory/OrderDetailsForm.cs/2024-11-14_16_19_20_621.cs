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
            SetupListView();
            LoadOrderInfo();
        }

        private void SetupListView()
        {
            // Set the view to show details
            listView1.View = View.Details;

            // Allow the user to edit item text
            listView1.LabelEdit = false;

            // Allow the user to rearrange columns
            listView1.AllowColumnReorder = true;

            // Select the item and subitems when selection is made
            listView1.FullRowSelect = true;

            listView1.GridLines = true;

            listView1.Sorting = SortOrder.Ascending;

            listView1.Columns.Add("Product ID:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("Product Name:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("Price:", -2, HorizontalAlignment.Left);

        }

        private void LoadOrderInfo()
        {
            DataTable orderDataTable = orderManagement.GetOrderDetailsById(orderID);

            if (orderDataTable.Rows.Count > 0)
            {
                // Assuming that user and shipping details are the same for all rows
                DataRow userInfoRow = orderDataTable.Rows[0];

                label17.Text = userInfoRow["userName"].ToString();
                label18.Text = userInfoRow["address"].ToString();
                label19.Text = userInfoRow["city"].ToString();
                label20.Text = userInfoRow["zipCode"].ToString();
                label21.Text = userInfoRow["country"].ToString();
                label22.Text = userInfoRow["phoneNumber"].ToString();

                listView1.Items.Clear(); // Clear existing items in case of reload

                // Populate ListView with each product's details
                foreach (DataRow detail in orderDataTable.Rows)
                {
                    var item = new ListViewItem(detail["productID"].ToString());
                    item.SubItems.Add(detail["productName"].ToString());
                    item.SubItems.Add(detail["price"].ToString());
                    listView1.Items.Add(item);
                }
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
