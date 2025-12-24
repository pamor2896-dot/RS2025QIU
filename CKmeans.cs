using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using OSGeo.GDAL;

namespace RSImage20225H
{
    ///<summary>
    ///模块名称：非监督分类
    ///作用：Kmeans算法
    ///作者：胡潭高
    ///编写日期：2009-03-19
    class CKmeans
    {
        private string _strInputPath;
        private string _strOutputPath;
        private int _nClasses;
        private int _maxIteration;
        private double _minChangeThreshold;

        /// <summary>
        /// 参数设置
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public bool SetParams(object[] param)
        {
            if (CheckParams(param) != true)
            {
                return false;
            }
            else
            {
                _strInputPath = param[0].ToString();
                _strOutputPath = param[1].ToString();
                _nClasses = Convert.ToInt16(param[2]);
                _maxIteration = Convert.ToInt16(param[3]);
                _minChangeThreshold = Convert.ToDouble(param[4]) / 100;
            }
            return true;
        }

        /// <summary>
        /// 调用Kmeans
        /// </summary>
        public void Run()
        {
            DoKmeans(_strInputPath, _strOutputPath, _nClasses, _maxIteration, _minChangeThreshold);
        }

        private bool CheckParams(object[] param)
        {
            //对参数进行检查的代码！
            return true;
        }

        /// <summary>
        /// 执行Kmeans
        /// </summary>
        /// <param name="input">原始影像</param>
        /// <param name="output">分类结果影像</param>
        /// <param name="nClasses">分类类别数</param>
        /// <param name="maxIteration">最大迭代次数</param>
        /// <param name="minChangeThreshold">变化阈值</param>
        /// <returns></returns>
        private bool DoKmeans(string input, 
            string output, int nClasses, 
            int maxIteration, 
            double minChangeThreshold)
        {
            //计算时间
            System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            sw.Start();

            //注册Gdal
            Gdal.AllRegister();

            //读取原始影像
            Dataset dsOrigin = Gdal.Open
                (input, Access.GA_ReadOnly);
            int column = dsOrigin.RasterXSize;
            int row = dsOrigin.RasterYSize;
            int bandCount = dsOrigin.RasterCount;
            List<byte[]> readbuf;
            readbuf = new List<byte[]>();
            for (int i = 0; i < bandCount; i++)
            {
                byte[] readbufTemp = new byte[column * row];
                dsOrigin.GetRasterBand(i + 1).ReadRaster(0, 0, column, row, readbufTemp, column, row, 0, 0);
                readbuf.Add(readbufTemp);
            }

            //获取投影
            //string projRefer = dsOrigin.GetProjection();
            double[] transform = new double[6];// 坐标转换参数
            dsOrigin.GetGeoTransform(transform);

            //申请输出影像内存
            byte[] writebuf = new byte
                [column * row];

            //计算均值与方差
            double[] mean = new double[bandCount];
            double[] sdev = new double[bandCount];
            double ds_min, ds_max, ds_mean, 
                ds_stddev;
            for (int i = 0; i < bandCount; i++)
            {
                dsOrigin.GetRasterBand(i + 1).
                    GetStatistics(1, 1, out ds_min, out ds_max, out ds_mean, out ds_stddev);
                mean[i] = ds_mean;
                sdev[i] = ds_stddev;
            }
            double[, ,] nMean = 
                new double[bandCount, nClasses, maxIteration];//记录各个类别的均值
            double[, ,] nSdev = 
                new double[bandCount, nClasses, maxIteration];//记录各个类别的方差

            //确定每个初始别类集群中心位置
            double[, ,] ZCenter = 
                new double[bandCount, nClasses, 
                maxIteration];

            #region 循环迭代
            //迭代maxIteration
            for (int iteration = 0; 
                iteration < maxIteration; 
                iteration++)
            {
                #region 初始类别的中心选择
                if (iteration == 0)
                {
                    //初始集群中心
                    for (int i = 0; i < bandCount; i++)
                    {
                        for (int j = 0; j < nClasses; j++)
                        {
                            if (nClasses != 1)
                                ZCenter[i, j, iteration] = 
                                    (mean[i] + sdev[i] * (2.0 * j / (nClasses - 1) - 1));
                            else
                                ZCenter[i, j, iteration] = 0;
                        }
                    }
                }
                #endregion

                #region 确定集群成员 method 绝对距离
                //double dist_min = 0;//最小距离
                //for (int i = 0; i < column * row; i++)
                //{
                //    double[] dist = new double[nClasses];//存放每个类别的绝对距离
                //    for (int j = 0; j < nClasses; j++)
                //    {
                //        for (int k = 0; k < bandCount; k++)
                //        {
                //            dist[j] = Math.Abs(readbuf[k][i] - ZCenter[k, j, iteration]) + dist[j];
                //        }
                //        if (j == 0)
                //            dist_min = dist[0];
                //        if (dist[j] <= dist_min)
                //        {
                //            dist_min = dist[j];
                //            writebuf[i] = (byte)(j + 1);
                //        }
                //    }
                //}
                #endregion

                #region 确定集群成员 method 欧式距离
                double dist_min = 0;//最小距离
                for (int i = 0; i < column * row; i++)
                {
                    double[] dist = new double[nClasses];//存放每个类别的绝对距离
                    for (int j = 0; j < nClasses; j++)
                    {
                        double distTemp = 0.0;
                        for (int k = 0; k < bandCount; k++)
                        {
                            distTemp = Math.Abs(readbuf[k][i] - ZCenter[k, j, iteration]);
                            dist[j] = distTemp * distTemp + dist[j];
                        }
                        dist[j] = Math.Sqrt(dist[j]);
                        if (j == 0)
                            dist_min = dist[0];
                        if (dist[j] <= dist_min)
                        {
                            dist_min = dist[j];
                            writebuf[i] = (byte)(j + 1);
                        }
                    }
                }
                #endregion

                #region 计算新的集群中心
                if (iteration + 1 < maxIteration)
                {
                    long[,] nCount = new long[bandCount, nClasses]; //记录各个类别的个数
                    double[,] nSum = new double[bandCount, nClasses];//记录各个类别的像元值之和
                    for (int i = 0; i < bandCount; i++)
                    {
                        for (int j = 0; j < nClasses; j++)
                        {
                            for (int k = 0; k < column * row; k++)
                            {
                                if (writebuf[k] == (byte)(j + 1))
                                {
                                    nCount[i, j] = nCount[i, j] + 1;
                                    nSum[i, j] = readbuf[i][k] + nSum[i, j];
                                }
                            }
                        }
                    }
                    for (int i = 0; i < bandCount; i++)
                    {
                        for (int j = 0; j < nClasses; j++)
                        {
                            if (nCount[i, j] != 0)
                                ZCenter[i, j, iteration + 1] = nSum[i, j] / nCount[i, j];
                            else
                                ZCenter[i, j, iteration + 1] = 0;
                        }
                    }
                }
                #endregion

                #region 判断迭代是否结束
                if (iteration != 0)
                {
                    double minChange = 0;
                    double minChangeAbs = 0;
                    for (int j = 0; j < nClasses; j++)
                    {
                        double center1 = 0;
                        double center2 = 0;
                        for (int i = 0; i < bandCount; i++)
                        {
                            center1 = ZCenter[i, j, iteration] + center1;
                            center2 = ZCenter[i, j, iteration - 1] + center2;
                        }
                        if (center1 != 0)
                            minChangeAbs = Math.Abs((center1 - center2) / center1);
                        else
                            minChangeAbs = 0;
                        minChange = minChangeAbs + minChange;
                    }
                    if (minChange < minChangeThreshold)
                    {
                        iteration = maxIteration - 1;
                        break;
                    }
                }
                #endregion
            }
            #endregion

            //输出图像
            Driver driver = Gdal.GetDriverByName("GTiff");
            Dataset dsout = driver.
                Create(output, column, row, 1, 
                DataType.GDT_Byte, null);

            #region 创建颜色表
            OSGeo.GDAL.ColorTable pColorTable = 
                new ColorTable(PaletteInterp.GPI_RGB);
            OSGeo.GDAL.ColorEntry pColorEntry = 
                new ColorEntry();
            //读取颜色表
            for (int i = 0; i < 48; i++)
            {
                pColorEntry.c1 = (short)R[i];
                pColorEntry.c2 = (short)G[i];
                pColorEntry.c3 = (short)B[i];
                pColorEntry.c4 = 0;
                pColorTable.SetColorEntry(i + 1, pColorEntry);
            }
            dsout.GetRasterBand(1).SetColorTable(pColorTable);
            #endregion

            //继承原始影像投影信息
           // dsout.SetProjection(projRefer);
            dsout.SetGeoTransform(transform);

            //int[] bandmap = new int[1];
            //bandmap[0] = 1;
            //dsout.WriteRaster(0, 0, column, row, writebuf, column, row, 1, bandmap, 0, 0, 0);
            dsout.GetRasterBand(1).WriteRaster(0, 0, column, row, writebuf, column, row, 0, 0);
            dsout.FlushCache();

            sw.Stop();
            MessageBox.Show(sw.Elapsed.ToString());
            return true;
        }

        #region 初始化颜色表
        //初始化颜色表
        byte[] R = new byte[48]{
							255,
							0,
							0,
							255,
							0,
							255,
							176,
							46,
							160,
							255,
							127,
							218,
							160,
							127,
							216,
							238,
							205,
							139,
							0,
							0,
							0,
							0,
							0,
							0,
							238,
							205,
							139,
							0,
							0,
							0,
							238,
							205,
							139,
							238,
							205,
							139,
							145,
							125,
							85,
							255,
							255,
							255,
							255,
							238,
							205,
							139,
							238,
							205
						};
        byte[] G = new byte[48]{
							0,
							255,
							0,
							255,
							255,
							0,
							48,
							139,
							32,
							127,
							255,
							112,
							82,
							255,
							191,
							0,
							0,
							0,
							238,
							205,
							139,
							0,
							0,
							0,
							238,
							205,
							139,
							238,
							205,
							139,
							0,
							0,
							0,
							48,
							41,
							28,
							44,
							38,
							26,
							165,
							154,
							133,
							90,
							121,
							104,
							71,
							210,
							181
						};
        byte[] B = new byte[48] {
							0,
							0,
							255,
							0,
							255,
							255,
							96,
							87,
							240,
							80,
							212,
							214,
							45,
							0,
							216,
							0,
							0,
							0,
							0,
							0,
							0,
							238,
							205,
							139,
							0,
							0,
							0,
							238,
							205,
							139,
							238,
							205,
							139,
							167,
							144,
							98,
							238,
							205,
							139,
							0,
							0,
							0,
							0,
							66,
							57,
							38,
							238,
							205
						};
        #endregion
    }
}
