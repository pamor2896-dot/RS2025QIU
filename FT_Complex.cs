using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RSImage20225H 
    {
    public class FT_Complex
    {
        private double real = 0.0;
        private double imaginary = 0.0;

        public double Real
        {
            get
            {
                return real;
            }
            set
            {
                real = value;
            }
        }

        public double Imaginary
        {
            get
            {
                return imaginary;
            }
            set
            {
                imaginary = value;
            }
        }

        public FT_Complex()
        {
        }

        public FT_Complex(double dbreal, double dbimag)
        {
            real = dbreal;
            imaginary = dbimag;
        }

        public FT_Complex(FT_Complex other)
        {
            real = other.real;
            imaginary = other.imaginary;
        }

        public static FT_Complex operator +(FT_Complex comp1, FT_Complex comp2)
        {
            return comp1.Add(comp2);
        }

        public static FT_Complex operator -(FT_Complex comp1, FT_Complex comp2)
        {
            return comp1.Subtract(comp2);
        }

        public static FT_Complex operator *(FT_Complex comp1, FT_Complex comp2)
        {
            return comp1.Multiply(comp2);
        }

        public FT_Complex Add(FT_Complex comp)
        {
            double x = real + comp.real;
            double y = imaginary + comp.imaginary;

            return new FT_Complex(x, y);
        }

        public FT_Complex Subtract(FT_Complex comp)
        {
            double x = real - comp.real;
            double y = imaginary - comp.imaginary;

            return new FT_Complex(x, y);
        }

        public FT_Complex Multiply(FT_Complex comp)
        {
            double x = real * comp.real - imaginary * comp.imaginary;
            double y = real * comp.imaginary + imaginary * comp.real;

            return new FT_Complex(x, y);
        }

        public double Abs()
        {
            double x = Math.Abs(real);
            double y = Math.Abs(imaginary);

            if (real == 0)
            {
                return y;
            }
            if (imaginary == 0)
            {
                return x;
            }

            if (x > y)
            {
                return (x * Math.Sqrt(1 + (y / x) * (y / x)));
            }
            else
            {
                return (y * Math.Sqrt(1 + (x / y) * (x / y)));
            }
        }

        public double Angle()
        {
            if (real == 0 && imaginary == 0)
                return 0;

            if (real == 0)
            {
                if (imaginary > 0)
                    return Math.PI / 2;
                else
                    return -Math.PI / 2;
            }
            else
            {
                if (real > 0)
                    return Math.Atan2(imaginary, real);
                else
                {
                    if (imaginary >= 0)
                        return Math.Atan2(imaginary, real) + Math.PI;
                    else
                        return Math.Atan2(imaginary, real) - Math.PI;
                }
            }
        }

        public FT_Complex Conjugate()
        {
            return new FT_Complex(this.real, -this.imaginary);
        }

        #region
        ////复数的实部
        //private double real = 0.0;
        ////复数的虚部
        //private double imaginary = 0.0;
        ////实部的属性
        //public double Real
        //{
        //    get
        //    {
        //        return real;
        //    }
        //    set
        //    {
        //        real = value;
        //    }
        //}
        ////虚部的属性
        //public double Imaginary
        //{
        //    get
        //    {
        //        return imaginary;
        //    }
        //    set
        //    {
        //        imaginary = value;
        //    }
        //}

        ////构造函数
        //public FT_Complex()
        //{
        //}
        //public FT_Complex(double dbreal, double dbimag)
        //{
        //    real = dbreal;
        //    imaginary = dbimag;
        //}
        //public FT_Complex(FT_Complex other)
        //{
        //    real = other.real;
        //    imaginary = other.imaginary;
        //}

        ////重载+运算符
        //public static FT_Complex operator +(FT_Complex comp1,FT_Complex comp2)
        //{
        //    return comp1.Add(comp2);
        //}
        ////实现复数加法
        //public FT_Complex Add(FT_Complex comp)
        //{
        //    double x = real + comp.real;
        //    double y = imaginary + comp.imaginary;

        //    return new FT_Complex(x, y);
        //}

        ////重载-运算符
        //public static FT_Complex operator -(FT_Complex comp1, FT_Complex comp2)
        //{
        //    return comp1.Subtract(comp2);
        //}
        ////实现复数减法
        //public FT_Complex Subtract(FT_Complex comp)
        //{
        //    double x = real - comp.real;
        //    double y = imaginary - comp.imaginary;

        //    return new FT_Complex(x, y);
        //}

        ////重载*运算符
        //public static FT_Complex operator *(FT_Complex comp1, FT_Complex comp2)
        //{
        //    return comp1.Multiply(comp2);
        //}
        ////实现复数乘法
        //public FT_Complex Multiply(FT_Complex comp)
        //{
        //    double x = real*comp.real - imaginary*comp.imaginary;
        //    double y = real*comp.imaginary + imaginary*comp.real;

        //    return new FT_Complex(x, y);
        //}

        ////求幅度
        //public double Abs()
        //{
        //    //取得实部的绝对值
        //    double x = Math.Abs(real);
        //    //取得虚部的绝对值
        //    double y = Math.Abs(imaginary);

        //    //实部为0
        //    if(real == 0)
        //    {
        //        return y;
        //    }
        //    //虚部为0
        //    if(imaginary == 0)
        //    {
        //        return x;
        //    }

        //    //计算模
        //    if(x>y)
        //    {
        //        return (x * Math.Sqrt(1 + (y / x) * (y / x)));
        //    }
        //    else
        //    {
        //        return (y * Math.Sqrt(1 + (x / y) * (x / y)));
        //    }
        //}

        ////求相位角
        //public double Angle()
        //{
        //    //实部和虚部都为0
        //    if (real == 0 && imaginary == 0)
        //        return 0;

        //    if(real==0)
        //    {
        //        //实部为0
        //        if (imaginary > 0)
        //            return Math.PI / 2;
        //        else
        //            return -Math.PI / 2;
        //    }
        //    else
        //    {
        //        if(real > 0)
        //        {
        //            //实部大于0
        //            return Math.Atan2(imaginary, real);
        //        }
        //        else
        //        {
        //            //实部小于0
        //            if (imaginary >= 0)
        //                return Math.Atan2(imaginary, real) + Math.PI;
        //            else
        //                return Math.Atan2(imaginary, real) - Math.PI;
        //        }
        //    }
        //}

        ////共轭复数
        //public FT_Complex Conjugate()
        //{
        //    return new FT_Complex
        //        (this.real, -this.imaginary);
        //}

        #endregion
    }
}
