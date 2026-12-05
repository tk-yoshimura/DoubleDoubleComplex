using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class ComplexHP {
        public static ComplexHP Pow2(ComplexHP z) {
            qdouble logMagnitude = z.R * qdouble.Ln2;
            return ScaleExponential(qdouble.Pow2(z.R), logMagnitude, FromPhase(z.I * qdouble.Ln2));
        }

        public static ComplexHP Pow(ComplexHP z, ComplexHP p) {
            if (qdouble.IsZero(p.I)) {
                return Pow(z, p.R);
            }
            if (IsZero(z)) {
                return p.R > 0d ? Zero : NaN;
            }

            return Exp(p * Log(z));
        }

        public static ComplexHP Pow(ComplexHP z, qdouble p) {
            if (qdouble.IsZero(p)) {
                return One;
            }
            if (qdouble.IsInteger(p) && p >= long.MinValue && p <= (ddouble)long.MaxValue &&
                qdouble.TryConvertToChecked(p, out long integer)) {
                return Pow(z, integer);
            }
            if (qdouble.IsZero(z.I)) {
                qdouble magnitude = qdouble.Pow(qdouble.Abs(z.R), p);
                return qdouble.IsNegative(z.R) ? FromPolarPi(magnitude, RealAxisPhasePi(z) * p) : new(magnitude, z.I);
            }

            return Exp(Log(z) * p);
        }

        public static ComplexHP Pow(qdouble x, ComplexHP p) => Pow((ComplexHP)x, p);

        public static ComplexHP Pow(ComplexHP z, long n) {
            if (n == 0) {
                return One;
            }
            if (n == 1) {
                return z;
            }
            if (qdouble.IsZero(z.I)) {
                return new(qdouble.Pow(z.R, n), z.I);
            }

            ulong exponent = n < 0 ? (ulong)(-(n + 1L)) + 1uL : (ulong)n;
            ComplexHP factor = n < 0 ? Inverse(z) : z, result = One;
            while (exponent > 0) {
                if ((exponent & 1uL) != 0) {
                    result *= factor;
                }
                exponent >>= 1;
                if (exponent > 0) {
                    factor *= factor;
                }
            }

            return result;
        }
    }
}
