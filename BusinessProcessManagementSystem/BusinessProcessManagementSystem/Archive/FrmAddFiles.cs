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
    public partial class FrmAddFiles : Form
    {
        public FrmAddFiles()
        {
            InitializeComponent();
        }
        //فتح شاشة  المسح الضوئي
        private void btnScan_Click(object sender, EventArgs e)
        {
            FrmScan frm=new FrmScan();
            frm.ShowDialog(this);
        }
    }
}
