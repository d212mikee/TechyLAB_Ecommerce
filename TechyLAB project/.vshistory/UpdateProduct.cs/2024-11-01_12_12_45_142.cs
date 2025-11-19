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
    }
}
