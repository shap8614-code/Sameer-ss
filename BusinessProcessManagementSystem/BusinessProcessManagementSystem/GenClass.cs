using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Data;
using BusinessProcessManagementSystem.Properties;
using System.Drawing;
using System.IO;
using System.Drawing.Imaging;

namespace BusinessProcessManagementSystem
{
    class GenClass
    {
        #region public variables 
        public static Int16 LogUserID { get; set; }
        public static string LogUserName { get; set; }
        public static Int16 LogBranchID { get; set; }
        public static string LogBranchName { get; set; }
        public static string LogPCName = System.Environment.MachineName;

        #endregion
        #region fill data tables
        public static void FillDataTables(DataTable dt, string Sqlst)
        {
            SqlDataAdapter da = new SqlDataAdapter(Sqlst, ConnClass.FunConnect());
            try
            {
                dt.Clear();
                da.Fill(dt);
                da.Dispose();
                dt.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        #endregion
        #region Get New IDs
        public static Int64 GetNewIDFromTable(string CulomnName, string TableName)
        {
            DataTable dt = new DataTable();

            string Sqlst = "select MAX(" + CulomnName + ") from " + TableName + ";";
            FillDataTables(dt, Sqlst);
            if (Convert.IsDBNull(dt.Rows[0][0]) == true)
            {
                dt.Dispose();
                return 1;
            }
            else
            {
                dt.Dispose();

                return Convert.ToInt64(dt.Rows[0][0]) + 1;
            }
        }
        public static Int64 GetNewIDFromTableWithConition(string CulomnName, string TableName, string condition, string result)
        {
            DataTable dt = new DataTable();
            string Sqlst = "select MAX(" + CulomnName + ") from " + TableName + " where " + condition + " =" + result + " ;";
            FillDataTables(dt, Sqlst);
            if (Convert.IsDBNull(dt.Rows[0][0]) == true)
            {
                dt.Dispose();
                return 1;
            }
            else
            {
                dt.Dispose();

                return Convert.ToInt64(dt.Rows[0][0]) + 1;
            }
        }
        #endregion
        #region enable ToolStripButton
        public static void enable_btn_forSave(ToolStripButton btnSave, ToolStripButton btnUpdate, ToolStripButton btnDelete, ToolStripButton btnPrint, ToolStripTextBox txt)
        {
            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnPrint.Enabled = false;
            txt.Clear();

        }

        public static void enable_btn_forSave(ToolStripButton btnSave, ToolStripButton btnUpdate, ToolStripButton btnDelete)
        {
            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;


        }
        #endregion
        #region Clear and show record entry info 
        public static void ClearRecordEntryInfo(TextBox adduser, TextBox addDate, TextBox EditUser, TextBox EditDate)
        {
            adduser.Text = LogUserName;
            addDate.Text = DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt");

            EditUser.Clear();
            EditDate.Clear();
        }
        public static void ShowRecordEntryInfo(TextBox adduser, TextBox addDate, TextBox EditUser, TextBox EditDate, DataTable DT)
        {
            adduser.Text = GenClass.LogUserName;
            addDate.Text = DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt");

            EditUser.Clear();
            EditDate.Clear();
        }
        #endregion
        #region clear controls over tabcontrol 
        public static void Clear_control_on_TabControl(TabControl tabControl)
        {
            tabControl.Enabled = true;
            tabControl.SelectedTab = tabControl.TabPages[0];
            for (int i = 0; i < tabControl.TabPages.Count; i++)
            {
                for (int x = 0; x < tabControl.TabPages[i].Controls.Count; x++)
                {
                    foreach (TextBox txt in tabControl.TabPages[i].Controls.OfType<TextBox>())
                        txt.Clear();
                    foreach (ComboBox com in tabControl.TabPages[i].Controls.OfType<ComboBox>())
                        com.Text = null;
                    foreach (PictureBox pic in tabControl.TabPages[i].Controls.OfType<PictureBox>())
                        pic.Image = null;
                    foreach (CheckBox ck in tabControl.TabPages[i].Controls.OfType<CheckBox>())
                        ck.Checked = false;
                    foreach (DateTimePicker dtp in tabControl.TabPages[i].Controls.OfType<DateTimePicker>())
                        dtp.Value = Convert.ToDateTime(DateTime.Now.Date.ToString("dd-MM-yyyy"));

                    foreach (GroupBox Gp in tabControl.TabPages[i].Controls.OfType<GroupBox>())
                    {
                        foreach (TextBox txt in Gp.Controls.OfType<TextBox>())
                            txt.Clear();
                        foreach (ComboBox com in Gp.Controls.OfType<ComboBox>())
                            com.Text = null;
                        foreach (PictureBox pic in Gp.Controls.OfType<PictureBox>())
                            pic.Image = null;
                        foreach (CheckBox ck in Gp.Controls.OfType<CheckBox>())
                            ck.Checked = false;
                        foreach (DateTimePicker dtp in Gp.Controls.OfType<DateTimePicker>())
                            dtp.Value = Convert.ToDateTime(DateTime.Now.Date.ToString("dd-MM-yyyy"));

                    }


                    foreach (Panel pan in tabControl.TabPages[i].Controls.OfType<Panel>())
                    {
                        foreach (TextBox txt in pan.Controls.OfType<TextBox>())
                            txt.Clear();
                        foreach (ComboBox com in pan.Controls.OfType<ComboBox>())
                            com.Text = null;
                        foreach (PictureBox pic in pan.Controls.OfType<PictureBox>())
                            pic.Image = null;
                        foreach (CheckBox ck in pan.Controls.OfType<CheckBox>())
                            ck.Checked = false;
                        foreach (DateTimePicker dtp in pan.Controls.OfType<DateTimePicker>())
                            dtp.Value = Convert.ToDateTime(DateTime.Now.Date.ToString("dd-MM-yyyy"));
                        foreach (DataGridView dg in pan.Controls.OfType<DataGridView>())
                            dg.Rows.Clear();
                        foreach (Panel pan2 in pan.Controls.OfType<Panel>())
                        {
                            foreach (TextBox txt in pan2.Controls.OfType<TextBox>())
                                txt.Clear();
                            foreach (ComboBox com in pan2.Controls.OfType<ComboBox>())
                                com.Text = null;
                            foreach (PictureBox pic in pan2.Controls.OfType<PictureBox>())
                                pic.Image = null;
                            foreach (CheckBox ck in pan2.Controls.OfType<CheckBox>())
                                ck.Checked = false;
                            foreach (DateTimePicker dtp in pan2.Controls.OfType<DateTimePicker>())
                                dtp.Value = Convert.ToDateTime(DateTime.Now.Date.ToString("dd-MM-yyyy"));
                            foreach (DataGridView dg in pan2.Controls.OfType<DataGridView>())
                                dg.Rows.Clear();
                            foreach (Panel pan3 in pan2.Controls.OfType<Panel>())
                            {
                                foreach (TextBox txt in pan3.Controls.OfType<TextBox>())
                                    txt.Clear();
                                foreach (ComboBox com in pan3.Controls.OfType<ComboBox>())
                                    com.Text = null;
                                foreach (PictureBox pic in pan3.Controls.OfType<PictureBox>())
                                    pic.Image = null;
                                foreach (CheckBox ck in pan3.Controls.OfType<CheckBox>())
                                    ck.Checked = false;
                                foreach (DateTimePicker dtp in pan3.Controls.OfType<DateTimePicker>())
                                    dtp.Value = Convert.ToDateTime(DateTime.Now.Date.ToString("dd-MM-yyyy"));
                                foreach (DataGridView dg in pan3.Controls.OfType<DataGridView>())
                                    dg.Rows.Clear();

                            }

                        }

                    }



                }


            }


        }
        public static void Clear_control_on_TabControl(TabControl tabControl, string culomnName, string tableName, TextBox IDtxt)
        {
            tabControl.Enabled = true;
            tabControl.SelectedTab = tabControl.TabPages[0];
            for (int i = 0; i < tabControl.TabPages.Count; i++)
            {
                for (int x = 0; x < tabControl.TabPages[i].Controls.Count; x++)
                {
                    foreach (TextBox txt in tabControl.TabPages[i].Controls.OfType<TextBox>())
                        txt.Clear();
                    foreach (ComboBox com in tabControl.TabPages[i].Controls.OfType<ComboBox>())
                        com.Text = null;
                    foreach (PictureBox pic in tabControl.TabPages[i].Controls.OfType<PictureBox>())
                        pic.Image = null;
                    foreach (CheckBox ck in tabControl.TabPages[i].Controls.OfType<CheckBox>())
                        ck.Checked = false;
                    foreach (DateTimePicker dtp in tabControl.TabPages[i].Controls.OfType<DateTimePicker>())
                        dtp.Value = Convert.ToDateTime(DateTime.Now.Date.ToString("dd-MM-yyyy"));

                    foreach (GroupBox Gp in tabControl.TabPages[i].Controls.OfType<GroupBox>())
                    {
                        foreach (TextBox txt in Gp.Controls.OfType<TextBox>())
                            txt.Clear();
                        foreach (ComboBox com in Gp.Controls.OfType<ComboBox>())
                            com.Text = null;
                        foreach (PictureBox pic in Gp.Controls.OfType<PictureBox>())
                            pic.Image = null;
                        foreach (CheckBox ck in Gp.Controls.OfType<CheckBox>())
                            ck.Checked = false;
                        foreach (DateTimePicker dtp in Gp.Controls.OfType<DateTimePicker>())
                            dtp.Value = Convert.ToDateTime(DateTime.Now.Date.ToString("dd-MM-yyyy"));

                    }


                    foreach (Panel pan in tabControl.TabPages[i].Controls.OfType<Panel>())
                    {
                        foreach (TextBox txt in pan.Controls.OfType<TextBox>())
                            txt.Clear();
                        foreach (ComboBox com in pan.Controls.OfType<ComboBox>())
                            com.Text = null;
                        foreach (PictureBox pic in pan.Controls.OfType<PictureBox>())
                            pic.Image = null;
                        foreach (CheckBox ck in pan.Controls.OfType<CheckBox>())
                            ck.Checked = false;
                        foreach (DateTimePicker dtp in pan.Controls.OfType<DateTimePicker>())
                            dtp.Value = Convert.ToDateTime(DateTime.Now.Date.ToString("dd-MM-yyyy"));
                        foreach (DataGridView dg in pan.Controls.OfType<DataGridView>())
                            dg.Rows.Clear();
                        foreach (Panel pan2 in pan.Controls.OfType<Panel>())
                        {
                            foreach (TextBox txt in pan2.Controls.OfType<TextBox>())
                                txt.Clear();
                            foreach (ComboBox com in pan2.Controls.OfType<ComboBox>())
                                com.Text = null;
                            foreach (PictureBox pic in pan2.Controls.OfType<PictureBox>())
                                pic.Image = null;
                            foreach (CheckBox ck in pan2.Controls.OfType<CheckBox>())
                                ck.Checked = false;
                            foreach (DateTimePicker dtp in pan2.Controls.OfType<DateTimePicker>())
                                dtp.Value = Convert.ToDateTime(DateTime.Now.Date.ToString("dd-MM-yyyy"));
                            foreach (DataGridView dg in pan2.Controls.OfType<DataGridView>())
                                dg.Rows.Clear();
                            foreach (Panel pan3 in pan2.Controls.OfType<Panel>())
                            {
                                foreach (TextBox txt in pan3.Controls.OfType<TextBox>())
                                    txt.Clear();
                                foreach (ComboBox com in pan3.Controls.OfType<ComboBox>())
                                    com.Text = null;
                                foreach (PictureBox pic in pan3.Controls.OfType<PictureBox>())
                                    pic.Image = null;
                                foreach (CheckBox ck in pan3.Controls.OfType<CheckBox>())
                                    ck.Checked = false;
                                foreach (DateTimePicker dtp in pan3.Controls.OfType<DateTimePicker>())
                                    dtp.Value = Convert.ToDateTime(DateTime.Now.Date.ToString("dd-MM-yyyy"));
                                foreach (DataGridView dg in pan3.Controls.OfType<DataGridView>())
                                    dg.Rows.Clear();

                            }

                        }

                    }



                }


            }
            IDtxt.Text = Convert.ToString(GetNewIDFromTable(culomnName, tableName));

        }
        #endregion
        #region fill comboBox
        static void AddNewRowToComboBox(DataTable dt, string rowName)
        {
            DataRow row = dt.NewRow();
            row[0] = 0;
            row[1] = rowName;
            dt.Rows.InsertAt(row, 0);

        }

        public static void FillMyComboBox(string tableName, ComboBox cmb, string DisplayMember, string valMember)
        {
            DataTable dt = new DataTable();
            FillDataTables(dt, "select " + valMember + "," + DisplayMember + " from " + tableName + " where IsDeleted ='false'");
            if (dt.Rows.Count > 0)
            {
                cmb.DataSource = dt;
                cmb.DisplayMember = DisplayMember;
                cmb.ValueMember = valMember;
            }

        }
        public static void FillMyComboBox(string tableName, ComboBox cmb, string DisplayMember, string valMember, string RowName)
        {
            DataTable dt = new DataTable();
            FillDataTables(dt, "select " + valMember + "," + DisplayMember + " from " + tableName + " where IsDeleted ='false'");
            if (dt.Rows.Count > 0)
            {
                AddNewRowToComboBox(dt, RowName);
                cmb.DataSource = dt;
                cmb.DisplayMember = DisplayMember;
                cmb.ValueMember = valMember;

            }

        }
        public static void FillMyComboBoxWithCondition(string tableName, string columnName, string condition, ComboBox cmb, string DisplayMember, string valMember)
        {
            DataTable dt = new DataTable();
            FillDataTables(dt, "select " + valMember + "," + DisplayMember + " from " + tableName + " where " + columnName + " = '" + condition + "'");
            if (dt.Rows.Count > 0)
            {
                cmb.DataSource = dt;
                cmb.DisplayMember = DisplayMember;
                cmb.ValueMember = valMember;

            }

        }
        public static void FillMyComboBoxWithCondition(string tableName, string columnName, string condition, ComboBox cmb, string DisplayMember, string valMember, string rowName)
        {
            DataTable dt = new DataTable();
            FillDataTables(dt, "select " + valMember + "," + DisplayMember + " from " + tableName + " where " + columnName + " = '" + condition + "'");
            if (dt.Rows.Count > 0)
            {
                AddNewRowToComboBox(dt, rowName);

                cmb.DataSource = dt;
                cmb.DisplayMember = DisplayMember;
                cmb.ValueMember = valMember;

            }

        }
        public static void FillMyComboBoxByStoredprocedures(string storedProcedurName, ComboBox cmb, string DisplayMember, string valMember)
        { DataTable dt = new DataTable();
            dt = ConnClass.GetDataTable(storedProcedurName, null);
            if (dt.Rows.Count > 0)
            {
                cmb.DataSource = dt;
                cmb.DisplayMember = DisplayMember;
                cmb.ValueMember = valMember;
            }

        }
        #endregion
        #region Checking Function
        public static bool MyTextNull(TextBox txt, string caption, ErrorProvider error1)
        {
            error1.Clear();
            if (txt.Text.Trim() == string.Empty)
            {
                error1.SetError(txt, caption);
                txt.Clear();
                txt.Focus();
                return true;
            }
            else return false;
        }
        public static bool MyCombValueNull(ComboBox comb, string caption, ErrorProvider error1)
        {
            error1.Clear();
            if (Convert.ToInt64(comb.SelectedValue) <= 0)
            {
                error1.SetError(comb, caption);
                comb.Focus();
                return true;

            } else return false;
        }
        public static bool MyCombIndexNull(ComboBox comb, string caption, ErrorProvider error1)
        {
            error1.Clear();
            if (comb.SelectedIndex == -1)
            {
                error1.SetError(comb, caption);
                comb.Focus();
                return true;

            }
            else return false;
        }
        #endregion
        #region  confirm messages
        public static void SavedSuccessfully(Label lbl, PictureBox pic, Timer t)
        {
            lbl.Text = "تم الحفظ بنجاح";
            pic.Image = Resources.Accept;
            t.Start();
        }
        public static void UpdatedSuccessfully(Label lbl, PictureBox pic, Timer t)
        {
            lbl.Text = "تم التعديل بنجاح";
            pic.Image = Resources.Accept;
            t.Start();
        }
        public static void DeletedSuccessfully(Label lbl, PictureBox pic, Timer t)
        {
            lbl.Text = "تم الحذف بنجاح";
            pic.Image = Resources.Accept;
            t.Start();
        }
        public static void ClearConfirmMsgTools (Label lbl, PictureBox pic, Timer t)
        {
            lbl.Text = null;
            pic.Image = null;
            t.Stop();
        }
        #endregion
        #region Get,Save and show images
        public static void GetImageTo_PictureBox(PictureBox pic)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Chose image |*.PNG; *.JPG; *.GIF;JPEG";
            ofd.Title = "اختر صورة";
            if(ofd.ShowDialog() == DialogResult.OK)
            {
                pic.SizeMode = PictureBoxSizeMode.StretchImage;
                pic.Image=Image.FromFile(ofd.FileName); 
            }
        }
        public static byte[] SaveImage(PictureBox pic)
        {
            if(pic.Image == null)
                return null;
            else
            {
                byte[] imagearry;
                MemoryStream stream=new MemoryStream();
                pic.Image.Save(stream, ImageFormat.Jpeg);
                imagearry = stream.ToArray();   
                stream.Close();
                return imagearry;
            }
        }

        public static void ShowSavedImage(PictureBox pic,DataTable dt,int rowindex,string imageColumn)
        {
            if (Convert.IsDBNull(dt.Rows[rowindex]["" + imageColumn + ""]) == true)
            {
                pic.Image=null;
            }else
            {
                byte[] imageArray;
                imageArray = (byte[])dt.Rows[rowindex]["" + imageColumn + ""];
                MemoryStream stream= new MemoryStream(imageArray);
                pic.Image = Image.FromStream(stream);

            }
        }


        #endregion

    }
}
