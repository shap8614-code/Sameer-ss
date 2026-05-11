using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace BusinessProcessManagementSystem
{
    public partial class FrmCostAdjustment : Form
    {
        public FrmCostAdjustment()
        {
            InitializeComponent();
        }


        // كود لفتح تقرير التسويات المخزنيه
        private void btnSearch_Click(object sender, EventArgs e)
        {
            //FrmMainPage.xx.OpenForm(new Stores.FrmStoreAdjustmentReport());
            //Stores.FrmStoreAdjustmentReport.xx.rbCost.Checked = true;
        }

        private void FrmCostAdjustment_Load(object sender, EventArgs e)
        {

        }
    }
}
