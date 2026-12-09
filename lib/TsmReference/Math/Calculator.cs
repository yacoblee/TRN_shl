using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TsmReference
{
    public static class Calculator 
    {
        public static double ComputeNormalDistribution(double x, double mean, double stDev, double offset)
        {
            if (stDev == 0)
                return 0;
            return (1.0 / (stDev * Math.Sqrt( 2.0 * Math.PI ))) * Math.Exp( -Math.Pow( (x - (mean - offset)) / stDev, 2.0 ) / 2.0 );
        }

        public static double ComputeNormalDistribution(double x, double mean, double stDev)
        {
            double A = x - mean;
            A /= stDev;
            A *= A;
            A /= 2.0;
            A *= -1;
            A = Math.Exp( A );
            double B = Math.PI * 2.0;
            B = Math.Sqrt( B );
            B *= stDev;
            B = 1.0 / B;

            return A * B;
        }

        public static double ComputeSigmaLevel(double usl, double lsl, double mean, double stDev)
        {
            if (stDev == 0) { return 0; }
            return (Math.Min(usl - mean, mean - lsl))/(stDev);
        }

        public static double ComputeCp(double usl, double lsl, double stDev)
        {
            if (stDev == 0) { return 0; }
            return (usl - lsl) / (6.0 * stDev);
        }

        public static double ComputeCpk(double usl, double lsl, double mean, double stDev)
        {
            return Math.Min( ComputeCpu( usl, mean, stDev ), ComputeCpl( lsl, mean, stDev ) );
        }

        public static double ComputeCpu(double usl, double mean, double stDev)
        {
            if (stDev == 0) { return 0; }
            return (usl - mean) / (3.0 * stDev);
        }

        public static double ComputeCpl(double lsl, double mean, double stDev)
        {
            if (stDev == 0) { return 0; }
            return (mean - lsl) / (3.0 * stDev);
        }

        public static double ComputePWI(double data, double usl, double lsl)
        {
            if (usl == 0 || lsl == 0) { return 0; }
            if (data >= usl) { return 100; }
            if (data <= lsl) { return -100; }
            if (usl == lsl) { return 100; }

            double pwi = -100.0;
            double averageLimit = (usl + lsl) / 2.0;
            double range = (usl - lsl) / 2.0;

            if (data > usl)
            {
                pwi = 100;
            }
            else if (data < lsl)
            {
                pwi = -100;
            }
            else
            {
                pwi = 100.0 * (data - averageLimit) / range;
            }

            return pwi;
        }

        public static double Round(this double num, int digit)
        {
            return Math.Round(num, digit);
        }

        public static float Round(this float num, int digit)
        {
            return (float)Math.Round(num, digit);
        }
    }
}
