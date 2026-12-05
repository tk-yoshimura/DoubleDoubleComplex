using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class ComplexHP {
        public static ComplexHP Log(ComplexHP z) => new(LogMagnitude(z.R, z.I), z.Phase);

        public static ComplexHP Log2(ComplexHP z) => qdouble.IsZero(z.I)
            ? new(qdouble.Log2(qdouble.Abs(z.R)), z.Phase * qdouble.LbE)
            : Log(z) * qdouble.LbE;

        public static ComplexHP Log10(ComplexHP z) => qdouble.IsZero(z.I)
            ? new(qdouble.Log10(qdouble.Abs(z.R)), z.Phase / qdouble.Log(10d))
            : Log(z, 10d);

        public static ComplexHP Log(ComplexHP z, qdouble b) => Log(z) / qdouble.Log(b);

        public static ComplexHP Log1p(ComplexHP z) {
            if (qdouble.Abs(z.R) <= 0.5d && qdouble.Abs(z.I) <= 0.5d) {
                qdouble real = qdouble.Ldexp(qdouble.Log1p(z.R * (2d + z.R) + z.I * z.I), -1);
                return new(real, qdouble.Atan2(z.I, 1d + z.R));
            }

            ComplexHP shifted = 1d + z;
            return qdouble.IsPositiveInfinity(shifted.R) && qdouble.IsFinite(z.R) ? Log(z) : Log(shifted);
        }

        private static qdouble LogMagnitude(qdouble x, qdouble y) {
            x = qdouble.Abs(x);
            y = qdouble.Abs(y);
            if (x < y) {
                (x, y) = (y, x);
            }
            if (qdouble.IsInfinity(x) || qdouble.IsInfinity(y)) {
                return qdouble.PositiveInfinity;
            }
            if (qdouble.IsZero(y)) {
                return qdouble.Log(x);
            }
            if (x >= 0.5d && x <= 1.25d) {
                // Avoid rounding the magnitude to one before taking the logarithm.
                return qdouble.Ldexp(qdouble.Log1p((x - 1d) * (x + 1d) + y * y), -1);
            }

            qdouble ratio = y / x;
            return qdouble.Log(x) + qdouble.Ldexp(qdouble.Log1p(ratio * ratio), -1);
        }
    }
}
