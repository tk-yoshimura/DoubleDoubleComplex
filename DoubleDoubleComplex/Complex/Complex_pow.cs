using DoubleDouble;

namespace DoubleDoubleComplex {

    public partial class Complex {

        public static Complex Pow(Complex z, Complex p) {
            if (IsZero(p)) {
                return 1;
            }
            if (IsZero(z)) {
                return Zero;
            }

            return ddouble.IsZero(p.I) ? Pow(z, p.R) : Exp(p * Log(z));
        }

        public static Complex Pow(Complex z, ddouble p) {
            if (!IsFinite(z) || !ddouble.IsFinite(p)) {
                return FromPolarCoordinates(ddouble.Pow(z.Norm, p), z.Phase * p);
            }
            if (p >= (ddouble)long.MinValue && p <= (ddouble)long.MaxValue && ddouble.IsInteger(p)) {
                return Pow(z, (long)p);
            }
            if (ddouble.IsZero(z.I)) {
                ddouble magnitude = ddouble.Pow(ddouble.Abs(z.R), p);
                return ddouble.IsNegative(z.R) ? FromPolarPi(magnitude, RealAxisPhasePi(z) * p) : (magnitude, z.I);
            }

            return Exp(Log(z) * p);
        }

        public static Complex Pow(Complex z, long n) {
            if (n == 0) {
                return One;
            }
            if (n == 1) {
                return z;
            }
            if (!IsFinite(z)) {
                return FromPolarCoordinates(ddouble.Pow(z.Norm, n), z.Phase * n);
            }
            if (ddouble.IsZero(z.I)) {
                ddouble power = ddouble.Pow(z.R, n);
                if (n < 0 && ddouble.IsZero(power)) {
                    ddouble reciprocal = 1d / z.R;
                    power = n == long.MinValue
                        ? ddouble.Pow(reciprocal, long.MaxValue) * reciprocal
                        : ddouble.Pow(reciprocal, -n);
                }

                return (power, z.I);
            }

            ulong exponent = n < 0 ? (ulong)(-(n + 1L)) + 1uL : (ulong)n;
            Complex factor = n < 0 ? Inverse(z) : z, result = One;
            while (exponent > 0) {
                if ((exponent & 1uL) != 0) {
                    result *= factor;
                }
                exponent >>= 1;
                if (exponent > 0) {
                    factor *= factor;
                }
            }

            return IsFinite(result) ? result : Exp(Log(z) * (ddouble)n);
        }

        public static Complex Pow2(Complex z) {
            ddouble phi = z.I * Consts.Pow.Ln2RcpPi;
            ddouble s = ddouble.Pow2(z.R);

            return ScaleExponential(s, z.R * ddouble.Ln2, FromPhasePi(phi));
        }

        public static Complex Pow(ddouble x, Complex z) {
            ddouble logarithm = ddouble.Log(x);
            return ScaleExponential(ddouble.Pow(x, z.R), z.R * logarithm, FromPhase(z.I * logarithm));
        }

        internal static partial class Consts {
            public static class Pow {
                public static readonly ddouble Ln2RcpPi = (+1, -3, 0xE1EE4C7BF4B4DDD9uL, 0x6C10B05CABFDE7BBuL);
            }
        }
    }
}
