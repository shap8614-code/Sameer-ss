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
    public partial class FrmAccounts : Form
    {
        public FrmAccounts()
        {
            InitializeComponent();
        }
        //كود اظهار واخفاء القروب بوكس حسب نوع الحساب
        private void comAccountType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comAccountType.SelectedIndex == 1)
                groupBox1.Visible = true;
            else groupBox1.Visible = false;

        }
        //كود اظهار واخفاء تاريخ ايقاف الحساب
        private void chAcStopped_CheckedChanged(object sender, EventArgs e)
        {
            if (chAcStopped.Checked==true)
            {
                labAcStopDate.Text = "تاريخ الايقاف " +DateTime.Now.ToShortDateString();   
            }
            else labAcStopDate.Text = "";

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
