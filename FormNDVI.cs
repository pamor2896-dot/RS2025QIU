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
    public partial class FormNDVI : Form {
        Dataset dsIn;
        public FormNDVI(Dataset ds) {
            InitializeComponent();
              dsIn = ds;
            //将图像波段填充到下拉框
            for (int i = 1; i <= dsIn.RasterCount; i++) {
                comboBoxR.Items.Add("Band" + i.ToString());
                comboBoxNIR.Items.Add("Band" + i.ToString());
            }
            comboBoxNIR.SelectedIndex = 0;
            comboBoxR.SelectedIndex = 0;

        }

        private void label1_Click(object sender, EventArgs e) {

        }

        private void textBoxThreshold_TextChanged(object sender, EventArgs e) {

        }

        private void textBoxSavefilepath_TextChanged(object sender, EventArgs e) {

        }

        private void buttonSavefilepath_Click(object sender, EventArgs e) {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            if (saveFileDialog.ShowDialog() == DialogResult.OK) {
                textBoxSavefilepath.Text = saveFileDialog.FileName;
            }
        }

        private void btncancel_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e) {
            if (textBoxSavefilepath.Text == string.Empty) {
                MessageBox.Show("请选择保存路径！");
                return;
            }
            if (textBoxThreshold.Text == string.Empty) {
                MessageBox.Show("请输入NDVI阈值！");
                return;
            }
            if (comboBoxR.SelectedIndex == -1) {
                 MessageBox.Show("请选择R的波段！");
                 return;
            }
           if (comboBoxNIR.SelectedIndex == -1) {
                MessageBox.Show("请选择NIR的波段！");
                return;
            }
            if (textBoxBackground.Text == string.Empty) {
                MessageBox.Show("请输入背景值！");
                return;
            }
            //步骤1：校验并获取所有参数
            string savepath = textBoxSavefilepath.Text;
            double t = Convert.ToDouble(textBoxThreshold.Text);
            int R = comboBoxR.SelectedIndex + 1;
            int NIR = comboBoxNIR.SelectedIndex + 1;
            byte background = Convert.ToByte(textBoxBackground.Text);
            //步骤2：调用NDVI处理函数
            ImageProcess ip = new ImageProcess();
            ip.NDVI(dsIn, NIR, R, t, background, savepath);
            //步骤3：提示处理完毕
            MessageBox.Show("NDVI处理完毕！");


        }

        private void comboBoxR_SelectedIndexChanged(object sender, EventArgs e) {

        }

        private void FormNDVI_Load(object sender, EventArgs e) {

        }

        private void label3_Click(object sender, EventArgs e) {

        }

        private void comboBoxNIR_SelectedIndexChanged(object sender, EventArgs e) {

        }

        private void textBoxBackground_TextChanged(object sender, EventArgs e) {

        }

        private void labelBackground_Click(object sender, EventArgs e) {

        }

        private void label4_Click(object sender, EventArgs e) {

        }

        private void label2_Click(object sender, EventArgs e) {

        }
    }
}
