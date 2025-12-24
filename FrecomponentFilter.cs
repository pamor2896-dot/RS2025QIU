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
    public partial class FrecomponentFilter : Form {
        byte tempFLAG;
        byte[] radius;
        string savefilepath;

        public byte m_TempFLAG {
            get { return tempFLAG; }
            set { tempFLAG = value; }
        }
        public byte[] m_Radius {
            get { return radius; }
            set { radius = value; }
        }
        public string m_Savefilepath {
            get { return savefilepath; }
            set { savefilepath = value; }
        }

        public FrecomponentFilter() {
            InitializeComponent();

            tempFLAG = 0;
            radius = new byte[6] {10,50,15,60,18,20};
            savefilepath = string.Empty;


        }

        private void radiosOuter_ValueChanged(object sender, EventArgs e) {
            byte tempValue = (byte)radiosOuter.Value;
            switch (tempFLAG) {
                case 0:
                    radius[0] = tempValue;
                    break;
                case 1:
                    if (tempValue <= radius[2]) {
                        radiosOuter.Value = radius[1];
                        break;
                    }
                    radius[1] = tempValue;
                    break;
                case 2:
                    if (tempValue <= radius[4]) {
                        radiosOuter.Value = radius[3];
                        break;
                    }
                    radius[3] = tempValue;
                    break;
                case 3:
                    radius[5] = tempValue;
                    break;
                default:
                    break;
            }
            Invalidate();

        }

        private void FrecomponentFilter_Load(object sender, EventArgs e) {

        }

        

        private void textBoxSaveFilePath_TextChanged(object sender, EventArgs e) {

        }

        private void radioButtonDT_CheckedChanged(object sender, EventArgs e) {
           tempFLAG = 0;
           label6.Text = "低通掩码半径（%）";
           radiosOuter.Value = radius[0];
           label6.Visible = false;
           radiosinner.Visible = false;


        }
        

        private void btnSave_Click(object sender, EventArgs e) {
            SaveFileDialog sfd = new SaveFileDialog();
            if (sfd.ShowDialog() == DialogResult.OK) {
                textBoxSaveFilePath.Text = sfd.FileName;
                savefilepath = sfd.FileName;
            }
        }

        private void radioButtonGaoTong_CheckedChanged(object sender, EventArgs e) {
            tempFLAG = 3;
            label2.Text = "高通掩码半径（%）";
            radiosOuter.Value = radius[5];
            label6.Visible = false;
            radiosinner.Visible = false;
        }

        private void label6_Click(object sender, EventArgs e) {

        }

        private void radioButtonDZ_CheckedChanged(object sender, EventArgs e) {
            tempFLAG = 1;
            label2.Text = "带阻掩码外圆半径（%）";
            label6.Visible = true;
            label6.Text = "带阻掩码内圆半径（%）";

            radiosOuter.Value = radius[1];
            radiosinner.Visible = true;
            radiosinner.Value = radius[2];
        }

        private void radioButtonDaiTong_CheckedChanged(object sender, EventArgs e) {
            tempFLAG = 2;
            label2.Text = "带通掩码外圆半径（%）";
            label6.Visible = true;
            label6.Text = "带通掩码内圆半径（%）";

            radiosOuter.Value = radius[3];
            radiosinner.Visible = true;
            radiosinner.Value = radius[4];
        }

        private void radiosinner_ValueChanged(object sender, EventArgs e) {
            byte tempValue = (byte)radiosinner.Value;
            switch (tempFLAG) { 
                
              case 1:
                    if (tempValue >= radius[1]) {
                        radiosinner.Value = radius[2];
                        break;
                    }
                    radius[2] = tempValue;
                    break;
                case 2:
                    if (tempValue >= radius[3]) {
                        radiosinner.Value = radius[4];
                        break;
                    }
                    radius[4] = tempValue;
                    break;
                default:
                    break;
            }
            Invalidate();
        }

        private void FrecomponentFilter_Paint(object sender, PaintEventArgs e) {
            //定义画笔和画刷
            SolidBrush blackBrush = new SolidBrush(Color.Black);
            SolidBrush whiteBrush = new SolidBrush(Color.White);
            Pen blackpen = new Pen(Color.Black, 1.5F);

            Graphics g = e.Graphics;
            switch  (tempFLAG) {
                case 0:
                    g.FillRectangle(blackBrush, 100, 40, 200, 200);
                    g.FillEllipse(whiteBrush, 100 + (100 - radius[0]), 40 + (100 - radius[0]), radius[0] * 2, radius[0] * 2);

                    break;
                case 1:
                    g.FillRectangle(whiteBrush, 100, 40, 200, 200);
                    g.FillEllipse(blackBrush, 100 + (100 - radius[1]), 40 + (100 - radius[1]), radius[1] * 2, radius[1] * 2);
                    g.FillEllipse(whiteBrush, 100 + (100 - radius[2]), 40 + (100 - radius[2]), radius[2] * 2, radius[2] * 2);
                    g.DrawRectangle(blackpen, 100, 40, 200,200);
                    break;
                case 2:
                    g.FillRectangle(blackBrush, 100, 40, 200, 200);
                    g.FillEllipse(whiteBrush, 100 + (100 - radius[3]), 40 + (100 - radius[3]), radius[3] * 2, radius[3] * 2);
                    g.FillEllipse(blackBrush, 100 + (100 - radius[4]), 40 + (100 - radius[4]), radius[4] * 2, radius[4] * 2);
                    break;
                case 3:
                    g.FillRectangle(whiteBrush, 100, 40, 200, 200);
                    g.FillEllipse(blackBrush, 100 + (100 - radius[5]), 40 + (100 - radius[5]), radius[5] * 2, radius[5] * 2);
                    g.DrawRectangle(blackpen, 100, 40, 200, 200);
                    break;
                default:
                    break;




            }
            //

        }

        private void btnOK_Click(object sender, EventArgs e) {
            this.DialogResult = DialogResult.OK;

        }

        private void btncancel_Click(object sender, EventArgs e) {
            this.Close();
        }
    }
}
