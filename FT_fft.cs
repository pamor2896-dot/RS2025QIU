using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RSImage20225H {  
    public class FT_fft
    {
        public FT_Complex[] fft(FT_Complex[] sourceData, int countN)
        {
            int r = Convert.ToInt32(Math.Log(countN, 2));//求fft的级数

            //求加权系数W
            FT_Complex[] w = new FT_Complex[countN / 2];
            FT_Complex[] interVar1 = new FT_Complex[countN];
            FT_Complex[] interVar2 = new FT_Complex[countN];

            interVar1 = (FT_Complex[])sourceData.Clone();

            for (int i = 0; i < countN / 2; i++)
            {
                double angle = -i * Math.PI * 2 / countN;
                w[i] = new FT_Complex(Math.Cos(angle), Math.Sin(angle));
            }

            //核心部分
            for (int i = 0; i < r; i++)
            {
                int interval = 1 << i;
                int halfN = 1 << (r - i);
                for (int j = 0; j < interval; j++)
                {
                    int gap = j * halfN;
                    for (int k = 0; k < halfN / 2; k++)
                    {
                        interVar2[k + gap] = interVar1[k + gap] + interVar1[k + gap + halfN / 2];
                        interVar2[k + halfN / 2 + gap] = (interVar1[k + gap] - interVar1[k + gap + halfN / 2]) * w[k * interval];
                    }
                }
                interVar1 = (FT_Complex[])interVar2.Clone();
            }

            for (uint j = 0; j < countN; j++)
            {
                uint rev = 0;
                uint num = j;
                for (int i = 0; i < r; i++)
                {
                    rev <<= 1;
                    rev |= num & 1;
                    num >>= 1;
                }
                interVar2[rev] = interVar1[j];
            }
            return interVar2;
        }

        public FT_Complex[] ifft(FT_Complex[] sourceData, int countN)
        {
            for (int i = 0; i < countN; i++)
            {
                sourceData[i] = sourceData[i].Conjugate();
            }

            FT_Complex[] interVar = new FT_Complex[countN];
            interVar = fft(sourceData, countN);

            for (int i = 0; i < countN; i++)
            {
                interVar[i] = new FT_Complex(interVar[i].Real / countN, -interVar[i].Imaginary / countN);
            }

            return interVar;
        }

        public FT_Complex[] fft2D(byte[] imageData, 
            int imageWidth, int imageHeight, bool inv)
        {
            int bytes = imageWidth * imageHeight;
            byte[] bmpValues = new byte[bytes];
            FT_Complex[] tempCom1 = new FT_Complex[bytes];

            bmpValues = (byte[])imageData.Clone();

            for (int i = 0; i < bytes; i++)
            {
                if (inv == true)
                {
                    if ((i / imageWidth + i % imageWidth) % 2 == 0)
                    {
                        tempCom1[i] = new FT_Complex(bmpValues[i], 0);
                    }
                    else
                    {
                        tempCom1[i] = new FT_Complex(-bmpValues[i], 0);
                    }
                }
                else
                {
                    tempCom1[i] = new FT_Complex(bmpValues[i], 0);
                }
            }

            FT_Complex[] tempCom2 = new FT_Complex[imageWidth];
            FT_Complex[] tempCom3 = new FT_Complex[imageWidth];
            for (int i = 0; i < imageHeight; i++)//水平方向
            {
                for (int j = 0; j < imageWidth; j++)
                {
                    tempCom2[j] = tempCom1[i * imageWidth + j];
                }
                tempCom3 = fft(tempCom2, imageWidth);
                for (int j = 0; j < imageWidth; j++)
                {
                    tempCom1[i * imageWidth + j] = tempCom3[j];
                }
            }

            FT_Complex[] tempCom4 = new FT_Complex[imageHeight];
            FT_Complex[] tempCom5 = new FT_Complex[imageHeight];
            for (int i = 0; i < imageWidth; i++)//垂直方向
            {
                for (int j = 0; j < imageHeight; j++)
                {
                    tempCom4[j] = tempCom1[j * imageWidth + i];
                }
                tempCom5 = fft(tempCom4, imageHeight);
                for (int j = 0; j < imageHeight; j++)
                {
                    tempCom1[j * imageHeight + i] = tempCom5[j];
                }
            }

            return tempCom1;
        }

        public byte[] ifft2D(FT_Complex[] freData, int imageWidth, int imageHeight, bool inv)
        {
            int bytes = imageWidth * imageHeight;
            byte[] bmpValues = new byte[bytes];
            FT_Complex[] tempCom1 = new FT_Complex[bytes];

            tempCom1 = (FT_Complex[])freData.Clone();

            FT_Complex[] tempCom2 = new FT_Complex[imageWidth];
            FT_Complex[] tempCom3 = new FT_Complex[imageWidth];
            for (int i = 0; i < imageHeight; i++)//水平方向
            {
                for (int j = 0; j < imageWidth; j++)
                {
                    tempCom2[j] = tempCom1[i * imageWidth + j];
                }
                tempCom3 = ifft(tempCom2, imageWidth);
                for (int j = 0; j < imageWidth; j++)
                {
                    tempCom1[i * imageWidth + j] = tempCom3[j];
                }
            }

            FT_Complex[] tempCom4 = new FT_Complex[imageHeight];
            FT_Complex[] tempCom5 = new FT_Complex[imageHeight];
            for (int i = 0; i < imageWidth; i++)//垂直方向
            {
                for (int j = 0; j < imageHeight; j++)
                {
                    tempCom4[j] = tempCom1[j * imageWidth + i];
                }
                tempCom5 = ifft(tempCom4, imageHeight);
                for (int j = 0; j < imageHeight; j++)
                {
                    tempCom1[j * imageHeight + i] = tempCom5[j];
                }
            }

            double tempDouble;
            for (int i = 0; i < bytes; i++)
            {
                if (inv == true)
                {
                    if ((i / imageWidth + i % imageWidth) % 2 == 0)
                    {
                        tempDouble = tempCom1[i].Real;
                    }
                    else
                    {
                        tempDouble = -tempCom1[i].Real;
                    }
                }
                else
                {
                    tempDouble = tempCom1[i].Real;
                }

                if (tempDouble > 255)
                {
                    bmpValues[i] = 255;
                }
                else
                {
                    if (tempDouble < 0)
                    {
                        bmpValues[i] = 0;
                    }
                    else
                    {
                        bmpValues[i] = Convert.ToByte(tempDouble);
                    }
                }
            }

            return bmpValues;
        }


        #region 代码有误

        ///// <summary>
        ///// 一维快速傅里叶变换
        ///// </summary>
        ///// <param name="sourceData">待变换的序列</param>
        ///// <param name="countN">序列长度</param>
        ///// <returns>返回变换后的序列</returns>
        //public FT_Complex[] fft(FT_Complex[] sourceData, int countN)
        //{
        //    //fft的级数
        //    int r = Convert.ToInt32(Math.Log(countN, 2));

        //    FT_Complex[] w = new FT_Complex[countN / 2];
        //    FT_Complex[] interVar1 = new FT_Complex[countN];
        //    FT_Complex[] interVar2 = new FT_Complex[countN];

        //    interVar1 = (FT_Complex[])sourceData.Clone();

        //    //求加权系数w
        //    for (int i = 0; i < countN / 2; i++)
        //    {
        //        double angle = -1 * Math.PI * 2 / countN;
        //        w[i] = new FT_Complex(Math.Cos(angle),
        //            Math.Sin(angle));
        //    }

        //    //蝶形运算
        //    for (int i = 0; i < r; i++)
        //    {
        //        int interval = 1 << i;
        //        int halfN = 1 << (r - i);
        //        //对每级的每一组点循环
        //        for (int j = 0; j < interval; j++)
        //        {
        //            int gap = j * halfN;
        //            //对每组的每一点循环
        //            for (int k = 0; k < halfN / 2; k++)
        //            {
        //                //进行蝶形算法
        //                interVar2[k + gap] = interVar1[k + gap] + interVar1[k + gap + halfN / 2];
        //                interVar2[k + halfN / 2 + gap] = (interVar1[k + gap] - interVar1[k + gap + halfN / 2]) * w[k * interval];
        //            }
        //        }
        //        interVar1 = (FT_Complex[])interVar2.Clone();
        //    }

        //    //按位取反
        //    for (uint j = 0; j < countN; j++)
        //    {
        //        uint rev = 0;
        //        uint num = j;
        //        //重新排序
        //        for (int i = 0; i < r; i++)//共移位r次（log2N）
        //        {
        //            rev <<= 1;
        //            rev |= num & 1;//rev左移一位然后加上num的最低位
        //            num >>= 1;//num右移一位，次低位变为最低位
        //        }
        //        interVar2[rev] = interVar1[j];
        //    }
        //    return interVar2;
        //}

        ///// <summary>
        ///// 一维快速傅里叶逆变换
        ///// </summary>
        ///// <param name="sourceData">待变换的序列</param>
        ///// <param name="countN">序列的长度</param>
        ///// <returns>返回变换后的序列</returns>
        //public FT_Complex[] ifft(FT_Complex[] sourceData, int countN)
        //{
        //    //共轭变换
        //    for (int i = 0; i < countN; i++)
        //    {
        //        sourceData[i] = sourceData[i].Conjugate();
        //    }

        //    FT_Complex[] interVal = new FT_Complex[countN];

        //    //调用一维快速傅里叶变换
        //    interVal = fft(sourceData, countN);

        //    //共轭变换，并除以长度
        //    for (int i = 0; i < countN; i++)
        //    {
        //        interVal[i] = new FT_Complex(interVal[i].Real / countN, -interVal[i].Imaginary / countN);
        //    }

        //    return interVal;
        //}

        ///// <summary>
        ///// 二维快速傅里叶变换【注意：图像宽高必须是2的幂次方】
        ///// </summary>
        ///// <param name="imageData">待变换的图像序列</param>
        ///// <param name="imageWidth">图像的宽度</param>
        ///// <param name="imageHeight">图像的高度</param>
        ///// <param name="inv">是否进行坐标位移变换。true：进行；false：不进行</param>
        ///// <returns>返回变换后的频域数据</returns>
        //public FT_Complex[] fft2D(byte[] imageData, int imageWidth, int imageHeight, bool inv)
        //{
        //    int bytes = imageWidth * imageHeight;
        //    byte[] bmpValues = new byte[bytes];
        //    FT_Complex[] tempCom1 = new FT_Complex[bytes];

        //    bmpValues = (byte[])imageData.Clone();

        //    //赋值：把实数变为复数，即虚部为0
        //    for (int i = 0; i < bytes; i++)
        //    {
        //        if (inv == true)
        //        {
        //            //进行频域坐标位移
        //            if ((i / imageWidth + i % imageWidth) % 2 == 0)
        //            {
        //                tempCom1[i] = new FT_Complex(bmpValues[i], 0);
        //            }
        //            else
        //            {
        //                tempCom1[i] = new FT_Complex(-bmpValues[i], 0);
        //            }
        //        }
        //        else
        //        {
        //            //不进行频域坐标位移
        //            tempCom1[i] = new FT_Complex(bmpValues[i], 0);
        //        }
        //    }

        //    //水平方向一维快速傅里叶变换
        //    FT_Complex[] tempCom2 = new FT_Complex[imageWidth];
        //    FT_Complex[] tempCom3 = new FT_Complex[imageWidth];
        //    for (int i = 0; i < imageHeight; i++)
        //    {
        //        //得到水平方向复数序列
        //        for (int j = 0; j < imageWidth; j++)
        //        {
        //            tempCom2[j] =
        //                tempCom1[i * imageWidth + j];
        //        }

        //        //调用一维快速傅里叶变换
        //        tempCom3 = fft(tempCom2, imageWidth);

        //        //把结果赋值回去
        //        for (int j = 0; j < imageWidth; j++)
        //        {
        //            tempCom1[i * imageWidth + j] =
        //                tempCom3[j];
        //        }
        //    }

        //    //垂直方向一维快速傅里叶变换
        //    FT_Complex[] tempCom4 = new FT_Complex[imageHeight];
        //    FT_Complex[] tempCom5 = new FT_Complex[imageHeight];
        //    for (int i = 0; i < imageWidth; i++)
        //    {
        //        //得到垂直方向复数序列
        //        for (int j = 0; j < imageHeight; j++)
        //        {
        //            tempCom4[j] = tempCom1[j * imageWidth + i];
        //        }

        //        //调用一维快速傅里叶变换
        //        tempCom5 = fft(tempCom4, imageHeight);

        //        //把结果赋值回去
        //        for (int j = 0; j < imageHeight; j++)
        //        {
        //            tempCom1[j * imageHeight + i] = tempCom5[j];
        //        }
        //    }

        //    return tempCom1;
        //}

        ///// <summary>
        ///// 二维快速傅里叶逆变换
        ///// </summary>
        ///// <param name="freData">待变换的频域数据</param>
        ///// <param name="imageWidth">图像的宽度</param>
        ///// <param name="imageHeight">图像的高度</param>
        ///// <param name="inv">是否进行坐标位移变换，要与二维快速傅里叶正变换一致。true：进行；false：不进行</param>
        ///// <returns>返回变换后的空间域数据（图像数据）</returns>
        //public byte[] ifft2D(FT_Complex[] freData, int imageWidth, int imageHeight, bool inv)
        //{
        //    int bytes = imageWidth * imageHeight;
        //    byte[] bmpValues = new byte[bytes];
        //    FT_Complex[] tempCom1 = new FT_Complex[bytes];

        //    tempCom1 = (FT_Complex[])freData.Clone();

        //    //水平方向一维快速傅里叶变换
        //    FT_Complex[] tempCom2 = new FT_Complex[imageWidth];
        //    FT_Complex[] tempCom3 = new FT_Complex[imageWidth];
        //    for (int i = 0; i < imageHeight; i++)
        //    {
        //        //得到水平方向复数序列
        //        for (int j = 0; j < imageWidth; j++)
        //        {
        //            tempCom2[j] = tempCom1[i * imageWidth + j];
        //        }

        //        //调用一维快速傅里叶逆变换
        //        tempCom3 = ifft(tempCom2, imageWidth);

        //        //把结果赋值回去
        //        for (int j = 0; j < imageWidth; j++)
        //        {
        //            tempCom1[i * imageWidth + j] = tempCom3[j];
        //        }
        //    }

        //    //垂直方向一维快速傅里叶变换
        //    FT_Complex[] tempCom4 = new FT_Complex[imageHeight];
        //    FT_Complex[] tempCom5 = new FT_Complex[imageHeight];
        //    for (int i = 0; i < imageWidth; i++)
        //    {
        //        //得到垂直方向复数序列
        //        for (int j = 0; j < imageHeight; j++)
        //        {
        //            tempCom4[j] = tempCom1[j * imageWidth + i];
        //        }

        //        //调用一维快速傅里叶逆变换
        //        tempCom5 = ifft(tempCom4, imageHeight);

        //        //把结果赋值回去
        //        for (int j = 0; j < imageHeight; j++)
        //        {
        //            tempCom1[j * imageHeight + i] = tempCom5[j];
        //        }
        //    }

        //    //赋值：把复数转换为实数，只保留复数的实数部分
        //    double tempDouble;
        //    for (int i = 0; i < bytes; i++)
        //    {
        //        if (inv == true)
        //        {
        //            //进行坐标位移
        //            if ((i / imageWidth + i % imageWidth) % 2 == 0)
        //            {
        //                tempDouble = tempCom1[i].Real;
        //            }
        //            else
        //            {
        //                tempDouble = -tempCom1[i].Real;
        //            }
        //        }
        //        else
        //        {
        //            //不进行坐标位移
        //            tempDouble = tempCom1[i].Real;
        //        }

        //        if (tempDouble > 255)
        //        {
        //            bmpValues[i] = 255;
        //        }
        //        else
        //        {
        //            if (tempDouble < 0)
        //            {
        //                bmpValues[i] = 0;
        //            }
        //            else
        //            {
        //                bmpValues[i] = Convert.ToByte(tempDouble);
        //            }
        //        }
        //    }
        //    return bmpValues;
        //}

        #endregion
    }
}
