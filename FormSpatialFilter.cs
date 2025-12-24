using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OSGeo.GDAL;

namespace RSImage20225H {
    public partial class FormSpatialFilter : Form {
        Dataset dsIn = null;
        public FormSpatialFilter(Dataset ds) {
            InitializeComponent();
            dsIn = ds;
            comboBoxMethod.SelectedIndex = 0;
        }

        private void label1_Click(object sender, EventArgs e) {

        }

        private void label2_Click(object sender, EventArgs e) {

        }

        private void groupBox2_Enter(object sender, EventArgs e) {

        }

        private void btnOK_Click(object sender, EventArgs e) {
            //步骤1：获得所有参数
            if (comboBoxMethod.SelectedIndex == -1) {
                MessageBox.Show("请选择滤波方法！");
                return;
            }
            int method = comboBoxMethod.SelectedIndex;
            if (comboBoxSize.SelectedIndex == -1) {
                MessageBox.Show("请选择滤波窗口大小！");
                return;
            }


            int[] validSizes = new int[] { 3, 5, 7, 9 }; 
            int selectedIndex = comboBoxSize.SelectedIndex;
            int size = validSizes[selectedIndex];
            if (size <= 0 || size % 2 == 0) {
                MessageBox.Show("窗口大小必须是正奇数（3,5,7...）！");
                return;
            }
            if (textBoxSaveFilePath.Text==string.Empty) {
                MessageBox.Show("请选择保存路径！");
                return;
            }
            string filepath = textBoxSaveFilePath.Text;


            //步骤2：调用图像空间滤波函数
            ImageProcess ip =new ImageProcess();
            ip.SpatialFilter(dsIn, method, size, filepath);

            //步骤3：提示处理完毕
            MessageBox.Show("空间滤波处理完毕！");
        }

        private void btnSave_Click(object sender, EventArgs e) {
            SaveFileDialog sfd = new SaveFileDialog();
            if (sfd.ShowDialog() == DialogResult.OK) {
                textBoxSaveFilePath.Text = sfd.FileName;
            }
        }

        private void btncancel_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void textBoxSaveFilePath_TextChanged(object sender, EventArgs e) {

        }

        private void comboBoxMethod_SelectedIndexChanged(object sender, EventArgs e) {

        }

        private void comboBoxSize_SelectedIndexChanged(object sender, EventArgs e) {

        }
    }
}
