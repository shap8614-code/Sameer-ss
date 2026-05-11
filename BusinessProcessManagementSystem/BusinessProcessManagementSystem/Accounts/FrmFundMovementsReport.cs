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
    public partial class FrmFundMovementsReport : Form
    {
        public FrmFundMovementsReport()
        {
            InitializeComponent();
        }

        private void rbBoxes_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBoxes.Checked)
            {
                lbl1.Text = "الصندوق";
                lblTitel.Text = "تقرير حركة الصناديق";


            }
            else
            {
                lbl1.Text = "البنك";
                lblTitel.Text = "تقرير حركة البنوك";

            }
        }
    }
}
