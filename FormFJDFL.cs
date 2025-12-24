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
    public partial class FormFJDFL : Form {
        object[] para = new object[5];//装箱任何类型，基类

        public FormFJDFL() {
            InitializeComponent();
        }

        private void btnGetSilt_Click(object sender, EventArgs e) {

        }

        private void btnGetWater_Click(object sender, EventArgs e) {

        }

        private void btnGetGreenland_Click(object sender, EventArgs e) {

        }

        private void label4_Click(object sender, EventArgs e) {

        }

        private void btnOpenfilepath_Click(object sender, EventArgs e) {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if(openFileDialog.ShowDialog() == DialogResult.OK) {
                textBoxOpenfilepath.Text = openFileDialog.FileName;
            }
        }

        private void buttonSavefilepath_Click(object sender, EventArgs e) {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            if(saveFileDialog.ShowDialog() == DialogResult.OK) {
                textBoxSavefilepath.Text = saveFileDialog.FileName;
            }
        }

        private void btnOK_Click(object sender, EventArgs e) {
            if(textBoxOpenfilepath.Text == string.Empty) {
                MessageBox.Show("请选择打开路径！");
                return;
            }
            if(txtNClasses.Text == string.Empty) {
                MessageBox.Show("打开路径文件不存在！");
                return;
            }
            if(textBoxChangehold.Text == string.Empty) {
                MessageBox.Show("请输入变化阈值！");
                return;
            }
            if(textBoxIterations.Text == string.Empty) {
                MessageBox.Show("请输入迭代次数！");
                return;
            }
            if (textBoxSavefilepath.Text == string.Empty) {
                MessageBox.Show("请选择保存路径！");
                return;
            }
            CKmeans cKmeans = new CKmeans();
            para[0] = textBoxOpenfilepath.Text;
            para[1] = textBoxSavefilepath.Text;
            para[2] = txtNClasses.Text;
            para[3] = textBoxChangehold.Text;
            para[4] = textBoxIterations.Text;
            cKmeans.SetParams(para);
            cKmeans.Run();
            MessageBox.Show("处理完毕！");
            this.Close();

        }

        private void btncancel_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void textBoxSavefilepath_TextChanged(object sender, EventArgs e) {

        }
    }
}
