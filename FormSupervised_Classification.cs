using OSGeo.GDAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
//已知：BMP
//未知：1.目标的特征空间；2最小距离阈值；3.保存路径
//外循环：1.获取分类所需的每一个参数；2.调用分类函数；
//内循环：1。计算特征向量2.创建输出结果图像（BMP）3.逐像素计算与目标类别的距离；4.判断最小距离是否小于阈值；5.赋值;6.释放内存

namespace RSImage20225H {
    public partial class FormSupervised_Classification : Form {
        Point startPoint, endPoint;
        bool isDrawing = false;
        Bitmap bmpCurrent, bmpTemp;
        Rectangle rectCurrent;
        int[] vectorGreenland, vectorWater, vectorSilt;
        string saveFilePath;
        double threshold;
        bool isGet = true;

        public FormSupervised_Classification(Bitmap bitmap) {

            InitializeComponent();
            pictureBoxRaster.Image = bitmap;

            bmpCurrent = bitmap;
            bmpTemp = bitmap;
        }
        Bitmap cutImage(Image img, Rectangle rect) {
            Bitmap b = new Bitmap(rect.Width, rect.Height, PixelFormat.Format24bppRgb);//先定义一个位图
            Graphics g = Graphics.FromImage(b);//从位图中创建一个画布
            g.DrawImage(img, 0, 0, rect, GraphicsUnit.Pixel);//将img画到画布上
            g.Dispose();
            return b;
        }
        int[] rgbVector(Bitmap bmp) {
            int[] vector = new int[3];
            long sumR, sumG, sumB;
            Rectangle rt = new Rectangle(0, 0, bmp.Width, bmp.Height);
            BitmapData bmpData = bmp.LockBits(rt, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            unsafe {

                sumR = 0; sumG = 0; sumB = 0;
                for (int y = 0; y < bmpData.Height; y++) {
                    byte* ptr = (byte*)bmpData.Scan0 + y * bmpData.Stride;
                    for (int x = 0; x < bmpData.Width; x++) {
                        sumB += *(ptr + x * 3 + 0);
                        sumG += *(ptr + x * 3 + 1);
                        sumR += *(ptr + x * 3 + 2);

                    }
                }

            }
            bmp.UnlockBits(bmpData);
            vector[0] = (int)(sumR / (bmp.Width * bmp.Height));
            vector[1] = (int)(sumG / (bmp.Width * bmp.Height));
            vector[2] = (int)(sumB / (bmp.Width * bmp.Height));
            return vector;

        }
        private void pictureBoxRaster_MouseDown(object sender, MouseEventArgs e) {
            startPoint = new Point(e.X, e.Y);
            isDrawing = true;
        }

        private void pictureBoxRaster_MouseMove(object sender, MouseEventArgs e) {
            if (isDrawing == false) {
                return;
            }

            bmpTemp = (Bitmap)bmpCurrent.Clone();
            endPoint = new Point(e.X, e.Y);
            Graphics g = Graphics.FromImage(bmpTemp);

            Rectangle rect = new Rectangle(
                Math.Min(startPoint.X, endPoint.X),
                Math.Min(startPoint.Y, endPoint.Y),
                Math.Abs(startPoint.X - endPoint.X),
                Math.Abs(startPoint.Y - endPoint.Y));

            g.DrawRectangle(Pens.Red, rect);
            int mouseX = e.X, mouseY = e.Y;
            if (mouseX < 0)
                mouseX = 0;
            if (mouseY < 0)
                mouseY = 0;
            if (mouseX > rect.Width)
                mouseX = rect.Width;
            if (mouseY > rect.Height)
                mouseY = rect.Height;

            g.Dispose();
            pictureBoxRaster.Image = bmpTemp;

            rectCurrent = rect;
        }


        private void pictureBoxRaster_MouseUp(object sender, MouseEventArgs e) {
            endPoint = new Point(e.X, e.Y);
            isGet = false;
            isDrawing = false;
        }

        private void FormSupervised_Classification_Load(object sender, EventArgs e) {

        }

        private void btnGetGreenland_Click(object sender, EventArgs e) {
               
            pictureBoxGreenland.Image = cutImage(bmpCurrent, rectCurrent);
            

        }

        private void btnGetWater_Click(object sender, EventArgs e) {
            pictureBoxWater.Image = cutImage(bmpCurrent, rectCurrent);
        }

        private void btnGetSilt_Click(object sender, EventArgs e) {
            pictureBoxSilt.Image = cutImage(bmpCurrent, rectCurrent);
        }

        private void pictureBox1_Click(object sender, EventArgs e) {

        }

        private void textBoxSaveFilePath_TextChanged(object sender, EventArgs e) {

        }

        private void btnOK_Click(object sender, EventArgs e) {
            //步骤1：获取最小距离监督分类所需参数
            //计算特征向量
            vectorGreenland = rgbVector((Bitmap)pictureBoxGreenland.Image);
            vectorWater = rgbVector((Bitmap)pictureBoxWater.Image);
            vectorSilt = rgbVector((Bitmap)pictureBoxSilt.Image);
            //获取阈值
            if (string.IsNullOrEmpty(textBoxThreshold.Text)) {
                MessageBox.Show("请输入最小距离阈值！");
                return;
            }
            threshold = Convert.ToDouble(textBoxThreshold.Text);
            //获取保存路径
            if (string.IsNullOrEmpty(textBoxSaveFilePath.Text)) {
                MessageBox.Show("请选择保存路径！");
                return;
            }
            saveFilePath = textBoxSaveFilePath.Text;
            //步骤2：调用最小距离分类函数
            Bitmap result = MiniDistanceJDFL(bmpCurrent,vectorGreenland,vectorWater,vectorSilt,threshold);
            result.Save(saveFilePath);
            //步骤3：提示处理完毕
            MessageBox.Show("分类处理完毕！");


        }

        private void btncancel_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e) {
            SaveFileDialog sfd = new SaveFileDialog();
            if (sfd.ShowDialog() == DialogResult.OK) {
                textBoxSaveFilePath.Text = sfd.FileName;
            }
        }
        Bitmap MiniDistanceJDFL(Bitmap bmp, int[] vectorGreenland, int[] vectorWater, int[] vectorSilt, double threshold) {
            //1创建输出图像
            Bitmap result = (Bitmap)bmp.Clone();
            Rectangle rt = new Rectangle(0, 0, bmp.Width, bmp.Height);
            //2.逐像素计算与各类别的距离
            double[] miniDistance = new double[3];
            int index_miniDistance = 0;
            for (int i = 0; i < bmp.Width; i++) {
                for (int j = 0; j < bmp.Height; j++) {
                    double currentDistance = 999;
                    Color srcColor = result.GetPixel(i, j);
                    //计算与绿地的距离
                    miniDistance[0] = Math.Sqrt(
                        (srcColor.R - vectorGreenland[0]) * (srcColor.R - vectorGreenland[0])
                        + (srcColor.G - vectorGreenland[1]) * (srcColor.G - vectorGreenland[1])
                        + (srcColor.B - vectorGreenland[2]) * (srcColor.B - vectorGreenland[2])
                        );
                    miniDistance[1] = Math.Sqrt(
                        (srcColor.R - vectorWater[0]) * (srcColor.R - vectorWater[0])
                        + (srcColor.G - vectorWater[1]) * (srcColor.G - vectorWater[1])
                        + (srcColor.B - vectorWater[2]) * (srcColor.B - vectorWater[2])
                        );
                    miniDistance[2] = Math.Sqrt(
                        (srcColor.R - vectorSilt[0]) * (srcColor.R - vectorSilt[0])
                        + (srcColor.G - vectorSilt[1]) * (srcColor.G - vectorSilt[1])
                        + (srcColor.B - vectorSilt[2]) * (srcColor.B - vectorSilt[2])
                        );
                    //3.获得三种类别的最小值，再与给定阈值进行比较
                    for (int k = 0; k < 3; k++) {
                        if (miniDistance[k] < currentDistance) {
                            currentDistance = miniDistance[k];
                            index_miniDistance = k;
                        }
                    }
                    //4.判断最小距离是否小于阈值，若小于则赋值，否则赋值为背景色
                    Color newColor = new Color();
                    if (currentDistance > threshold) {
                        newColor = Color.FromArgb(0, 0, 0);

                    } else {
                        switch (index_miniDistance) {
                            case 0:
                                newColor = Color.FromArgb(0, 255, 0);
                                break;
                            case 1:
                                newColor = Color.FromArgb(0, 0, 255);
                                break;
                            case 2:
                                newColor = Color.FromArgb(0, 0, 255);
                                break;
                            default:
                                break;
                        }
                    }
                    result.SetPixel(i, j, newColor);
                }

            }
            return result;
        }
    }
}



