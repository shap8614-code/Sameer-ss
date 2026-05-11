using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BusinessProcessManagementSystem.Purches
{
    public partial class FrmSuppliers : Form
    {
        public FrmSuppliers()
        {
            InitializeComponent();
        }

        private void chAcStopped_CheckedChanged(object sender, EventArgs e)
        {
            if (chAcStopped.Checked == true)
            {
                labAcStopDate.Text = "تاريخ الايقاف " + DateTime.Now.ToShortDateString();
            }
            else labAcStopDate.Text = "";
        }
    }
}
