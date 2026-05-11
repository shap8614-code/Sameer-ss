using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CSharpTPro2022.LoginForm
{
    public partial class FrmLoginForm : Form
    {
        public FrmLoginForm()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void CK_LoginPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (CK_LoginPassword.Checked == true)
            {
                CK_LoginPassword.Checked = false;
                FrmLoginToSqlSettings xx = new FrmLoginToSqlSettings();
                xx.ShowDialog();
            }
        }
    }
}
