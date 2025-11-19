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
        private readonly IstoreManagement storeManagement;

        public UpdateProduct(int productID, IstoreManagement storeManagement)
        {
            this.productID = productID;
            this.storeManagement = storeManagement;
            InitializeComponent();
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
                ProductType productType = ProductType.Device;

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

                storeManagement.AddDevice(productName, dimensions, price, description, productType, stockAmount, image, screenSize, resolution, storage, RAM, CPU, GPU);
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
                textBox1.Text = employeeDataRow["userName"].ToString();
                textBox2.Text = employeeDataRow["firstName"].ToString();
                textBox3.Text = employeeDataRow["lastName"].ToString();
                textBox4.Text = employeeDataRow["email"].ToString();
                textBox5.Text = employeeDataRow["passwordHash"].ToString();
                textBox6.Text = employeeDataRow["phoneNumber"].ToString();
                dateTimePicker1.Value = (DateTime)employeeDataRow["dateOfBirth"];
                //string jobTitle = employeeDataRow["jobTitle"].ToString();
                //comboBox2.SelectedItem = jobTitle;
            }
        }
    }
}
