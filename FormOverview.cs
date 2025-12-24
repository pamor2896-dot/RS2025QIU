using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OSGeo.GDAL;
using System.Windows.Forms;

namespace RSImage20225H {
    public partial class FormOverview : Form {
        Bitmap bmptemp, bmpcurrent;
        Point startP, endP;
        bool flag = false;
        public FormOverview(Dataset dsIn) {
            InitializeComponent();
            this.ClientSize = new System.Drawing.Size(dsIn.RasterXSize / 4, dsIn.RasterYSize / 4);
            int[] bandlist = new int[1];
            bandlist[0] = 1;
            Rectangle rect = new Rectangle(0, 0, dsIn.RasterXSize/4, dsIn.RasterYSize / 4);    

            ImageProcess ip
                = new ImageProcess();
            bmpcurrent = ip.GetBMP(dsIn, bandlist, rect);
            pictureBox1.Image = bmpcurrent;
            bmptemp =bmpcurrent;
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e) {
            flag = true;
            startP = new Point(e.X, e.Y);
            
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e) {

            if (flag) { 
            //计算得到红框范围
            //控制移动到图外之后的坐标
            int mouseX = e.X, mouseY = e.Y;
                if(mouseX < 0) 
                    mouseX = 0;
                if(mouseY < 0) 
                    mouseY = 0;
                if(mouseX > ClientSize.Width) 
                    mouseX = ClientSize.Width;
                if(mouseY > ClientSize.Height) 
                    mouseY = ClientSize.Height;

                endP = new Point(e.X, e.Y);
                bmptemp = (Bitmap)bmpcurrent.Clone();
                Rectangle rect = new Rectangle(
                    Math.Min(startP.X, endP.X),
                    Math.Min(startP.Y, endP.Y),
                    Math.Abs(startP.X - endP.X),
                    Math.Abs(startP.Y - endP.Y));
                //将该红框范围绘制到缩略图上去
                //构造画布
                
                Graphics g = Graphics.FromImage(bmptemp);
                //画笔绘制红框
                g.DrawRectangle(Pens.Red, rect);
                g.Dispose();
                //带红框的图片贴到pictureBox1上去
                pictureBox1.Image = bmptemp;
                //重置bmptemp，盖上红框
                //bmptemp = (Bitmap)bmpcurrent.Clone();
                

                //将红框范围复制欸Formclip的窗体里的四个文本框
                Params.m_FormClip .textBoxXfrom.Text = (rect.X*4).ToString();
                Params.m_FormClip.textBoxYfrom.Text = (rect.Y*4).ToString();
                Params.m_FormClip.textBoxXto.Text = ((rect.X + rect.Width)*4).ToString();
                Params.m_FormClip.textBoxYto.Text = ((rect.Y + rect.Height)*4).ToString();


            }
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e) {
            flag = false;
        }

        private void pictureBox1_Click(object sender, EventArgs e) {
            

        }
    }
}
