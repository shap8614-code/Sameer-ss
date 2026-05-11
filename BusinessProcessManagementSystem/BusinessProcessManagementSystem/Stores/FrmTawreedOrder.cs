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
    public partial class FrmTawreedOrder : Form
    {
        public FrmTawreedOrder()
        {
            InitializeComponent();
        }

        // كود لفتح تقرير اوامر التوريد المخزني
        private void btnSearch_Click(object sender, EventArgs e)
        {
            //FrmMainPage.xx.OpenForm(new Stores.FrmTawreedOrderReport());
        }

        private void FrmTawreedOrder_Load(object sender, EventArgs e)
        {

        }
    }
}
