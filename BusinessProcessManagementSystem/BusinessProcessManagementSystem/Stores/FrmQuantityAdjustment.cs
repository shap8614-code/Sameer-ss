using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace BusinessProcessManagementSystem.Stores
{
    public partial class FrmQuantityAdjustment : Form
    {
        public FrmQuantityAdjustment()
        {
            InitializeComponent();
        }

        // كود فتح تقرير الستويات المخزنيه
        private void btnSearch_Click(object sender, EventArgs e)
        {
            //FrmMainPage.xx.OpenForm(new Stores.FrmStoreAdjustmentReport());
            //Stores.FrmStoreAdjustmentReport.xx.rbQty.Checked = true;
        }

        private void FrmQuantityAdjustment_Load(object sender, EventArgs e)
        {

        }
    }
}
