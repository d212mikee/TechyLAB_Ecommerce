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
    public partial class ReviewForm : Form
    {
        private readonly IOrderManagement orderManagement;
        private readonly IUserManagement userManagement;
        private readonly IStoreManagement storeManagement;
        private readonly IReviewManagement reviewManagement;

        public ReviewForm(IReviewManagement reviewManagement, IUserManagement userManagement, IStoreManagement storeManagement, IOrderManagement orderManagement)
        {
            this.reviewManagement = reviewManagement;
            this.userManagement = userManagement;
            this.storeManagement = storeManagement;
            this.orderManagement = orderManagement;
            InitializeComponent();
            SetupListView();
            LoadReviews();
        }

        private void SetupListView()
        {

            listView1.View = View.Details;


            listView1.LabelEdit = false;

            listView1.AllowColumnReorder = true;

            listView1.FullRowSelect = true;

            listView1.GridLines = true;

            listView1.Sorting = SortOrder.Ascending;

            listView1.Columns.Add("ReviewID:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("Review:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("Rating:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("Review Date:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("UserID:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("ProductID:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("ProductName:", -2, HorizontalAlignment.Left);


        }

        private void LoadReviews()
        {
            listView1.Items.Clear();
            var order = reviewManagement.GetAllReviews();
            foreach (var detail in order)
            {
                var item = new ListViewItem(detail.ReviewID.ToString());
                item.SubItems.Add(detail.Reviews.ToString());
                item.SubItems.Add(detail.Rating.ToString());
                item.SubItems.Add(detail.ReviewDate.ToString());
                item.SubItems.Add(detail.UserID.ToString());
                item.SubItems.Add(detail.ProductID.ToString());
                item.SubItems.Add(detail.ProductName.ToString());
                listView1.Items.Add(item);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a review to delete.");
                return;
            }

            var selectedOrder = listView1.SelectedItems[0];
            int reviewID = int.Parse(selectedOrder.SubItems[0].Text);

            var confirmation = MessageBox.Show("Delete this review?", "Confirm Removal", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmation == DialogResult.Yes)
            {
                reviewManagement.RemoveReview(reviewID);
                LoadReviews();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1(storeManagement, orderManagement, userManagement, reviewManagement);
            form.Show();
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            OrderForm orderForm = new OrderForm(orderManagement, userManagement, storeManagement, reviewManagement);
            orderForm.Show();
            this.Close();
        }
    }
}
