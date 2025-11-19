using DomainLayer;
using DomainLayer.Interfaces;
using LogicLayer;
using LogicLayer.ManagementInterfaces;
using DomainLayer.Discounts;
using DomainLayer.ClassModels;

namespace TechyLAB_project
{
    public partial class Form1 : Form
    {
        private readonly IStoreManagement storeManagement;
        private readonly IOrderManagement orderManagement;
        private readonly IUserManagement userManagement;
        private readonly IReviewManagement reviewManagement;
        public Form1(IStoreManagement storeManagement, IOrderManagement orderManagement, IUserManagement userManagement, IReviewManagement reviewManagement)
        {
            this.storeManagement = storeManagement;
            this.orderManagement = orderManagement;
            this.userManagement = userManagement;
            this.reviewManagement = reviewManagement;
            InitializeComponent();
            SetupListView();
            LoadProducts();
            PopulateDiscountComboBox();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddingProduct addingProduct = new AddingProduct(storeManagement);
            addingProduct.Show();
        }

        private void SetupListView()
        {

            listView1.View = View.Details;

            listView1.LabelEdit = false;

            listView1.AllowColumnReorder = true;

            listView1.FullRowSelect = true;

            listView1.GridLines = true;

            listView1.Sorting = SortOrder.Ascending;

            listView1.Columns.Add("Product ID:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("Product Name:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("Dimensions:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("Price:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("Original Price:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("Product Type:", -2, HorizontalAlignment.Left);


        }

        private void LoadProducts()
        {
            listView1.Items.Clear();
            IEnumerable<Product> products;

            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {

                products = storeManagement.SearchProducts(textBox1.Text);
            }
            else
            {

                products = storeManagement.GetAllProductsForDesktop();
            }

            foreach (var detail in products)
            {
                var item = new ListViewItem(detail.ProductID.ToString());
                item.SubItems.Add(detail.ProductName.ToString());
                item.SubItems.Add(detail.Dimensions.ToString());
                item.SubItems.Add(detail.Price.ToString());
                item.SubItems.Add(detail.OriginalPrice.ToString());
                item.SubItems.Add(detail.ProductType.ToString());
                listView1.Items.Add(item);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a product to delete.");
                return;
            }

            var selectedProduct = listView1.SelectedItems[0];
            int productID = int.Parse(selectedProduct.SubItems[0].Text);

            var confirmation = MessageBox.Show("Are you sure you want to delete this product?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmation == DialogResult.Yes)
            {
                storeManagement.RemoveProduct(productID);
                LoadProducts();

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a product to update.");
                return;
            }

            var selectedProduct = listView1.SelectedItems[0];
            int productID = int.Parse(selectedProduct.SubItems[0].Text);

            var update = new UpdateProduct(productID, storeManagement);
            update.Show();
        }

        private void PopulateDiscountComboBox()
        {
            var discountTypes = typeof(IDiscountType).Assembly.GetTypes()
            .Where(t => typeof(IDiscountType).IsAssignableFrom(t) && t.IsClass && !t.IsAbstract);

            // Add each discount type to the ComboBox
            foreach (var discountType in discountTypes)
            {
                comboBox1.Items.Add(discountType.Name);
            }

            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
        private Dictionary<string, IDiscountType> discountTypes = new Dictionary<string, IDiscountType>
        {
            { "BlackFriday", new BlackFriday() },
            { "YearEnd", new YearEnd() },
            { "HolidaySpecial", new HolidaySpecial() }
        };

        private void button9_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a product to add a discount.");
                return;
            }
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select a discount type.");
                return;
            }

            var selectedProduct = listView1.SelectedItems[0];
            int productID = int.Parse(selectedProduct.SubItems[0].Text);

            var discountTypeName = comboBox1.SelectedItem.ToString();

            // Check if the discount type exists in the dictionary
            if (discountTypes.ContainsKey(discountTypeName))
            {
                // Retrieve the appropriate discount type from the dictionary
                var discountType = discountTypes[discountTypeName];

                var confirmation = MessageBox.Show("Are you sure you want to apply the discount?", "Confirm Discount", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmation == DialogResult.Yes)
                {
                    storeManagement.ApplyDiscountToProduct(productID, discountType);
                    LoadProducts();
                }

            }
            else
            {
                MessageBox.Show("Could not apply discount type.");
            }

        }



        private void button5_Click(object sender, EventArgs e)
        {
            OrderForm orderForm = new OrderForm(orderManagement, userManagement, storeManagement, reviewManagement);
            orderForm.Show();
            this.Close();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a product to reset its price.");
                return;
            }

            var selectedProduct = listView1.SelectedItems[0];
            int productID = int.Parse(selectedProduct.SubItems[0].Text);

            var confirmation = MessageBox.Show("Are you sure you want to reset the discount?", "Confirm Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmation == DialogResult.Yes)
            {
                storeManagement.ResetToOriginalPrice(productID);
                LoadProducts();

            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ReviewForm review = new ReviewForm(reviewManagement, userManagement, storeManagement, orderManagement);
            review.Show();
            this.Close();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            SpecsEquivalents equivalents = new SpecsEquivalents(storeManagement);
            equivalents.Show();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
