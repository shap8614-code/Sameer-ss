using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace BusinessProcessManagementSystem.Purches
{
    public partial class FrmBuyReBuyBills : Form
    {
        public static FrmBuyReBuyBills yy;
        public FrmBuyReBuyBills()
        {
            InitializeComponent();
            yy = this;
        }

        private void rbBuyBills_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBuyBills.Checked == true)
            {
                lblHeader.Text = "فواتير المشتريات";
            }
            else
            {
                lblHeader.Text = "مرتجعات المشتريات";
            }
        }

        private void FrmBuyReBuyBills_Load(object sender, EventArgs e)
        {

        }
    }
}
