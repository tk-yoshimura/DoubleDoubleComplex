using DoubleDouble;

namespace DoubleDoubleComplex {

    public partial class Complex {

        public static Complex Sqrt(Complex z) {
            if (ddouble.IsInfinity(z.I)) {
                return (ddouble.PositiveInfinity, z.I);
            }
            if (IsNaN(z)) {
                return NaN;
            }
            if (ddouble.IsPositiveInfinity(z.R)) {
                return (z.R, ddouble.CopySign(ddouble.Zero, z.I));
            }
            if (ddouble.IsNegativeInfinity(z.R)) {
                return (ddouble.Zero, ddouble.CopySign(ddouble.PositiveInfinity, z.I));
            }
            if (IsZero(z)) {
                return (ddouble.Zero, z.I);
            }

            int exponent = ILogB(z) & ~1;
            Complex scaled = Ldexp(z, -exponent);
            ddouble t = ddouble.Ldexp(ddouble.Sqrt(ddouble.Ldexp(scaled.Norm + ddouble.Abs(scaled.R), -1)), exponent / 2);

            return z.R >= 0d
                ? (t, z.I / (2d * t))
                : (ddouble.Abs(z.I) / (2d * t), ddouble.CopySign(t, z.I));
        }

        public static Complex Cbrt(Complex z) => RootN(z, 3);

        public static Complex RootN(Complex z, int n) {
            if (n == 0) {
                return NaN;
            }
            if (n == 1) {
                return z;
            }
            if (n == 2) {
                return Sqrt(z);
            }

            ddouble norm = z.Norm;
            ddouble magnitude = IsFinite(z) && (ddouble.IsInfinity(norm) || ddouble.IsSubnormal(norm))
                ? ddouble.Exp(LogMagnitude(z.R, z.I) / n)
                : ddouble.RootN(norm, n);

            return ddouble.IsZero(z.I)
                ? FromPolarPi(magnitude, RealAxisPhasePi(z) / n)
                : FromPolarCoordinates(magnitude, z.Phase / n);
        }
    }
}
