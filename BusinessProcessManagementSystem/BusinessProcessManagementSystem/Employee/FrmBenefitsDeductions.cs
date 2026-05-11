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
    public partial class FrmBenefitsDeductions : Form
    {
        public FrmBenefitsDeductions()
        {
            InitializeComponent();
        }

        private void combType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combType.SelectedIndex == 0)
                lblName.Text = "اسم الاستحقاق:";
            else if (combType.SelectedIndex == 1)
                lblName.Text = "اسم الاستقطاع :";
        }
    }
}
