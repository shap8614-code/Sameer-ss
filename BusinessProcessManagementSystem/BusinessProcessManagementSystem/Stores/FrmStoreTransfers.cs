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
    public partial class FrmStoreTransfers : Form
    {
        public FrmStoreTransfers()
        {
            InitializeComponent();
        }

        // كود فتح تقرير التحويلات المخزنيه
        private void btnSearch_Click(object sender, EventArgs e)
        {
            //FrmMainPage.xx.OpenForm(new Stores.FrmStoreTransferReport());
        }

        private void FrmStoreTransfers_Load(object sender, EventArgs e)
        {

        }
    }
}
