using DomainLayer;
using LogicLayer;
using Microsoft.VisualBasic.ApplicationServices;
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
    public partial class UpdateProduct : Form
    {
        private readonly int productID;
        private readonly IStoreManagement storeManagement;

        public UpdateProduct(int productID, IStoreManagement storeManagement)
        {
            this.productID = productID;
            this.storeManagement = storeManagement;
            InitializeComponent();
            LoadDeviceInfo();
            LoadAccessoriesInfo();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string productName = textBox1.Text;
                string dimensions = textBox2.Text;
                string priceText = textBox3.Text;
                decimal price;
                if (!decimal.TryParse(priceText, out price))
                {
                    throw new ArgumentException("Price must be a valid integer.");
                }
                string description = richTextBox1.Text;
                int stockAmount = Convert.ToInt32(numericUpDown1.Value);
                string image = textBox12.Text;
                string screenSize = textBox4.Text;
                string resolution = textBox5.Text;
                string storage = textBox6.Text;
                string RAM = textBox7.Text;
                string CPU = textBox8.Text;
                string GPU = textBox9.Text;

                if (string.IsNullOrWhiteSpace(productName) ||
                    string.IsNullOrWhiteSpace(dimensions) ||
                    string.IsNullOrWhiteSpace(priceText) ||
                    string.IsNullOrWhiteSpace(description) ||
                    string.IsNullOrWhiteSpace(screenSize) ||
                    string.IsNullOrWhiteSpace(resolution) ||
                    string.IsNullOrWhiteSpace(storage) ||
                    string.IsNullOrWhiteSpace(RAM) ||
                    string.IsNullOrWhiteSpace(CPU) ||
                    string.IsNullOrWhiteSpace(GPU))
                {
                    throw new ArgumentException("All fields are required.");
                }

                storeManagement.UpdateDevice(productID, productName, dimensions, price, description, stockAmount, image, screenSize, resolution, storage, RAM, CPU, GPU);
                MessageBox.Show("Product added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }

            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDeviceInfo()
        {
            DataRow productDataRow = storeManagement.GetDeviceById(productID);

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

        private void LoadAccessoriesInfo()
        {
            DataRow productDataRow = storeManagement.GetDeviceById(productID);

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

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string productName = textBox1.Text;
                string dimensions = textBox2.Text;
                string priceText = textBox3.Text;
                decimal price;
                if (!decimal.TryParse(priceText, out price))
                {
                    throw new ArgumentException("Price must be a valid integer.");
                }
                string description = richTextBox1.Text;
                int stockAmount = Convert.ToInt32(numericUpDown1.Value);
                string image = textBox12.Text;
                string material = textBox10.Text;
                string fragility = textBox11.Text;
                

                if (string.IsNullOrWhiteSpace(productName) ||
                    string.IsNullOrWhiteSpace(dimensions) ||
                    string.IsNullOrWhiteSpace(priceText) ||
                    string.IsNullOrWhiteSpace(description) ||
                    string.IsNullOrWhiteSpace(material) ||
                    string.IsNullOrWhiteSpace(fragility))
                    
                {
                    throw new ArgumentException("All fields are required.");
                }

                storeManagement.UpdateAccessories(productID, productName, dimensions, price, description, stockAmount, image, material, fragility);
                MessageBox.Show("Product added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }

            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
