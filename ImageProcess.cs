using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OSGeo.GDAL;
using System.Drawing;
using System.CodeDom;
using System.Drawing.Imaging;


namespace RSImage20225H { 
    public class ImageProcess {
        public void NDBI(Dataset dsIn, int SWIR, int NIR, double T, byte B, string savepath) {
            // 步骤1：创建输出图像
            Driver dr = Gdal.GetDriverByName("GTiff");
            Dataset dsOut = dr.Create(savepath, dsIn.RasterXSize, dsIn.RasterYSize,
                1, DataType.GDT_Byte, null);

            // 步骤2：读取波段数据
            Band bandSWIR = dsIn.GetRasterBand(SWIR);
            Band bandNIR = dsIn.GetRasterBand(NIR);
            int w = dsIn.RasterXSize;
            int h = dsIn.RasterYSize;

            float[] bufferSWIR = new float[w * h];
            float[] bufferNIR = new float[w * h];

            bandSWIR.ReadRaster(0, 0, w, h, bufferSWIR, w, h, 0, 0);
            bandNIR.ReadRaster(0, 0, w, h, bufferNIR, w, h, 0, 0);

            // 步骤3：计算NDBI
            byte[] bufferOut = new byte[w * h];

            for (int i = 0; i < h; i++) {
                for (int j = 0; j < w; j++) {
                    int index = i * w + j;
                    float swir = bufferSWIR[index];
                    float nir = bufferNIR[index];

                   
                    double ndbi = 0;
                    ndbi = (double)(swir - nir) / (nir + swir);
                    

                    //步骤4：判断NDVI值与阈值T的关系，设置输出像素值
                    if (ndbi >= T) {
                        bufferOut[index] = 0;
                    } else {
                        bufferOut[index] = B;
                    }
                }
            }
        
            

            // 步骤4：写入输出
            Band bandOut = dsOut.GetRasterBand(1);
            bandOut.WriteRaster(0, 0, w, h, bufferOut, w, h, 0, 0);

            // 步骤5：释放资源
            bandSWIR.FlushCache();
            bandNIR.FlushCache();
            bandOut.FlushCache();
            bandSWIR.Dispose();
            bandNIR.Dispose();
            bandOut.Dispose();
            dsOut.FlushCache();
            dsOut.Dispose();
        }
        public void NDWI(Dataset dsIn, int NIR, int G, double t, byte B, string savepath) {
            //步骤1：根据输入图像创建输出图像dsOut
            Driver dr = Gdal.GetDriverByName("GTiff");
            Dataset dsOut = dr.Create(savepath, dsIn.RasterXSize, dsIn.RasterYSize,
                1, DataType.GDT_Byte, null);

            //步骤2：将输入图像的NIR波段和R波段读到缓冲区bufferNIR和bufferR
            Band bandNIR = dsIn.GetRasterBand(NIR);
            Band bandG = dsIn.GetRasterBand(G);
            int w = dsIn.RasterXSize;
            int h = dsIn.RasterYSize;
            byte[] bufferNIR = new byte[w * h];
            byte[] bufferG = new byte[w * h];
            bandNIR = dsIn.GetRasterBand(NIR);
            bandG = dsIn.GetRasterBand(G);

            bandNIR.ReadRaster(0, 0, w, h, bufferNIR, w, h, 0, 0);
            bandG.ReadRaster(0, 0, w, h, bufferG, w, h, 0, 0);
            //步骤3：逐像素计算NDVI值，并根据阈值T和背景值B，得到输出图像的bufferOut
            byte[] bufferOut = new byte[w * h];
            double ndwi = 0;
            for (int i = 0; i < h; i++) {
                for (int j = 0; j < w; j++) {
                    int index = i * w + j;
                    double nir = bufferNIR[index];
                    double g = bufferG[index];
                    ndwi = (double)(g - nir) / (nir + g);
                     
                    //步骤4：判断NDVI值与阈值T的关系，设置输出像素值
                    if (ndwi >= t) {
                        bufferOut[index] = 0;
                    } else {
                        bufferOut[index] = B;
                    }
                }
            }
            //步骤4：将bufferOut写入输出图像dsOut
            Band bandOut = dsOut.GetRasterBand(1);
            bandOut.WriteRaster(0, 0, w, h, bufferOut, w, h, 0, 0);
            //步骤5：释放资源
            bandNIR.FlushCache();
            bandNIR.Dispose();
            bandG.FlushCache();
            bandG.Dispose();
            dsOut.FlushCache();
            dsOut.Dispose();

        }
        public void NDVI(Dataset dsIn,int NIR,int R, double T,byte B,string savepath) {
            //步骤1：根据输入图像创建输出图像dsOut
            Driver dr = Gdal.GetDriverByName("GTiff");
            Dataset dsOut = dr.Create(savepath, dsIn.RasterXSize, dsIn.RasterYSize,
                1, DataType.GDT_Byte, null);

            //步骤2：将输入图像的NIR波段和R波段读到缓冲区bufferNIR和bufferR
            Band bandNIR = dsIn.GetRasterBand(NIR);
            Band bandR = dsIn.GetRasterBand(R);
            int w = dsIn.RasterXSize;
            int h = dsIn.RasterYSize;
            byte[] bufferNIR = new byte[w * h];
            byte[] bufferR = new byte[w * h];
            bandNIR=dsIn.GetRasterBand(NIR);
            bandR=dsIn.GetRasterBand(R);
            
            bandNIR.ReadRaster(0, 0, w, h, bufferNIR, w, h, 0, 0);
            bandR.ReadRaster(0, 0, w, h, bufferR, w, h, 0, 0);
            //步骤3：逐像素计算NDVI值，并根据阈值T和背景值B，得到输出图像的bufferOut
            byte[] bufferOut = new byte[w * h];
            double ndvi = 0;
            for (int i = 0; i < h; i++) {
                for (int j = 0; j < w; j++) {
                    int index = i * w + j;
                    double nir = bufferNIR[index];
                    double r = bufferR[index];
                    ndvi = (double)(nir - r) / (nir + r );
            //步骤4：判断NDVI值与阈值T的关系，设置输出像素值
                    if (ndvi >= T) {
                        bufferOut[index] = 0;
                    } else {
                        bufferOut[index] = B;
                    }
                }
            }
            //步骤4：将bufferOut写入输出图像dsOut
            Band bandOut = dsOut.GetRasterBand(1);
            bandOut.WriteRaster(0, 0, w, h, bufferOut, w, h, 0, 0);
            //步骤5：释放资源
            bandNIR.FlushCache();
            bandNIR.Dispose();
            bandR.FlushCache();
            bandR.Dispose();
            dsOut.FlushCache();
            dsOut.Dispose();

        }
        public void SpatialFilter(Dataset dsIn, int method, int size, string filepath) {
            //步骤1：根据输入图像创建输出图像dsOut
            
            Params.m_Form1.toolStripProgressBar1.Value = 0;
            Driver dr = Gdal.GetDriverByName("GTiff");
            int w = dsIn.RasterXSize;
            int h = dsIn.RasterYSize;
            Dataset dsOut = dr.Create(filepath, w, h, dsIn.RasterCount, dsIn.GetRasterBand(1).DataType, null);
            int hs = size / 2;
            // 滤波核半宽，避免重复计算
            //步骤2：将输入图像逐波段读到缓冲区bufferIn
            Band bandIn = null, bandOut = null;
            byte[] bufferIn = new byte[w * h];
            byte[] bufferOut = new byte[w * h];
            byte[] temp = new byte[size * size];//size*size

            int s = size * size;
            for (int k = 1; k <= dsIn.RasterCount; k++) {
                bandIn = dsIn.GetRasterBand(k);
                bandOut = dsOut.GetRasterBand(k);
                bandIn.ReadRaster(0, 0, w, h, bufferIn, w, h, 0, 0);

                //步骤3:逐像素基于滤波方法进行计算得到bufferOut

                for (int i = hs; i < h - hs; i++) {
                    for (int j = hs; j < w - hs; j++) {
                        int f = 0;
                        for (int n = 0; n < size; n++) {
                            for (int m = 0; m < size; m++) {
                                int row = i + n - hs;
                                int col = j + m - hs;
                                temp[f++] = bufferIn[row * w + col];
                            }
                        }

                        if (method == 0)//均值滤波
                        {
                            int sum = 0;
                            for(int t=0;t<s;t++)
                                sum += temp[t];
                            bufferOut[i * w + j] = (byte)(sum / s);
                        } else if (method == 1)//中值滤波
                            {
                            //排序
                            Array.Sort(temp);
                            bufferOut[i * w + j] = temp[s / 2];
                        } else if (method == 2)//SobelH算子
                            {
                            // 定义Sobel算子的y方向卷积核
                            int[,] sobelY = new int[3, 3] { { -1, -2, -1 }, { 0, 0, 0 }, { 1, 2, 1 } };
                            int gy = 0;
                            f = 0;
                            // 计算y方向的梯度
                            for (int x = 0; x < 3; x++) {
                                for (int y = 0; y < 3; y++) {
                                    gy += temp[f] * sobelY[x, y];
                                    f++;
                                }
                            }
                            // 计算梯度幅度
                            int gradient = (int)Math.Sqrt(gy * gy);
                            // 限制在0-255范围内
                            if (gradient > 255) gradient = 255;
                            if (gradient < 0) gradient = 0;
                            bufferOut[i * w + j] = (byte)gradient;
                        }else if(method == 3) //SobelW算子 
                            {
                            // 定义Sobel算子的x方向卷积核
                            int[,] sobelX = new int[3, 3] { { -1, 0, 1 }, { -2, 0, 2 }, { -1, 0, 1 } };
                            int gx = 0;
                            f = 0;
                            // 计算x方向和y方向的梯度
                            for (int x = 0; x < 3; x++) {
                                for (int y = 0; y < 3; y++) {
                                    gx += temp[f] * sobelX[x, y];
                                    f++;
                                }
                            }
                            // 计算梯度幅度
                            int gradient = (int)Math.Sqrt(gx * gx);
                            // 限制在0-255范围内
                            if (gradient > 255) gradient = 255;
                            if (gradient < 0) gradient = 0;
                            bufferOut[i * w + j] = (byte)gradient;
                        }else if(method == 4)//拉普拉斯算子 
                            {
                            // 定义拉普拉斯算子的卷积核
                            int[,] laplacian = new int[3, 3] { { 0, 1, 0 }, { 1, -4, 1 }, { 0, 1, 0 } };
                            int laplaceValue = 0;
                            f = 0;
                            // 计算拉普拉斯值
                            for (int x = 0; x < 3; x++) {
                                for (int y = 0; y < 3; y++) {
                                    laplaceValue += temp[f] * laplacian[x, y];
                                    f++;
                                }
                            }
                            // 限制在0-255范围内
                            if (laplaceValue > 255) laplaceValue = 255;
                            if (laplaceValue < 0) laplaceValue = 0;
                            bufferOut[i * w + j] = (byte)laplaceValue;
                        }
                        
                    }
                }
                        for (int i = 0; i < h; i++) {
                            for (int j = 0; j < hs; j++) {
                                bufferOut[i * w + j] = bufferIn[i * w + j];
                                bufferOut[i * w + w - 1 - j] = bufferIn[(i* w + w - 1 - j)];
                            }

                        }
                        for (int i = 0; i < w; i++) {
                            for (int j = 0; j < s; j++) {
                                bufferOut[j * w + i] = bufferIn[j * w + i];
                                bufferOut[(h - 1 - j) * w + i] = bufferIn[(h - 1 - j) * w + i];
                            }

                        }
                        // 步骤5：写入输出波段
                        bandOut.WriteRaster(0, 0, w, h, bufferOut, w, h, 0, 0);
                        bandOut.FlushCache(); // 强制刷新，确保数据写入磁盘

                        // 步骤6：更新进度条
                        Params.m_Form1.toolStripProgressBar1.Value =
                                      (int)(100.0 * k / dsIn.RasterCount);
                        bandIn.FlushCache();
                        bandIn.Dispose();
                        bandOut.FlushCache();
                        bandOut.Dispose();
                    }
                    dsOut.FlushCache();
                    dsOut.Dispose();
                }
            
        

     










        public static void balance(Bitmap srcmap, out Bitmap dstBmp) {
            int[] countR = new int[256];
            int[] countG = new int[256];
            int[] countB = new int[256];
            int[] sumR = new int[256];
            int[] sumG = new int[256];
            int[] sumB = new int[256];
            byte[] mapR = new byte[256];
            byte[] mapG = new byte[256];
            byte[] mapB = new byte[256];

            dstBmp = new Bitmap(srcmap);
            Rectangle rect = new Rectangle(0, 0, srcmap.Width, srcmap.Height);
            BitmapData bmpdata = dstBmp.LockBits(new Rectangle(0, 0, dstBmp.Width, dstBmp.Height),
                ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
            unsafe {
                //统计频次
                for (int i = 0; i < bmpdata.Height; i++) {
                    byte* ptr = (byte*)bmpdata.Scan0 + i * bmpdata.Stride;

                    for (int j = 0; j < bmpdata.Width; j++) {
                        countB[*(ptr + j * 3 + 0)]++;
                        countG[*(ptr + j * 3 + 1)]++;
                        countR[*(ptr + j * 3 + 2)]++;
                    }
                }
                    //累积分布
                    sumB[0] = countB[0];
                    sumG[0] = countG[0];
                    sumR[0] = countR[0];
                    mapB[0] = (byte)(255.0 * sumB[0] / (bmpdata.Width * bmpdata.Height) + 0.5); ;
                    mapG[0] = (byte)(255.0 * sumG[0] / (bmpdata.Width * bmpdata.Height) + 0.5); ;
                    mapR[0] = (byte)(255.0 * sumR[0] / (bmpdata.Width * bmpdata.Height) + 0.5); ;
                    for (int k = 1; k < 256; k++) {
                        sumB[k] = sumB[k - 1] + countB[k];
                        sumG[k] = sumG[k - 1] + countG[k];
                        sumR[k] = sumR[k - 1] + countR[k];
                        //根据累计分布计算映射关系
                        mapB[k] = (byte)(255.0 * sumB[k]  / (bmpdata.Width * bmpdata.Height) + 0.5);
                        mapG[k] = (byte)(255.0 * sumG[k]  / (bmpdata.Width * bmpdata.Height) + 0.5);
                        mapR[k] = (byte)(255.0 * sumR[k]  / (bmpdata.Width * bmpdata.Height) + 0.5);
                    }
                    for (int m=0;m<bmpdata.Height;m++) {
                        byte*pptr = (byte*)bmpdata.Scan0 + m * bmpdata.Stride;
                        for (int n = 0; n < bmpdata.Width; n++) {
                            *(pptr + n * 3 + 0) = mapB[*(pptr + n * 3 + 0)];
                            *(pptr + n * 3 + 1) = mapG[*(pptr + n * 3 + 1)];
                            *(pptr + n * 3 + 2) = mapR[*(pptr + n * 3 + 2)];
                        //// 假设当前像素的蓝色原始值=50
                        //byte oldBlue = *(pptr + n * 3 + 0);  // 读取：50
                        //byte newBlue = mapB[oldBlue];       // 查表：mapB[50] = 52（之前计算的）
                        //*(pptr + n * 3 + 0) = newBlue;      // 写入：52
                    }
                    }
                }
                dstBmp.UnlockBits(bmpdata);
            }

                    
      


      
        public void imgRotate(Dataset dsIn, double angle, byte background, string filepath) {
            //根据输入图像，旋转角度，计算得到输出图像宽高
            int w = dsIn.RasterXSize;
            
            int h = dsIn.RasterYSize;
            //根据旋转角度计算输出图像的四个角点坐标
            //平移
            double SrcX1, SrcY1, SrcX2, SrcY2, SrcX3, SrcY3, SrcX4, SrcY4;
            SrcX1 = -(w - 1) / 2;
            SrcY1 = (h - 1) / 2;
            SrcX2 = (w - 1) / 2;
            SrcY2 = (h - 1) / 2;
            SrcX3 = -(w - 1) / 2;
            SrcY3 = -(h - 1) / 2;
            SrcX4 = (w - 1) / 2;
            SrcY4 = -(h - 1) / 2;
            //旋转得到输出图像的四个角点坐标
            double theta = angle / 180.0 * Params.pi;
            double DstX1, DstY1, DstX2, DstY2, DstX3, DstY3, DstX4, DstY4;
            DstX1 = SrcX1 * Math.Cos(theta) - SrcY1 * Math.Sin(theta);
            DstY1 = SrcY1 * Math.Cos(theta) + SrcX1 * Math.Sin(theta);
            DstX2 = SrcX2 * Math.Cos(theta) - SrcY2 * Math.Sin(theta);
            DstY2 = SrcY2 * Math.Cos(theta) + SrcX2 * Math.Sin(theta);
            DstX3 = SrcX3 * Math.Cos(theta) - SrcY3 * Math.Sin(theta);
            DstY3 = SrcY3 * Math.Cos(theta) + SrcX3 * Math.Sin(theta);
            DstX4 = SrcX4 * Math.Cos(theta) - SrcY4 * Math.Sin(theta);
            DstY4 = SrcY4 * Math.Cos(theta) + SrcX4 * Math.Sin(theta);
            //旋转后的图像大小
            int newW = (int)(Math.Max(Math.Abs(DstX4 - DstX1), Math.Abs(DstX3 - DstX2) + 0.5));

            int newH = (int)(Math.Max(Math.Abs(DstY4 - DstY1), Math.Abs(DstY3 - DstY2) + 0.5));
            //步骤二：创建一个输出图像dsOut
            Driver dr = Gdal.GetDriverByName("GTiff");
            Dataset dsOut = dr.Create(filepath, newW, newH, dsIn.RasterCount,
                dsIn.GetRasterBand(1).DataType, null);
            //步骤三：逐像素、波段遍历dsOut，计算当前输出图像i、j位置像素所对应的输入图像的位置
            double dx = -0.5 * newW * Math.Cos(theta) - 0.5 * newH * Math.Sin(theta) + 0.5 * w;
            double dy = 0.5 * newW * Math.Sin(theta) - 0.5 * newH * Math.Cos(theta) + 0.5 * h;
            int x0, y0;
            byte[] bufferIn = new byte[w * h];
            byte[] bufferOut = new byte[newW * newH];
            Band bandIn = null, bandOut = null;
            Params.m_Form1.toolStripProgressBar1.Value = 0;
            for (int k = 1; k <= dsOut.RasterCount; k++) 
             {
                bandIn = dsIn.GetRasterBand(k);
                bandIn.ReadRaster(0, 0, w, h, bufferIn, w, h, 0, 0);
                for (int i = 0; i < newH; i++) {
                    
                    for (int j = 0; j < newW; j++) {
                        //计算x0，y0
                        x0 = (int)(j * Math.Cos(theta) + i * Math.Sin(theta) + dx);
                        y0 = (int)(i * Math.Cos(theta) - j * Math.Sin(theta) + dy);
                        //步骤四：判断x0,y0是否超出原图范围
                        if (x0 < 0 || y0 < 0 || x0 >= w || y0 >= h) 
                        {
                            bufferOut[i * newW + j] = background;
                        } 
                        else 
                        {
                            bufferOut[i * newW + j] = bufferIn[y0 * w + x0];
                            
                        }
                    }
                }
                bandOut = dsOut.GetRasterBand(k);
                bandOut.WriteRaster(0, 0, newW, newH, bufferOut, newW, newH, 0, 0);
               
                //更新进度条
                //Params.m_Form1.toolStripProgressBar1.Value=(int)((1.0 / dsOut.RasterCount) * (k - 1 + (i + 1.0) / newH) * 100);
                Params.m_Form1.toolStripProgressBar1.Value =
                   (int)(1.0 / dsOut.RasterCount * k * 100);
            }
            bandIn.FlushCache();
            bandIn.Dispose();
            bandOut.FlushCache();
            bandOut.Dispose();
            dsOut.FlushCache();
            dsOut.Dispose();



        }

        
        public void imgClip(Dataset dsIn,int xfrom,int yfrom,int xto,int yto,int[] bandlist,string filepath) 
            {

            //步骤1：根据裁剪的空间范围、选择的波段列表，创建一个空白的输出图像Dataset dsOut
            int w = xto - xfrom;    
            int h = yto - yfrom;    
            Driver dr = Gdal.GetDriverByName("GTiff");
            Dataset dsOut = dr.Create(filepath,w, h, bandlist.Length, dsIn.GetRasterBand(1).DataType,null);
            //步骤2：根据选择的空间范围和波段列表
            //从输入图像dsIn中读取数据到缓冲区并写出到输出图像dsOut中
            Band bandIn = null,bandOut = null;
            byte[] buffer = new byte[w * h];

            for (int i = 0; i < bandlist.Length; i++) 
                {
                bandIn = dsIn.GetRasterBand(bandlist[i]);
                
                bandIn.ReadRaster(xfrom, yfrom, w, h,
                    buffer, w, h, 0, 0);
                bandOut = dsOut.GetRasterBand(i + 1);
                bandOut.WriteRaster(0, 0, w, h,
                    buffer, w, h, 0, 0);

            }
            //步骤三释放资源
            bandIn.FlushCache();
            bandIn.Dispose();
            bandOut.FlushCache();   
            bandOut.Dispose();
            dsOut.FlushCache();
            dsOut.Dispose();
           



        }

        /// <summary>
        /// 根据输入图像、选择的波段列表以及显示区域范围，返回一张bmp图片
        /// </summary>
        /// <param name="dsIn">输入图像</param>
        /// <param name="bandlist">波段列表</param>
        /// <param name="rect">显示区域范围</param>
        /// <returns>返回resultBMP图片</returns>
        public Bitmap GetBMP(Dataset dsIn, int[] bandlist, Rectangle rect) 
        {
            //2.1 根据图像大小和显示区域大小
            //计算得到输出图片的大小
            //并构造一个空的resultBMP对象

            double ImgRatio = dsIn.RasterXSize * 1.0 / dsIn.RasterYSize;
            
            double BoxRatio = rect.Width * 1.0 / rect.Height;

            int BmpW,BmpH;
            if (BoxRatio >= ImgRatio)
            {
                BmpH= rect.Height;
                BmpW= (int)(rect.Height * ImgRatio);
            } 
            else 
            {
                BmpW= rect.Width;
                BmpH= (int)(rect.Width / ImgRatio);
            }
            Bitmap resultBMP = new Bitmap(BmpW, BmpH,System.Drawing.Imaging.PixelFormat.Format24bppRgb);
            //2.2 从输入图像中读取bandlist指定的波段数据到换冲区
            if(bandlist.Length==3)//彩色图
            {
                Band bandR = dsIn.GetRasterBand(bandlist[0]);
                byte[] bufferR = new byte[BmpW * BmpH];
                bandR.ReadRaster(0, 0, dsIn.RasterXSize, dsIn.RasterYSize,
                    bufferR, BmpW, BmpH, 0, 0);

                Band bandG = dsIn.GetRasterBand(bandlist[1]);
                byte[] bufferG = new byte[BmpW * BmpH];
                bandG.ReadRaster(0, 0, dsIn.RasterXSize, dsIn.RasterYSize,
                    bufferG, BmpW, BmpH, 0, 0);

                Band bandB = dsIn.GetRasterBand(bandlist[2]);
                byte[] bufferB = new byte[BmpW * BmpH];
                bandB.ReadRaster(0, 0, dsIn.RasterXSize, dsIn.RasterYSize,
                    bufferB, BmpW, BmpH, 0, 0);
                //2.3逐像素循环resultBMP,将缓冲区对应的像素位置的DN值，构造成rgb颜色值，
                //并填充到resultBMP像素上去
                for (int i= 0; i < BmpH;i++) {
                    for (int j=0;j<BmpW;j++) {
                        int r = bufferR[i * BmpW + j];
                        int g = bufferG[i * BmpW + j];
                        int b = bufferB[i * BmpW + j];
                        Color rgb = Color.FromArgb(r, g, b);
                        resultBMP.SetPixel(j, i, rgb);

                    }
                }
            } else//灰度图
            {
                Band bandF = dsIn.GetRasterBand(bandlist[0]);
                byte[] bufferF = new byte[BmpW * BmpH];
                bandF.ReadRaster(0, 0, dsIn.RasterXSize, dsIn.RasterYSize,
                    bufferF, BmpW, BmpH, 0, 0);

                for (int i = 0; i < BmpH; i++) {
                    for (int j = 0; j < BmpW; j++) {
                        int f = bufferF[i * BmpW + j];
                        Color rgb = Color.FromArgb(f, f, f);
                        resultBMP.SetPixel(j, i, rgb);

                    }
                }

            }

            return resultBMP;
        }

    }
}
