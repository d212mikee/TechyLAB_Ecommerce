using LogicLayer;

namespace TechyLAB_project
{
    public partial class Form1 : Form
    {
        private readonly IstoreManagement storeManagement;
        public Form1(IstoreManagement storeManagement)
        {
            this.storeManagement = storeManagement;
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddingProduct addingProduct = new AddingProduct(storeManagement);
            addingProduct.Show();
        }
    }
}
