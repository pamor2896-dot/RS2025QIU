using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Imaging;

namespace RSImage20225H {
    public partial class FormHistogram : Form {
        
        int[] countPixel = null;
        int maxPixel = 0;

        public FormHistogram(Bitmap bmp) {
            InitializeComponent();
            //直方图统计
            countPixel = new int[256];
            Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            BitmapData bmpData = bmp.LockBits(rect, ImageLockMode.ReadOnly, bmp.PixelFormat);
            IntPtr ptr = bmpData.Scan0;
            int bytes = bmp.Width * bmp.Height * 3;
            byte[] grayValues = new byte[bytes];
            System.Runtime.InteropServices.Marshal.Copy(ptr, grayValues, 0, bytes);
            //遍历所有像素，统计灰度等级出现的频次
            byte temp = 0;
            Array.Clear(countPixel, 0, 256);
            for (int i = 0; i < bytes; i++) {
                temp = grayValues[i];
                countPixel[temp]++;
                if (countPixel[temp] > maxPixel) {
                    maxPixel = countPixel[temp];
                }
            }
            System.Runtime.InteropServices.Marshal.Copy(grayValues, 0, ptr, bytes);

            bmp.UnlockBits(bmpData);
        }

        private void FormHistogram_Load(object sender, EventArgs e) {
          
           
        }

        private void FormHistogram_Paint(object sender, PaintEventArgs e) {
            //绘制直方图
            Graphics g = e.Graphics;
            Pen pen = new Pen(Brushes.Black, 1);
            //绘制坐标轴
            g.DrawLine(pen, 50, 240, 320, 240);
            g.DrawLine(pen, 50, 240, 50, 30);
            g.DrawLine(pen, 100, 240, 100, 242);
            g.DrawLine(pen, 150, 240, 150, 242);
            g.DrawLine(pen, 200, 240, 200, 242);
            g.DrawLine(pen, 250, 240, 250, 242);
            g.DrawLine(pen, 300, 240, 300, 242);

            g.DrawString("0", new Font("Arial", 8), Brushes.Black, 46, 245);
            g.DrawString("50", new Font("Arial", 8), Brushes.Black, 96, 245);
            g.DrawString("100", new Font("Arial", 8), Brushes.Black, 146, 245);
            g.DrawString("150", new Font("Arial", 8), Brushes.Black, 196, 245);
            g.DrawString("200", new Font("Arial", 8), Brushes.Black, 246, 245);
            g.DrawString("250", new Font("Arial", 8), Brushes.Black, 296, 245);

            g.DrawString(maxPixel.ToString(), new Font("Arial", 8), Brushes.Black, new PointF(18,34));

            double temp = 0;
            pen = new Pen(Brushes.Red, 1);
            for (int i = 0; i < 256; i++) {
                temp = 200.0 * countPixel[i] / maxPixel;
                g.DrawLine(pen, 50 + i, 240, 50 + i, 240 - (float)temp);

            }

            }
    }
}
