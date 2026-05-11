using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BusinessProcessManagementSystem.Accounts
{
    public partial class FrmMoneyBoxes : Form
    {
        public FrmMoneyBoxes()
        {
            InitializeComponent();
        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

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
