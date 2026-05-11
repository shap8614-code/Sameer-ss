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
    public partial class FrmGabthSnd : Form
    {
        public FrmGabthSnd()
        {
            InitializeComponent();
        }

        private void rbCash_CheckedChanged(object sender, EventArgs e)
        {
            if (rbCash.Checked)
            {
                lbl1.Text = "اسم الصندوق :";
                lbl2.Text = "بيان الصندوق :";
                lbl3.Visible = false;
                lbl4.Visible = false;
                lbl5.Visible = false;
                txtCheckNumber.Visible = false;
                combPostMothed.Visible = false;
                CheckDate.Visible = false;

            }
            else
            {
                lbl1.Text = "اسم البنك :";
                lbl2.Text = "بيان البنك :";
                lbl3.Visible = true;
                lbl4.Visible = true;
                lbl5.Visible = true;
                txtCheckNumber.Visible = true;
                combPostMothed.Visible = true;
                CheckDate.Visible = true;

            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            FrmSndReport frm=new FrmSndReport();    
            frm_main.FrmMain.openForm(frm, frm.btnClose);
        }
    }
}
