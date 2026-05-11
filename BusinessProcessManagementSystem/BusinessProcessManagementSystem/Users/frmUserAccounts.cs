using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BusinessProcessManagementSystem.Users
{
    public partial class frmUserAccounts : Form
    {
        public frmUserAccounts()
        {
            InitializeComponent();
        }
        Classes.UserClass usercl=new Classes.UserClass();
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void CKShowHide_CheckedChanged(object sender, EventArgs e)
        {
            if(CKShowHide.Checked)
            {
               UserPassword.UseSystemPasswordChar=false;    
            }
            else UserPassword.UseSystemPasswordChar = true;

        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            usercl.Clear_FrmUsers_Controls(this);
            GenClass.FillMyComboBoxWithCondition("Branches", "IsDeleted","false" ,this.UserBranch, "BranchName", "BranchID","اختر فرع");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            usercl.Save_User_Accounts(this);    
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            GenClass.ClearConfirmMsgTools(this.labMessage, this.picMessage, this.timer1);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            usercl.update_User_Accounts(this,Convert.ToInt64(UserAccID.Text.Trim()));
        }

        private void frmUserAccounts_Load(object sender, EventArgs e)
        {

        }
    }
}
