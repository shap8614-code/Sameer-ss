using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BusinessProcessManagementSystem.Classes
{
     class UserClass
    {
        #region add user accounts
        public void Clear_FrmUsers_Controls(Users.frmUserAccounts xx)
        {
            
            GenClass.Clear_control_on_TabControl(xx.tabControl1, "UserAccID", "UserAccs",xx.UserAccID);
            GenClass.ClearRecordEntryInfo(xx.txtAddUser, xx.txtAddDate, xx.txtEditUser, xx.txtEditDate);

            GenClass.enable_btn_forSave(xx.btnSave, xx.btnEdit, xx.btnDelete, xx.btnPrint, xx.txtNevagate);
            xx.UserAccName.Focus(); 
        }
        bool FrmUserControl_null(Users.frmUserAccounts xx)
        {
            if (GenClass.MyTextNull(xx.UserAccName, "ادخل اسم حساب المستخدم", xx.errorProvider1)) return true;
            if (GenClass.MyTextNull(xx.UserName, "ادخل اسم  المستخدم", xx.errorProvider1)) return true;
            if (GenClass.MyTextNull(xx.UserPassword, "ادخل   كلمة المرور", xx.errorProvider1)) return true;
            if (GenClass.MyCombIndexNull(xx.UserAccType, " اختر نوع الحساب", xx.errorProvider1)) return true;
            if (GenClass.MyCombValueNull(xx.UserBranch, "اختر الفرع ", xx.errorProvider1)) return true;
            return false;

        }
        public void Save_User_Accounts(Users.frmUserAccounts xx)
        {
            try
            {
                if (FrmUserControl_null(xx)) return; 
                DataTable dt = new DataTable();
                Int64 Id = Convert.ToInt64(GenClass.GetNewIDFromTable("UserAccID", "UserAccs"));
                SqlDataAdapter da = new SqlDataAdapter("select * from UserAccs where UserAccID=" + Id + "", ConnClass.FunConnect());
                da.Fill(dt);
                if(dt.Rows.Count == 0)
                {
                    dt.Rows.Add();
                    int last=dt.Rows.Count-1;
                    dt.Rows[last]["UserAccID"] = Id;
                    dt.Rows[last]["UserAccName"] = xx.UserAccName.Text.Trim();
                    dt.Rows[last]["UserName"] = xx.UserName.Text.Trim();
                    dt.Rows[last]["UserPassword"] = xx.UserPassword.Text.Trim();
                    dt.Rows[last]["UserAccType"] = Convert.ToInt64(xx.UserAccType.SelectedIndex);
                    dt.Rows[last]["UserBranch"] = Convert.ToInt64(xx.UserBranch.SelectedValue);
                    dt.Rows[last]["UserActivated"] = xx.UserActivated.Checked;
                    dt.Rows[last]["AddUser"] = GenClass.LogUserID;


                    ConnClass.RowInsert(dt, da);
                    GenClass.SavedSuccessfully(xx.labMessage, xx.picMessage, xx.timer1);

                    Clear_FrmUsers_Controls(xx);

                }


            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message,"فشل",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }
        }
        public void update_User_Accounts(Users.frmUserAccounts xx, Int64 Id)
        {
            try
            {
                if (FrmUserControl_null(xx)) return;
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter("select * from UserAccs where UserAccID=" + Id + "", ConnClass.FunConnect());
                dt.Clear();
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    dt.Rows[0]["UserAccID"] = Id;
                    dt.Rows[0]["UserAccName"] = xx.UserAccName.Text.Trim();
                    dt.Rows[0]["UserName"] = xx.UserName.Text.Trim();
                    dt.Rows[0]["UserPassword"] = xx.UserPassword.Text.Trim();
                    dt.Rows[0]["UserAccType"] = Convert.ToInt64(xx.UserAccType.SelectedIndex);
                    dt.Rows[0]["UserBranch"] = Convert.ToInt64(xx.UserBranch.SelectedValue);
                    dt.Rows[0]["UserActivated"] = xx.UserActivated.Checked;
                    dt.Rows[0]["EditUser"] = GenClass.LogUserID;
                    dt.Rows[0]["EditDate"] =DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt") ;

                    ConnClass.RowInsert(dt, da);
                    GenClass.UpdatedSuccessfully(xx.labMessage, xx.picMessage, xx.timer1);
                    Clear_FrmUsers_Controls(xx);

                }


            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "فشل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

        }
        #endregion


    }
}
