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
    public partial class EmployeeSignIn : Form
    {
        private readonly IUserManagement userManagement;
        private readonly IStoreManagement storeManagement;
        private readonly IOrderManagement orderManagement;
        private readonly IReviewManagement reviewManagement;
        public EmployeeSignIn(IUserManagement userManagement, IStoreManagement storeManagement, IOrderManagement orderManagement, IReviewManagement reviewManagement)
        {
            this.userManagement = userManagement;
            this.storeManagement = storeManagement;
            this.orderManagement = orderManagement;
            this.reviewManagement = reviewManagement;
            InitializeComponent();
     
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CreateAccountcs createAccountcs = new CreateAccountcs(userManagement, storeManagement);
            createAccountcs.Show();
        }

        private async void button7_Click(object sender, EventArgs e)
        {
            string userName = textBox1.Text;
            string password = textBox2.Text;

            if (!string.IsNullOrEmpty(userName) && !string.IsNullOrEmpty(password))
            {
                try
                {
                    bool isAuthenticated = await userManagement.AuthenticateUser(userName, password);

                    if (isAuthenticated)
                    {
                        int userID = userManagement.GetUserID(userName);
                        Form1 mainForm = new Form1(storeManagement, orderManagement, userManagement, reviewManagement);
                        
                        mainForm.Show();
                        this.Close();
                        //this.Hide();
                        
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while attempting to log in. Please try again later.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please enter both username and password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
