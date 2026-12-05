using DoubleDouble;

namespace DoubleDoubleComplex {

    public partial class Complex {

        public static Complex Asinh(Complex z) => MulMinusI(Asin(MulI(z)));

        public static Complex Acosh(Complex z) {
            Complex w = Acos(z);
            return (ddouble.Abs(w.I), ddouble.CopySign(w.R, z.I));
        }

        public static Complex Atanh(Complex z) {
            if (!IsFinite(z)) {
                return NaN;
            }

            ddouble x = ddouble.Abs(z.R), y = z.I;
            if (ILogB(z) >= 500) {
                // At this scale only the leading reciprocal term and the branch angle are significant.
                ddouble scale = ddouble.Max(x, ddouble.Abs(y));
                ddouble u = x / scale, v = y / scale;
                ddouble real = (u / (u * u + v * v)) / scale;
                return (ddouble.CopySign(real, z.R), ddouble.CopySign(ddouble.Ldexp(ddouble.Pi, -1), y));
            }

            ddouble distance = ddouble.Hypot(1d - x, y);
            ddouble ratio = ((4d * x) / distance) / distance;
            ddouble magnitude = ddouble.IsInfinity(ratio)
                ? ddouble.Ldexp(LogMagnitude(1d + x, y) - LogMagnitude(1d - x, y), -1)
                : ddouble.Ldexp(ddouble.Log1p(ratio), -2);
            ddouble angle = ddouble.Atan2(2d * y, (1d - x) * (1d + x) - y * y);
            return (ddouble.CopySign(magnitude, z.R), ddouble.Ldexp(angle, -1));
        }
    }
}
