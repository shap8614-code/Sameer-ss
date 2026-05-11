using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace BusinessProcessManagementSystem.Sales
{
    public partial class FrmSaleBill : Form
    {
        public FrmSaleBill()
        {
            InitializeComponent();
        }

        // كود فتح فورم فواتير المبيعات
        private void btnSearch_Click(object sender, EventArgs e)
        {
            //FrmMainPage.xx.OpenForm(new Sales.FrmSaleReSaleBills());
            //Sales.FrmSaleReSaleBills.zz.rbSaleBills.Checked = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Sales.FrmPaidForm xx = new Sales.FrmPaidForm();
            //xx.Show(this);
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            //Accounts.FrmGaidBrowse xx = new Accounts.FrmGaidBrowse();
            //xx.Show(this);
        }

        private void FrmSaleBill_Load(object sender, EventArgs e)
        {

        }

        private void TabPage1_Click(object sender, EventArgs e)
        {

        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            GenClass.Clear_control_on_TabControl(this.TabControl1);
        }
    }
}
