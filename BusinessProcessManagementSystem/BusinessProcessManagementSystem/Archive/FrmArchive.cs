using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BusinessProcessManagementSystem.Archive
{
    public partial class FrmArchive : Form
    {
        public FrmArchive()
        {
            InitializeComponent();
        }
        //فتح شاشة اضافة ملف
        private void btnAddFile_Click(object sender, EventArgs e)
        { FrmAddFiles frm=new FrmAddFiles();
            frm_main.FrmMain.openForm(frm,frm.btnClose);
        }
        //اضهار نافذة اضافة مجلد

        private void btnAddFolder_Click(object sender, EventArgs e)
        {
            FrmAddFolder frm=new FrmAddFolder();
            frm.ShowDialog(this);
        }

        private void FrmArchive_Load(object sender, EventArgs e)
        {

        }
    }
}
