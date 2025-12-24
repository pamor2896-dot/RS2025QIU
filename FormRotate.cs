using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RSImage20225H {
    public partial class FormRotate : Form {
        OSGeo.GDAL.Dataset dsIn = null;
        public FormRotate(OSGeo.GDAL.Dataset ds) {
            InitializeComponent();
            dsIn = ds;
            comboBoxAngle.SelectedIndex = 0;
            comboBoxBackground.SelectedIndex = 0;
        }

        private void label1_Click(object sender, EventArgs e) {

        }

        private void comboBoxAngle_SelectedIndexChanged(object sender, EventArgs e) {

        }

        private void groupBox2_Enter(object sender, EventArgs e) {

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

        private void btnOK_Click(object sender, EventArgs e) {
            
            //步骤1：获得所有参数
            if(comboBoxAngle.SelectedIndex ==-1){
                MessageBox.Show("请选择旋转角度！");
                return;
            }
            if(comboBoxBackground.SelectedIndex ==-1){
                MessageBox.Show("请选择背景颜色！");
                return;
            }
            if (textBoxSaveFilePath.Text == string.Empty) {
                MessageBox.Show("请选择保存路径！");
                return;
            }
            double angle = Convert.ToDouble(comboBoxAngle.SelectedItem);
            byte background = Convert.ToByte(comboBoxBackground.SelectedItem);
            string filepath = textBoxSaveFilePath.Text;


            //步骤2：调用图像旋转函数
            ImageProcess ip = new ImageProcess();
            ip.imgRotate(dsIn, angle, background, filepath);


            //步骤3：提示处理完毕
            MessageBox.Show("图像旋转处理完毕！");
        }

        private void FormRotate_Load(object sender, EventArgs e) {

        }

        private void textBoxSaveFilePath_TextChanged(object sender, EventArgs e) {

        }

        private void comboBoxBackground_SelectedIndexChanged(object sender, EventArgs e) {

        }
    }
}
    
