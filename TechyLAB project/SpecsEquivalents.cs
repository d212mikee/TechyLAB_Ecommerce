using LogicLayer;
using LogicLayer.Management;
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
    public partial class SpecsEquivalents : Form
    {
        private readonly IStoreManagement storeManagement;

        public SpecsEquivalents(IStoreManagement storeManagement)
        {
            this.storeManagement = storeManagement;
            InitializeComponent();
            SetupListView();
            SetupListView2();
            LoadProducts();
            LoadProducts2();
        }

        private void SetupListView()
        {

            listView1.View = View.Details;

            listView1.LabelEdit = false;

            listView1.AllowColumnReorder = true;

            listView1.FullRowSelect = true;

            listView1.GridLines = true;

            listView1.Sorting = SortOrder.Ascending;

            listView1.Columns.Add("CPU ID:", -2, HorizontalAlignment.Left);
            listView1.Columns.Add("CPU:", -2, HorizontalAlignment.Left);



        }

        private void SetupListView2()
        {

            listView2.View = View.Details;

            listView2.LabelEdit = false;

            listView2.AllowColumnReorder = true;

            listView2.FullRowSelect = true;

            listView2.GridLines = true;

            listView2.Sorting = SortOrder.Ascending;

            listView2.Columns.Add("GPU ID:", -2, HorizontalAlignment.Left);
            listView2.Columns.Add("GPU:", -2, HorizontalAlignment.Left);



        }

        private void LoadProducts()
        {
            listView1.Items.Clear();
            storeManagement.UpdateDeviceCPUTable();
            var cpuList = storeManagement.GetDeviceCPUList();
            foreach (var (cpuid, cpu) in cpuList)
            {
                ListViewItem item = new ListViewItem(cpuid.ToString());

                item.SubItems.Add(cpu);
                listView1.Items.Add(item);
            }
        }

        private void LoadProducts2()
        {
            listView2.Items.Clear();
            storeManagement.UpdateDeviceGPUTable();
            var gpuList = storeManagement.GetDeviceGPUList();
            foreach (var (gpuid, gpu) in gpuList)
            {
                ListViewItem item = new ListViewItem(gpuid.ToString());

                item.SubItems.Add(gpu);
                listView2.Items.Add(item);
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a CPU to assign.");
                return;
            }

            var selectedCPU = listView1.SelectedItems[0];
            int CPUID = int.Parse(selectedCPU.SubItems[0].Text);

            var view = new SetCPUequivalent(CPUID, storeManagement);
            view.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listView2.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a GPU to assign.");
                return;
            }

            var selectedGPU = listView2.SelectedItems[0];
            int GPUID = int.Parse(selectedGPU.SubItems[0].Text);

            var view = new SetGPUequivalent(GPUID, storeManagement);
            view.Show();
        }
    }
}
