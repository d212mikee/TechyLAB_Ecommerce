using DomainLayer;
using DomainLayer.Interfaces;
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
        private readonly IReviewManagement reviewManagement;
        public OrderForm(IOrderManagement orderManagement, IUserManagement userManagement, IStoreManagement storeManagement, IReviewManagement reviewManagement)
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
            var order = orderManagement.GetProccessedOrders();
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

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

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

        private void button1_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a order to dispatch.");
                return;
            }

            var selectedOrder = listView1.SelectedItems[0];
            int orderID = int.Parse(selectedOrder.SubItems[0].Text);

            var confirmation = MessageBox.Show("Dispatch this order?", "Confirm Dispatch", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmation == DialogResult.Yes)
            {
                orderManagement.DispatchOrder(orderID);
                LoadOrders();
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            var delivery = new DeliveryForm(orderManagement, userManagement, storeManagement, reviewManagement);
            delivery.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var orderHistory = new OrderHistoryForm(orderManagement, userManagement, storeManagement);
            orderHistory.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 productForm = new Form1(storeManagement, orderManagement, userManagement, reviewManagement);
            productForm.Show();
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ReviewForm reviewForm = new ReviewForm(reviewManagement, userManagement, storeManagement, orderManagement);
            reviewForm.Show();
            this.Close();
        }
    }
}
