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
using LogicLayer;
using DomainLayer;
using LogicLayer.Management;
using System.Reflection.Emit;

namespace TechyLAB_project
{
    public partial class SetCPUequivalent : Form
    {
        private readonly int CPUID;
        private readonly IStoreManagement storeManagement;

        public SetCPUequivalent(int CPUID, IStoreManagement storeManagement)
        {
            this.CPUID = CPUID;
            this.storeManagement = storeManagement;
            InitializeComponent();
            SetupListView1();
            SetupListView2();
            LoadAvailableCPU();
            LoadEquivalentCPU();
        }

        private void SetupListView1()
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

            listView2.Columns.Add("Equivalent ID:", -2, HorizontalAlignment.Left);
            listView2.Columns.Add("CPU ID:", -2, HorizontalAlignment.Left);
            listView2.Columns.Add("CPU:", -2, HorizontalAlignment.Left);



        }

        private void LoadAvailableCPU()
        {
            listView1.Items.Clear();
            var cpuList = storeManagement.GetDeviceCPUList();
            foreach (var (cpuid, cpu) in cpuList)
            {
                ListViewItem item = new ListViewItem(cpuid.ToString());

                item.SubItems.Add(cpu);
                listView1.Items.Add(item);
            }
        }
        private void LoadEquivalentCPU()
        {
            DataTable CPUDataTable = storeManagement.GetCPUnameById(CPUID);

            if (CPUDataTable.Rows.Count > 0)
            {

                DataRow CPUInfoRow = CPUDataTable.Rows[0];

                label17.Text = CPUInfoRow["CPU"].ToString();
                label6.Text = CPUInfoRow["CPU"].ToString();

            }

            listView2.Items.Clear();
            var cpuList = storeManagement.GetEquivalentCPUList(CPUID);
            foreach (var (equivalentID, equivalentCPUID, CPU) in cpuList)
            {
                ListViewItem item = new ListViewItem(equivalentID.ToString());
                item.SubItems.Add(equivalentCPUID.ToString());
                item.SubItems.Add(CPU);
                listView2.Items.Add(item);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a CPU to assign.");
                return;
            }

            var selectedCPU = listView1.SelectedItems[0];
            int equivalentCPUID = int.Parse(selectedCPU.SubItems[0].Text);

            storeManagement.AddEquivalentCPU(CPUID, equivalentCPUID);
            MessageBox.Show("CPU assigned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listView2.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a CPU to unassign.");
                return;
            }

            var selectedCPU = listView2.SelectedItems[0];
            int equivalentID = int.Parse(selectedCPU.SubItems[0].Text);

            storeManagement.RemoveEquivalentCPU(equivalentID);
            MessageBox.Show("CPU unassigned successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
