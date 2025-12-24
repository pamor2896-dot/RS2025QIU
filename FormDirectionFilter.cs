using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RSImage2025H
{
    public partial class FormDirectionFilter : Form
    {
        byte flag;
        int[] orient;
        int leng1, leng2;
        string savefilepath;

        public int[] GetOrient
        {
            get
            {
                //得到起始角度和终止角度
                return orient;
            }
        }
        public string GetSaveFilePath
        {
            get
            {
                return savefilepath;
            }

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void StartAngle_ValueChanged(object sender, EventArgs e)
        {
            //判断起始角度不大于终止角度，
            //并且两者相差不大于90度
            if (StartAngle.Value >= orient[1]
                || orient[1] - StartAngle.Value > 90)
            {
                StartAngle.Value = orient[0];
                return;
            }
            orient[0] = Convert.ToInt16(StartAngle.Value);

            //计算起始角度的边长，绘图时使用
            if (orient[0] >= -45 && orient[0] <= 45)
            {
                flag = (byte)((flag & 0xf0) | 0x01);
                leng1 = Convert.ToInt16
                    (Math.Tan(orient[0] *
                    (Math.PI / 180)) * 100);
            }
            else
            {
                flag = (byte)((flag & 0xf0) | 0x02);
                leng1 = Convert.ToInt16
                    (Math.Tan(orient[0] *
                    (Math.PI / 180) - Math.PI / 2) * 100);
            }
            Invalidate();
        }

        private void EndAngle_ValueChanged(object sender, EventArgs e)
        {
            //判断终止角度不小于起始角度，
            //并且两者相差不大于90度
            if (EndAngle.Value <= orient[0]
                || EndAngle.Value - orient[0] > 90)
            {
                EndAngle.Value = orient[1];
                return;
            }
            orient[1] = Convert.ToInt16(EndAngle.Value);

            //计算终止角度的边长，绘图时使用
            if (orient[1] >= -45 && orient[1] <= 45)
            {
                flag = (byte)((flag & 0x0f) | 0x10);
                leng2 = Convert.ToInt16
                    (Math.Tan(orient[1] *
                    (Math.PI / 180)) * 100);
            }
            else
            {
                if (orient[1] > 45 && orient[1] <= 135)
                {
                    flag = (byte)((flag & 0x0f) | 0x20);
                    leng2 = Convert.ToInt16(Math.Tan
                        (orient[1] * (Math.PI / 180)
                        - Math.PI / 2) * 100);
                }
                else
                {
                    flag = (byte)((flag & 0x0f) | 0x40);
                    leng2 = Convert.ToInt16(Math.Tan
                        (orient[1] * (Math.PI / 180)
                        - Math.PI) * 100);
                }
            }
            Invalidate();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Title = "保存文件";
            sfd.Filter = "GeoTIFF文件|*.tif|Erdas img文件|*.img|Bmp文件|*.bmp";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                textBoxSave.Text = sfd.FileName;
                savefilepath = sfd.FileName;
            }
        }

        private void FormDirectionFilter_Paint(object sender, PaintEventArgs e)
        {
            SolidBrush blackBrush =
    new SolidBrush(Color.Black);
            SolidBrush whiteBrush =
                new SolidBrush(Color.White);
            Pen blackPen = new Pen(Color.Black, 1.5F);

            Graphics g = e.Graphics;

            //绘制掩码图矩形
            g.FillRectangle(whiteBrush, 60, 30,
                200, 200);
            g.DrawRectangle(blackPen, 60, 30,
                200, 200);

            Point point1, point2, point3, point4;

            //绘制掩码
            switch (flag)
            {
                case 0x11:
                    //起始角度和终止角度都在-45度~45度之间
                    point1 = new Point(260, 130 - leng1);
                    point2 = new Point(260, 130 - leng2);
                    point3 = new Point(60, 130 + leng1);
                    point4 = new Point(60, 130 + leng2);
                    Point[] curvePoints1 =
                        { point1, point2, new Point(160, 130),
                        point3, point4, new Point(160, 130) };
                    g.FillPolygon(blackBrush, curvePoints1);
                    break;
                case 0x21:
                    //起始角度在-45度~45度之间，终止角度在45度~135度之间
                    point1 = new Point(260, 130 - leng1);
                    point2 = new Point(160 - leng2, 30);
                    point3 = new Point(60, 130 + leng1);
                    point4 = new Point(160 + leng2, 230);
                    Point[] curvePoints2 = { point1,
                        new Point(260, 30), point2,
                        new Point(160, 130), point3,
                        new Point(60, 230), point4,
                        new Point(160, 130)};
                    g.FillPolygon(blackBrush, curvePoints2);
                    break;
                case 0x22:
                    //起始角度和终止角度都在45度~135度之间
                    point1 = new Point(160 - leng1, 30);
                    point2 = new Point(160 - leng2, 30);
                    point3 = new Point(160 + leng1, 230);
                    point4 = new Point(160 + leng2, 230);
                    Point[] curvePoints3 = { point1, point2,
                        new Point(160, 130),
                        point3, point4, new Point(160, 130) };
                    g.FillPolygon(blackBrush, curvePoints3);
                    break;
                case 0x42:
                    //起始角度在45度~135度之间，终止角度在135度以上
                    point1 = new Point(160 - leng1, 30);
                    point2 = new Point(60, 130 + leng2);
                    point3 = new Point(160 + leng1, 230);
                    point4 = new Point(260, 130 - leng2);
                    Point[] curvePoints4 = { point1,
                        new Point(60, 30), point2,
                        new Point(160, 130), point3,
                        new Point(260, 230), point4,
                        new Point(160, 130)};
                    g.FillPolygon(blackBrush, curvePoints4);
                    break;
                default:
                    MessageBox.Show("无效！");
                    break;
            }
            blackBrush.Dispose();
            whiteBrush.Dispose();
            blackPen.Dispose();
        }

        private void FormDirectionFilter_Load(object sender, EventArgs e) {

        }

        private void label4_Click(object sender, EventArgs e) {

        }

        private void textBoxSave_TextChanged(object sender, EventArgs e) {

        }

        public FormDirectionFilter()
        {
            InitializeComponent();

            flag = 0x11;
            orient = new int[2] { 45, 90 };
            leng1 = Convert.ToInt16
                (Math.Tan(orient[0] *
                (Math.PI / 180)) * 100);
            leng2 =
                Convert.ToInt16
                (Math.Tan(orient[1] *
                (Math.PI / 180) -
                Math.PI / 2) * 100);

            //起始角度
            StartAngle.Value = orient[0];
            //终止角度
            EndAngle.Value = orient[1];
        }
    }
}
