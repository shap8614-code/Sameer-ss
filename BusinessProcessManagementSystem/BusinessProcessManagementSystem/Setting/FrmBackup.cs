using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace BusinessProcessManagementSystem.Setting
{
    public partial class FrmBackup : Form
    {
        public FrmBackup()
        {
            InitializeComponent();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            Setting.FrmBackupSettings xx = new Setting.FrmBackupSettings();
            xx.Show(this);
        }

        private void FrmBackup_Load(object sender, EventArgs e)
        {

        }
    }
}
