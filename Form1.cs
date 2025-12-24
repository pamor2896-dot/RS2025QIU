using OSGeo.GDAL;
using RSImage2025H;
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
    public partial class Form1 : Form {
        Dataset currentDS = null;
        Bitmap currentBMP = null;
        FT_fft fftClass = null;
        public Form1() {
            InitializeComponent();
            Gdal.AllRegister();
            Params.m_Form1 = this;
            fftClass = new FT_fft();
        }

        private void btnLoadImage_Click(object sender, EventArgs e) {
            comboBoxR.Items.Clear();
            comboBoxG.Items.Clear();
            comboBoxB.Items.Clear();


            //步骤1获得TM图像文件路径
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() != DialogResult.OK) {
                return;
            }
            string filepath = ofd.FileName;
            //步骤2打开加载该图像到内存中
            currentDS =
                Gdal.Open(filepath, Access.GA_ReadOnly);
            //步骤3显示图像宽高
            labelHeight.Text = "高：" + currentDS.RasterYSize.ToString();
            labelWidth.Text = "宽：" + currentDS.RasterXSize.ToString();
            //将图像波段填充到下拉框
            for (int i = 1; i <= currentDS.RasterCount; i++) {
                comboBoxR.Items.Add("Band" + i.ToString());
                comboBoxG.Items.Add("Band" + i.ToString());
                comboBoxB.Items.Add("Band" + i.ToString());
            }
            comboBoxR.SelectedIndex = 0;
            comboBoxG.SelectedIndex = 0;
            comboBoxB.SelectedIndex = 0;
        }

        private void comboBoxB_SelectedIndexChanged(object sender, EventArgs e) {

        }

        private void comboBoxG_SelectedIndexChanged(object sender, EventArgs e) {

        }

        private void comboBoxR_SelectedIndexChanged(object sender, EventArgs e) {

        }

        private void labelHeight_Click(object sender, EventArgs e) {

        }

        private void labelWidth_Click(object sender, EventArgs e) {

        }

        private void pictureBox1_Click(object sender, EventArgs e) {

        }

        private void label1_Click_1(object sender, EventArgs e) {

        }

        private void label2_Click(object sender, EventArgs e) {

        }

        private void radioButtonGray_CheckedChanged(object sender, EventArgs e) {
            if (radioButtonGray.Checked == true) {
                comboBoxG.Enabled = false;
                comboBoxB.Enabled = false;

            } else {
                comboBoxG.Enabled = true;
                comboBoxB.Enabled = true;
            }
        }

        private void button1_Click(object sender, EventArgs e) {
            //步骤1：获取得到用户输入参数
            //得到选择的波段列表
            int[] bandlist;
            if (radioButtonGray.Checked == true) {
                bandlist = new int[1];
                bandlist[0] = comboBoxR.SelectedIndex + 1;

            } else {
                bandlist = new int[3];
                bandlist[0] = comboBoxR.SelectedIndex + 1;
                bandlist[1] = comboBoxG.SelectedIndex + 1;
                bandlist[2] = comboBoxB.SelectedIndex + 1;

            }
            //得到显示区域
            Rectangle rect = new Rectangle(0, 0, pictureBox1.Width, pictureBox1.Height);

            //步骤2：调用GetBMP函数，得到返回的BMP图片
            if (currentDS == null) {
                MessageBox.Show("请先加载图像");
                return;
            }
            ImageProcess ip = new ImageProcess();

            currentBMP = ip.GetBMP(currentDS, bandlist, rect);


            //步骤3：将该bmp图片贴到pictureBox上
            pictureBox1.Image = currentBMP;
        }

        private void groupBox1_Enter(object sender, EventArgs e) {

        }



        private void ToolStripMenuItemClip_Click(object sender, EventArgs e) {
            if (currentDS == null) {
                MessageBox.Show("请先加载图像");
                return;
            }

            FormClip fc = new FormClip(currentDS);
            fc.ShowDialog();
        }

        private void ToolStripMenuItemRotate_Click(object sender, EventArgs e) {

            if (currentDS == null) {
                MessageBox.Show("请先加载图像");
                return;
            }
            FormRotate fr = new FormRotate(currentDS);
            fr.ShowDialog();
        }

        private void pictureBox1_Click_1(object sender, EventArgs e) {

        }

        private void progressBar1_Click(object sender, EventArgs e) {

        }

        private void labelrogress_Click(object sender, EventArgs e) {

        }

        private void toolStripProgressBar1_Click(object sender, EventArgs e) {

        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e) {

        }

        private void ToolStripMenuItemHistogram_Click(object sender, EventArgs e) {
            if (currentBMP == null) {
                MessageBox.Show("请先加载图像");
                return;
            }
            FormHistogram fh = new FormHistogram(currentBMP);
            fh.ShowDialog();

        }

        private void toolStripSplitButton2_ButtonClick(object sender, EventArgs e) {

        }

        private void ToolStripMenuItemBalance_Click(object sender, EventArgs e) {
            if (currentBMP == null) {
                MessageBox.Show("请先加载图像");
                return;
            }

            Bitmap balancedBMP = null;

            ImageProcess.balance(currentBMP, out balancedBMP);
            pictureBox1.Image = balancedBMP;
            currentBMP = balancedBMP;

        }

        private void toolStripSplitButton1_ButtonClick(object sender, EventArgs e) {

        }



        private void toolStripSplitButton3_ButtonClick(object sender, EventArgs e) {

        }

        private void spatialfilterToolStripMenuItem_Click(object sender, EventArgs e) {
            FormSpatialFilter fsf = new FormSpatialFilter(currentDS);
            if (currentBMP == null) {
                MessageBox.Show("请先加载图像");
                return;
            }
            fsf.ShowDialog();

        }

        private void toolStripButton1_Click(object sender, EventArgs e) {

        }

        private void ToolStripMenuItemComponentFilter_Click(object sender, EventArgs e) {
            if (currentDS == null) {
                MessageBox.Show("请先加载图像");
                return;
            }
            FrecomponentFilter fcf = new FrecomponentFilter();

            if (fcf.ShowDialog() == DialogResult.OK) {
                this.toolStripProgressBar1.Value = 0;
                int bytes = currentDS.RasterXSize * currentDS.RasterYSize;
                byte[] grayValues = new byte[bytes];
                FT_Complex[] freDom = new FT_Complex[bytes];
                FT_Complex[] tempDD = new FT_Complex[bytes];
                byte[] tempArray = new byte[bytes];
                byte[] tempRadius = new byte[6];

                //创建输出图像
                int w = currentDS.RasterXSize;
                int h = currentDS.RasterYSize;
                Driver dr = Gdal.GetDriverByName("GTiff");
                Dataset dsOut = dr.Create(fcf.m_Savefilepath, w, h, currentDS.RasterCount, DataType.GDT_Byte, null);
                Band bandIn = null, bandOut = null;
                tempRadius = fcf.m_Radius;
                byte flag = fcf.m_TempFLAG;
                //计算掩码半径对应的真实图像的长度
                int minLen = Math.Min(w, h);
                double[] radius = new double[6];
                for (int i = 0; i < 6; i++) {
                    radius[i] = tempRadius[i] * minLen / 100.0;
                }
                //逐波段处理
                for (int k = 1; k <= currentDS.RasterCount; k++) {
                    bandIn = currentDS.GetRasterBand(k);
                    bandIn.ReadRaster(0, 0, w, h, grayValues, w, h, 0, 0);
                    //调用二位傅里叶正变换
                    freDom = fftClass.fft2D(grayValues, w, h, true);
                    for (int i = 0; i < h; i++) {
                        for (int j = 0; j < w; j++) {
                            //当前像素点到几何中心的距离
                            double distance = (double)((j - w / 2) * (j - w / 2) + (i - h / 2) * (i - h / 2));
                            distance = Math.Sqrt(distance);
                            switch (flag) {
                                case 0:
                                    if (distance > radius[0]) {
                                        tempDD[i * w + j] = new FT_Complex(0.0, 0.0);
                                    } else {
                                        tempDD[i * w + j] = new FT_Complex(1.0, 1.0);
                                    }
                                    break;
                                case 1:
                                    if (distance < radius[1] && distance > radius[2]) {
                                        tempDD[i * w + j] = new FT_Complex(0.0, 0.0);
                                    } else {
                                        tempDD[i * w + j] = new FT_Complex(1.0, 1.0);
                                    }
                                    break;
                                case 2:
                                    if (distance > radius[3] || distance < radius[4]) {
                                        tempDD[i * w + j] = new FT_Complex(0.0, 0.0);
                                    } else {
                                        tempDD[i * w + j] = new FT_Complex(1.0, 1.0);
                                    }

                                    break;
                                case 3:
                                    if (distance < radius[5]) {
                                        tempDD[i * w + j] = new FT_Complex(0.0, 0.0);
                                    } else {
                                        tempDD[i * w + j] = new FT_Complex(1.0, 1.0);
                                    }
                                    break;
                                default:
                                    MessageBox.Show("无效");
                                    break;

                            }

                        }
                    }
                    //频域率乘以掩码
                    for (int i = 0; i < bytes; i++) {
                        freDom[i] *= tempDD[i];

                    }
                    //调用二维傅里叶逆变换
                    tempArray = fftClass.ifft2D(freDom, w, h, true);
                    //写入输出图像
                    grayValues = (byte[])tempArray.Clone();
                    bandOut = dsOut.GetRasterBand(k);
                    bandOut.WriteRaster(0, 0, w, h, grayValues, w, h, 0, 0);
                    this.toolStripProgressBar1.Value = (int)(k * (100.0 / dsOut.RasterCount));


                }
                bandOut.FlushCache();
                bandOut.Dispose();
                bandIn.FlushCache();
                bandIn.Dispose();
                dsOut.FlushCache();
                dsOut.Dispose();
                MessageBox.Show("成分滤波处理完成！");



            }
        }

        private void radioButtonRGB_CheckedChanged(object sender, EventArgs e) {

        }

        private void ToolStripMenuItem_Click(object sender, EventArgs e) {
            if (currentDS == null) {
                MessageBox.Show("请先加载图像");
                return;
            }

            FormDirectionFilter freDFDialog = new FormDirectionFilter();
            if (freDFDialog.ShowDialog() == DialogResult.OK) {
                this.toolStripProgressBar1.Value = 0;
                int bytes = currentDS.RasterXSize *
                    currentDS.RasterYSize;
                byte[] grayValues = new byte[bytes];

                FT_Complex[] freDom = new FT_Complex[bytes];
                byte[] tempArray = new byte[bytes];
                int[] tempOrient = new int[2];
                //得到起始角度和终止角度
                tempOrient = freDFDialog.GetOrient;

                byte flag = 1;
                //确定所滤波的方位的区间
                if (tempOrient[1] <= 0) {
                    flag = 1;
                }
                if (tempOrient[0] <= 0 && tempOrient[1] > 0) {
                    flag = 2;
                }
                if (tempOrient[0] > 0 && tempOrient[1] < 180) {
                    flag = 3;
                }
                if (tempOrient[1] > 180) {
                    flag = 4;
                }

                Band bandRead = null;
                string savefilepath = freDFDialog.GetSaveFilePath;
                Driver dr = Gdal.GetDriverByName("GTiff");
                Dataset dsWrite = dr.Create(savefilepath,
                    currentDS.RasterXSize,
                    currentDS.RasterYSize,
                    currentDS.RasterCount,
                    DataType.GDT_Byte, null);
                Band bandWrite = null;

                for (int n = 1; n <= currentDS.RasterCount; n++) {
                    //读取波段数据到缓冲区
                    bandRead = currentDS.GetRasterBand(n);
                    bandRead.ReadRaster(0, 0,
                        currentDS.RasterXSize, currentDS.RasterYSize,
                        grayValues,
                        currentDS.RasterXSize, currentDS.RasterYSize, 0, 0);

                    //调用二维傅里叶变换，需要坐标位移
                    freDom = fftClass.fft2D
                        (grayValues, currentDS.RasterXSize,
                        currentDS.RasterYSize, true);

                    double tempD;

                    for (int i = 0; i < currentDS.RasterYSize; i++) {
                        for (int j = 0; j < currentDS.RasterXSize; j++) {
                            //得到当前像素相对于图像中心的角度
                            tempD = (Math.Atan2(currentDS.RasterYSize / 2 - i,
                                j - currentDS.RasterXSize / 2)) * 180 / Math.PI;

                            //掩码赋值
                            switch (flag) {
                                case 1:
                                    if ((tempD <= tempOrient[1] && tempD >= tempOrient[0]) ||
                                        (tempD <= (tempOrient[1] + 180) && tempD >= (tempOrient[0] + 180))) {
                                        freDom[i * currentDS.RasterXSize + j] = new FT_Complex(0.0, 0.0);
                                    }
                                    break;
                                case 2:
                                    if ((tempD <= tempOrient[1] && tempD >= tempOrient[0] /*&& tempD != 0*/) ||
                                        (tempD <= tempOrient[1] - 180 && tempD > -180) || (tempD > tempOrient[0] + 180 && tempD <= 180)) {
                                        freDom[i * currentDS.RasterXSize + j] = new FT_Complex(0.0, 0.0);
                                    }
                                    break;
                                case 3:
                                    if ((tempD <= tempOrient[1] && tempD >= tempOrient[0]) ||
                                        (tempD <= tempOrient[1] - 180 && tempD >= tempOrient[0] - 180)) {
                                        freDom[i * currentDS.RasterXSize + j] = new FT_Complex(0.0, 0.0);
                                    }
                                    break;
                                case 4:
                                    if (((tempD <= tempOrient[1] - 180) && (tempD >= tempOrient[0] - 180)) || (tempD <= tempOrient[1] - 360 && tempD >= -180) || (tempD >= tempOrient[0] && tempD <= 180)) {
                                        freDom[i * currentDS.RasterXSize + j] = new FT_Complex(0.0, 0.0);
                                    }
                                    break;
                                default:
                                    MessageBox.Show("无效！");
                                    break;
                            }

                        }
                    }

                    //调用二维傅里叶逆变换
                    tempArray = fftClass.ifft2D
                        (freDom, currentDS.RasterXSize,
                        currentDS.RasterYSize, true);
                    grayValues = (byte[])tempArray.Clone();

                    //将缓冲区写出到波段数据
                    bandWrite = dsWrite.GetRasterBand(n);
                    bandWrite.WriteRaster(0, 0,
                        currentDS.RasterXSize, currentDS.RasterYSize, grayValues,
                        currentDS.RasterXSize, currentDS.RasterYSize, 0, 0);

                    this.toolStripProgressBar1.Value = n * (100 / currentDS.RasterCount);
                }
                MessageBox.Show("Done!");

                bandWrite.FlushCache();
                bandWrite.Dispose();
                bandRead.Dispose();
                dsWrite.Dispose();
            }
        }

        private void JDFLToolStripMenuItem_Click(object sender, EventArgs e) {
            if (currentDS == null) {
                MessageBox.Show("请先加载图像");
                return;
            }
            FormSupervised_Classification jdfl = new FormSupervised_Classification(currentBMP);
            jdfl.ShowDialog();
        }

        private void kMEANSToolStripMenuItem_Click(object sender, EventArgs e) {
            FormFJDFL fjdfl = new FormFJDFL();
            fjdfl.ShowDialog();
        }

        private void toolStripSplitButtonInformationextraction_ButtonClick(object sender, EventArgs e) {

        }

        private void nDVIToolStripMenuItem_Click(object sender, EventArgs e) {
            if (currentDS == null) {
                MessageBox.Show("请先加载图像");
                return;
            }
            FormNDVI ndvi = new FormNDVI(currentDS);
            ndvi.ShowDialog();
        }

        private void nDWIToolStripMenuItem_Click(object sender, EventArgs e) {
            if (currentDS == null) {
                MessageBox.Show("请先加载图像");
                return;
            }
            FormNDWI ndwi = new FormNDWI(currentDS);
            ndwi.ShowDialog();
        }

        private void nDBIToolStripMenuItem_Click(object sender, EventArgs e) {
            if (currentDS == null) {
                MessageBox.Show("请先加载图像");
                return;
            }
            FormNDBI ndbi = new FormNDBI(currentDS);
            ndbi.ShowDialog();
        }
    }
}

       
 

