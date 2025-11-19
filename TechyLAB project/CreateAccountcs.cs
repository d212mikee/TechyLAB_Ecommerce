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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using DomainLayer;

namespace TechyLAB_project
{
    public partial class CreateAccountcs : Form
    {
        private readonly IUserManagement userManagement;
        private readonly IStoreManagement storeManagement;

        public CreateAccountcs(IUserManagement userManagement, IStoreManagement storeManagement)
        {
            this.userManagement = userManagement;
            this.storeManagement = storeManagement;
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                string userName = textBox1.Text;
                string firstName = textBox5.Text;
                string lastName = textBox6.Text;
                string password = textBox2.Text;
                string email = textBox3.Text;
                string phoneNumberText = textBox4.Text;
                int phoneNumber;
                if (!int.TryParse(phoneNumberText, out phoneNumber))
                {
                    throw new ArgumentException("phone number must be a valid integer.");
                }
                PersonEnum role = PersonEnum.Employee;

                if (string.IsNullOrWhiteSpace(userName) ||
                    string.IsNullOrWhiteSpace(firstName) ||
                    string.IsNullOrWhiteSpace(lastName) ||
                    string.IsNullOrWhiteSpace(email))

                {
                    throw new ArgumentException("All fields are required.");
                }

                userManagement.AddEmployee(userName, firstName, lastName, password, email, phoneNumber, role);
                MessageBox.Show("Employee added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
