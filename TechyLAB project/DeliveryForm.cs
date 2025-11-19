using LogicLayer.ManagementInterfaces;
using LogicLayer;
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
    public partial class DeliveryForm : Form
    {
        private readonly IOrderManagement orderManagement;
        private readonly IUserManagement userManagement;
        private readonly IStoreManagement storeManagement;
        private readonly IReviewManagement reviewManagement;
        public DeliveryForm(IOrderManagement orderManagement, IUserManagement userManagement, IStoreManagement storeManagement, IReviewManagement reviewManagement)
        {
            this.orderManagement = orderManagement;
            this.userManagement = userManagement;
            this.storeManagement = storeManagement;
            this.reviewManagement = reviewManagement;
            InitializeComponent();
            SetupListView();
            LoadOrders();
            
        }

        private void SetupListView()
        {

            listView1.View = View.Details;


            listView1.LabelEdit = false;


            listView1.AllowColumnReorder = true;


            listView1.FullRowSelect = true;

            listView1.GridLines = true;

            listView1.Sorting = SortOrder.Ascending;

            listView1.Columns.Add("Order ID:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("User ID:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("OrderDate:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("Status:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("Total Price:", -2, HorizontalAlignment.Left);

        }

        private void LoadOrders()
        {
            listView1.Items.Clear();
            var order = orderManagement.GetDispatchedOrders();
            foreach (var detail in order)
            {
                var item = new ListViewItem(detail.OrderID.ToString());
                item.SubItems.Add(detail.UserID.ToString());
                item.SubItems.Add(detail.OrderDate.ToString());
                item.SubItems.Add(detail.Status.ToString());
                item.SubItems.Add(detail.TotalPrice.ToString());
                listView1.Items.Add(item);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a order to view.");
                return;
            }

            var selectedOrder = listView1.SelectedItems[0];
            int orderID = int.Parse(selectedOrder.SubItems[0].Text);

            var view = new OrderDetailsForm(orderID, orderManagement);
            view.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an order to finish.");
                return;
            }

            var selectedOrder = listView1.SelectedItems[0];
            int orderID = int.Parse(selectedOrder.SubItems[0].Text);

            var confirmation = MessageBox.Show("Are you sure you have delivered this order?", "Confirm delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmation == DialogResult.Yes)
            {
                orderManagement.FinishOrder(orderID);
                LoadOrders();
            }
        }
    }
}
