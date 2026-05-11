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
    public partial class FrmStoreReceipts : Form
    {
        public FrmStoreReceipts()
        {
            InitializeComponent();
        }


        // كود فتح تقرير الاستلامات المخزنيه
        private void btnSearch_Click(object sender, EventArgs e)
        {
            //FrmMainPage.xx.OpenForm(new Stores.FrmStoreReceiptReport());
        }

        private void FrmStoreReceipts_Load(object sender, EventArgs e)
        {

        }
    }
}
