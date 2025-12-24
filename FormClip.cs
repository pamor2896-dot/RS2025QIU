using OSGeo.GDAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace RSImage20225H {
    public partial class FormClip : Form {
        Dataset dsOverview = null;
        internal object toolStripProgressBar1;

        public FormClip(Dataset dsIn) {
            dsOverview = dsIn;
            InitializeComponent();
            Params.m_FormClip = this;
        }

        private void Form2_Load(object sender, EventArgs e) {
            //将图像波段填充到下拉框

            
            for (int i = 1; i <= dsOverview.RasterCount; i++) {
                listBox1.Items.Add("Band" + i.ToString());

            }

               
        }

        private void label3_Click(object sender, EventArgs e) {

        }

        private void btnOverview_Click(object sender, EventArgs e) {
            //1.1弹出缩略图
            FormOverview fo = new FormOverview(dsOverview);

            fo.ShowDialog();

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) {
          
          
        }

        private void btnSelectAll_Click(object sender, EventArgs e) {
            for (int i = 0; i < listBox1.Items.Count; i++) {
                listBox1.SetSelected(i, true);
            }

        }

        private void btnOK_Click(object sender, EventArgs e) {
            //步骤1获取空间范围、波段列表、保存路径   
            if(textBoxXfrom.Text== string.Empty||
               textBoxYfrom.Text== string.Empty||
               textBoxXto.Text== string.Empty||
               textBoxYto.Text== string.Empty) {
                MessageBox.Show("空间范围不能为空！");
                return;
            }   
            int xfrom = Convert.ToInt32(textBoxXfrom.Text);
            int yfrom = Convert.ToInt32(textBoxYfrom.Text);
            int xto = Convert.ToInt32(textBoxXto.Text);
            int yto = Convert.ToInt32(textBoxYto.Text);
            //波段列表
            if (listBox1.SelectedIndices.Count < 1) {
                  MessageBox.Show("请选择至少一个波段！");
                return;
            }
            int[] bandlist = new int[listBox1.SelectedItems.Count];
            for (int i = 0; i < listBox1.SelectedItems.Count; i++) {
                bandlist[i] = listBox1.SelectedIndices[i] + 1;
            }
            if(textBoxSaveFilePath.Text== string .Empty) {
                MessageBox.Show("请选择保存路径！");
                return;
            }
            string filepath = textBoxSaveFilePath.Text;


            //步骤2调用imgClip函数完成裁剪
            ImageProcess ip = new ImageProcess();
            ip.imgClip(dsOverview, xfrom, yfrom, xto, yto, bandlist, filepath);
           

            //步骤3提示处理完毕
            MessageBox.Show("裁剪完成！");

        }

        private void btncancel_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e) {
            for (int i = 0; i < listBox1.Items.Count; i++) {
                listBox1.SetSelected(i, false);
            }
        }

        private void btnSave_Click(object sender, EventArgs e) {
            SaveFileDialog sfd = new SaveFileDialog();
            if (sfd.ShowDialog() == DialogResult.OK) {
                textBoxSaveFilePath.Text = sfd.FileName;
            }

        }

        private void textBoxSaveFilePath_TextChanged(object sender, EventArgs e) {

        }

        private void textBoxXfrom_TextChanged(object sender, EventArgs e) {

        }

        private void label5_Click(object sender, EventArgs e) {

        }

        private void groupBox1_Enter(object sender, EventArgs e) {

        }
    }
    }

