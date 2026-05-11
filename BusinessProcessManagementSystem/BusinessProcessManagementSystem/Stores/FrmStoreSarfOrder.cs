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
    public partial class FrmStoreSarfOrder : Form
    {
        public FrmStoreSarfOrder()
        {
            InitializeComponent();
        }

        // كود فتح تقرير اوامر الصرف المخزني
        private void btnSearch_Click(object sender, EventArgs e)
        {
            //FrmMainPage.xx.OpenForm(new Stores.FrmSarfOrderReport());
        }

        private void FrmStoreSarfOrder_Load(object sender, EventArgs e)
        {

        }
    }
}
