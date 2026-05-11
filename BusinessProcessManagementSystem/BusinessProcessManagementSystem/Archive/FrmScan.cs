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
    public partial class FrmScan : Form
    {
        public FrmScan()
        {
            InitializeComponent();
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ComboBox1.SelectedIndex <= 0)
                pictureBox1.SizeMode = PictureBoxSizeMode.Normal;
            else if (ComboBox1.SelectedIndex == 1)
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            else if (ComboBox1.SelectedIndex == 2)
                pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            else if (ComboBox1.SelectedIndex == 3)
                pictureBox1.SizeMode = PictureBoxSizeMode.CenterImage;
            else if (ComboBox1.SelectedIndex == 4)
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmScan_Load(object sender, EventArgs e)
        {

        }
    }
}
