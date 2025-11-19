using DomainLayer;
using DomainLayer.Interfaces;
using LogicLayer;

namespace TechyLAB_project
{
    public partial class Form1 : Form
    {
        private readonly IStoreManagement storeManagement;
        public Form1(IStoreManagement storeManagement)
        {
            this.storeManagement = storeManagement;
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
            listView1.Columns.Add("Dimensions:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("Price:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("Product Type:", -2, HorizontalAlignment.Left);


        }

        private void LoadProducts()
        {
            var product = storeManagement.GetAllProducts();
            foreach (var detail in product)
            {
                var item = new ListViewItem(detail.ProductID.ToString());
                item.SubItems.Add(detail.ProductName.ToString());
                item.SubItems.Add(detail.Dimensions.ToString());
                item.SubItems.Add(detail.Price.ToString());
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
            var discountMethods = typeof(IDiscountType).GetMethods();
            foreach (var method in discountMethods)
            {
                // Add method names to ComboBox
                comboBox1.Items.Add(method.Name);
            }

            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0; 
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            var products = storeManagement.GetAllProducts();
            decimal discountedPrice;

            foreach (var product in products)
            {
                // Only apply discount to Device instances
                if (product is Device device)
                {
                    switch (comboBox1.SelectedItem.ToString())
                    {
                        case "New User":
                            discountedPrice = device.newUser(product);
                            break;
                        case "Black Friday":
                            discountedPrice = device.blackFriday(product);
                            break;
                        case "Year-End":
                            discountedPrice = device.yearEnd(product);
                            break;
                        case "Holiday Special":
                            discountedPrice = device.holidaySpecial(product);
                            break;
                        default:
                            MessageBox.Show("Invalid discount type selected.");
                            return;
                    }


                }

                if (product is Accessories accessories)
                {
                    switch (comboBox1.SelectedItem.ToString())
                    {
                        case "New User":
                            discountedPrice = accessories.newUser(product);
                            break;
                        case "Black Friday":
                            discountedPrice = accessories.blackFriday(product);
                            break;
                        case "Year-End":
                            discountedPrice = accessories.yearEnd(product);
                            break;
                        case "Holiday Special":
                            discountedPrice = accessories.holidaySpecial(product);
                            break;
                        default:
                            MessageBox.Show("Invalid discount type selected.");
                            return;
                    }


                }
            }

        }
    }
}
