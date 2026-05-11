using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BusinessProcessManagementSystem.Employee
{
    public partial class FrmBenefitsDeductionsRegistration : Form
    {
        public FrmBenefitsDeductionsRegistration()
        {
            InitializeComponent();
        }

        private void rbBenefit_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBenefit.Checked)
            {
                lbl1.Text = "رقم الاستحقاق:";
                lbl2.Text = "تاريخ الاستحقاق :";
                lbl3.Text = "نوع الاستحقاق :";

            }else
            {
                lbl1.Text = "رقم الاستقطاع :";
                lbl2.Text = "تاريخ الاستقطاع :";
                lbl3.Text = "نوع الاستقطاع :";
            }

        }
    }
}
