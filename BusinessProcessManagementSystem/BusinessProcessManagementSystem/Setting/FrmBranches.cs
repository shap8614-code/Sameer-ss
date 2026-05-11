using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BusinessProcessManagementSystem.Setting
{
    public partial class FrmBranches : Form
    {
        public FrmBranches()
        {
            InitializeComponent();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            GenClass.Clear_control_on_TabControl(this.tabControl1,"BranchID", "Branches",this.BranchID);
        }
    }
}
