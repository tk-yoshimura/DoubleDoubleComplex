using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class ComplexHP {
        public static ComplexHP Asinh(ComplexHP z) => RotateMinusI(Asin(RotateI(z)));

        public static ComplexHP Acosh(ComplexHP z) {
            ComplexHP w = Acos(z);
            return new(qdouble.Abs(w.I), qdouble.CopySign(w.R, z.I));
        }

        public static ComplexHP Atanh(ComplexHP z) {
            if (!IsFinite(z)) {
                return NaN;
            }

            qdouble x = qdouble.Abs(z.R), y = z.I;
            if (ILogB(z) >= 500) {
                // At this scale only the leading reciprocal term and the branch angle are significant.
                qdouble scale = qdouble.Max(x, qdouble.Abs(y));
                qdouble u = x / scale, v = y / scale;
                qdouble real = (u / (u * u + v * v)) / scale;
                return new(qdouble.CopySign(real, z.R), qdouble.CopySign(qdouble.Ldexp(qdouble.Pi, -1), y));
            }

            qdouble distance = qdouble.Hypot(1d - x, y);
            qdouble ratio = ((4d * x) / distance) / distance;
            qdouble magnitude = qdouble.IsInfinity(ratio)
                ? qdouble.Ldexp(LogMagnitude(1d + x, y) - LogMagnitude(1d - x, y), -1)
                : qdouble.Ldexp(qdouble.Log1p(ratio), -2);
            qdouble angle = qdouble.Atan2(2d * y, (1d - x) * (1d + x) - y * y);

            return new(qdouble.CopySign(magnitude, z.R), qdouble.Ldexp(angle, -1));
        }
    }
}
