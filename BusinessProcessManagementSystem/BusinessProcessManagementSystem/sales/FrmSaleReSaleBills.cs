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
    public partial class FrmSaleReSaleBills : Form
    {

        public static FrmSaleReSaleBills zz;

        public FrmSaleReSaleBills()
        {
            InitializeComponent();
            zz = this;
        }

        private void rbSaleBills_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSaleBills.Checked == true)
            {
                lblHeader.Text = "فواتير المبيعات";
            }
            else
            {
                lblHeader.Text = "مرتجعات المبيعات";
            }

        }

        private void FrmSaleReSaleBills_Load(object sender, EventArgs e)
        {

        }
    }
}
