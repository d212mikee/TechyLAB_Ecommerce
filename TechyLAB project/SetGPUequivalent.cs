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
    public partial class SetGPUequivalent : Form
    {
        private readonly int GPUID;
        private readonly IStoreManagement storeManagement;
        public SetGPUequivalent(int GPUID, IStoreManagement storeManagement)
        {
            this.GPUID = GPUID;
            this.storeManagement = storeManagement;
            InitializeComponent();
            SetupListView1();
            SetupListView2();
            LoadAvailableGPU();
            LoadEquivalentGPU();
        }

        private void SetupListView1()
        {

            listView1.View = View.Details;

            listView1.LabelEdit = false;

            listView1.AllowColumnReorder = true;

            listView1.FullRowSelect = true;

            listView1.GridLines = true;

            listView1.Sorting = SortOrder.Ascending;

            listView1.Columns.Add("GPU ID:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("GPU:", -2, HorizontalAlignment.Left);



        }

        private void SetupListView2()
        {

            listView2.View = View.Details;

            listView2.LabelEdit = false;

            listView2.AllowColumnReorder = true;

            listView2.FullRowSelect = true;

            listView2.GridLines = true;

            listView2.Sorting = SortOrder.Ascending;

            listView2.Columns.Add("Equivalent ID:", -2, HorizontalAlignment.Left);
            listView2.Columns.Add("GPU ID:", -2, HorizontalAlignment.Left);
            listView2.Columns.Add("GPU:", -2, HorizontalAlignment.Left);



        }

        private void LoadAvailableGPU()
        {
            listView1.Items.Clear();
            var gpuList = storeManagement.GetDeviceGPUList();
            foreach (var (gpuid, gpu) in gpuList)
            {
                ListViewItem item = new ListViewItem(gpuid.ToString());

                item.SubItems.Add(gpu);
                listView1.Items.Add(item);
            }
        }

        private void LoadEquivalentGPU()
        {
            DataTable GPUDataTable = storeManagement.GetGPUnameById(GPUID);

            if (GPUDataTable.Rows.Count > 0)
            {

                DataRow GPUInfoRow = GPUDataTable.Rows[0];

                label17.Text = GPUInfoRow["GPU"].ToString();
                label6.Text = GPUInfoRow["GPU"].ToString();

            }

            listView2.Items.Clear();
            var gpuList = storeManagement.GetEquivalentGPUList(GPUID);
            foreach (var (equivalentID, equivalentGPUID, GPU) in gpuList)
            {
                ListViewItem item = new ListViewItem(equivalentID.ToString());
                item.SubItems.Add(equivalentGPUID.ToString());
                item.SubItems.Add(GPU);
                listView2.Items.Add(item);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a GPU to assign.");
                return;
            }

            var selectedGPU = listView1.SelectedItems[0];
            int equivalentGPUID = int.Parse(selectedGPU.SubItems[0].Text);

            storeManagement.AddEquivalentGPU(GPUID, equivalentGPUID);
            MessageBox.Show("GPU assigned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listView2.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a GPU to unassign.");
                return;
            }

            var selectedGPU = listView2.SelectedItems[0];
            int equivalentID = int.Parse(selectedGPU.SubItems[0].Text);

            storeManagement.RemoveEquivalentGPU(equivalentID);
            MessageBox.Show("GPU unassigned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
