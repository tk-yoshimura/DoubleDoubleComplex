using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class ComplexHP {
        public static ComplexHP Sqrt(ComplexHP z) {
            if (qdouble.IsInfinity(z.I)) {
                return new(qdouble.PositiveInfinity, z.I);
            }
            if (IsNaN(z)) {
                return NaN;
            }
            if (qdouble.IsPositiveInfinity(z.R)) {
                return new(z.R, qdouble.CopySign(qdouble.Zero, z.I));
            }
            if (qdouble.IsNegativeInfinity(z.R)) {
                return new(qdouble.Zero, qdouble.CopySign(qdouble.PositiveInfinity, z.I));
            }
            if (IsZero(z)) {
                return new(qdouble.Zero, z.I);
            }

            int exponent = ILogB(z) & ~1;
            ComplexHP scaled = Ldexp(z, -exponent);
            qdouble t = qdouble.Ldexp(qdouble.Sqrt(qdouble.Ldexp(scaled.Norm + qdouble.Abs(scaled.R), -1)), exponent / 2);

            return z.R >= 0d ? new(t, z.I / (2d * t)) : new(qdouble.Abs(z.I) / (2d * t), qdouble.CopySign(t, z.I));
        }

        public static ComplexHP Cbrt(ComplexHP z) => RootN(z, 3);

        public static ComplexHP RootN(ComplexHP z, int n) {
            if (n == 0) {
                return NaN;
            }
            if (n == 1) {
                return z;
            }
            if (n == 2) {
                return Sqrt(z);
            }

            qdouble norm = z.Norm;
            qdouble magnitude = qdouble.IsInfinity(norm) && IsFinite(z)
                ? qdouble.Exp(LogMagnitude(z.R, z.I) / (double)n)
                : qdouble.RootN(norm, n);

            return qdouble.IsZero(z.I)
                ? FromPolarPi(magnitude, RealAxisPhasePi(z) / (double)n)
                : FromPolar(magnitude, z.Phase / (double)n);
        }
    }
}
