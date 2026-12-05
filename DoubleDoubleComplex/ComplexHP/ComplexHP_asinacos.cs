using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class ComplexHP {
        public static ComplexHP Asin(ComplexHP z) {
            (qdouble transverse, qdouble imaginary) = InverseCircularParts(z);
            return new(qdouble.Atan2(z.R, transverse), qdouble.CopySign(imaginary, z.I));
        }

        public static ComplexHP Acos(ComplexHP z) {
            (qdouble transverse, qdouble imaginary) = InverseCircularParts(z);
            return new(qdouble.Atan2(transverse, z.R), -qdouble.CopySign(imaginary, z.I));
        }

        public static ComplexHP Atan(ComplexHP z) => RotateMinusI(Atanh(RotateI(z)));

        private static (qdouble transverse, qdouble imaginary) InverseCircularParts(ComplexHP z) {
            qdouble x = qdouble.Abs(z.R), y = qdouble.Abs(z.I);
            if (!IsFinite(z)) {
                return (qdouble.NaN, qdouble.NaN);
            }
            if (ILogB(z) >= 120) {
                return (y, LogMagnitude(x, y) + qdouble.Ln2);
            }
            if (qdouble.IsZero(y) && x <= 1d) {
                return (qdouble.Sqrt((1d - x) * (1d + x)), qdouble.Zero);
            }

            qdouble plus = x + 1d, minus = qdouble.Abs(x - 1d);
            qdouble r = qdouble.Hypot(plus, y), s = qdouble.Hypot(minus, y);
            qdouble a = qdouble.Ldexp(r + s, -1);

            // Rationalize each hypot difference and take its square root before combining them.
            qdouble excess = qdouble.Hypot(y / qdouble.Sqrt(r + plus), y / qdouble.Sqrt(s + minus)) / qdouble.Sqrt2;
            qdouble rootAminusOne = qdouble.Hypot(qdouble.Sqrt(qdouble.Max(x - 1d, qdouble.Zero)), excess);
            qdouble rootAminusX = qdouble.Hypot(qdouble.Sqrt(qdouble.Max(1d - x, qdouble.Zero)), excess);
            qdouble imaginary = qdouble.Log1p(rootAminusOne * (rootAminusOne + qdouble.Sqrt(a + 1d)));
            return (rootAminusX * qdouble.Sqrt(a + x), imaginary);
        }
    }
}
