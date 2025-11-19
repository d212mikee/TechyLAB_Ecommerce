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

namespace TechyLAB_project
{
    public partial class SetCPUequivalent : Form
    {
        private readonly int CPUID;
        private readonly IStoreManagement storeManagement;

        public SetCPUequivalent(int CPUID, IStoreManagement storeManagement)
        {
            InitializeComponent();
        }
    }
}
