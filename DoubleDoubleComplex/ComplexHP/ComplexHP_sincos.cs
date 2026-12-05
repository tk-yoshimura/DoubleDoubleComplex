using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class ComplexHP {
        public static ComplexHP Sin(ComplexHP z) =>
            new(HyperbolicComponent(qdouble.Sin(z.R), z.I, odd: false), HyperbolicComponent(qdouble.Cos(z.R), z.I, odd: true));

        public static ComplexHP SinPi(ComplexHP z) {
            qdouble y = z.I * qdouble.Pi;
            return new(HyperbolicComponent(qdouble.SinPi(z.R), y, odd: false), HyperbolicComponent(qdouble.CosPi(z.R), y, odd: true));
        }

        public static ComplexHP Cos(ComplexHP z) =>
            new(HyperbolicComponent(qdouble.Cos(z.R), z.I, odd: false), HyperbolicComponent(-qdouble.Sin(z.R), z.I, odd: true));

        public static ComplexHP CosPi(ComplexHP z) {
            qdouble y = z.I * qdouble.Pi;
            return new(HyperbolicComponent(qdouble.CosPi(z.R), y, odd: false), HyperbolicComponent(-qdouble.SinPi(z.R), y, odd: true));
        }

        public static ComplexHP Tan(ComplexHP z) => qdouble.IsZero(z.I)
            ? new(qdouble.Tan(z.R), z.I)
            : TanCore(qdouble.Sin(z.R), qdouble.Cos(z.R), z.I);

        public static ComplexHP TanPi(ComplexHP z) => qdouble.IsZero(z.I)
            ? new(qdouble.TanPi(z.R), z.I)
            : TanCore(qdouble.SinPi(z.R), qdouble.CosPi(z.R), z.I * qdouble.Pi);

        private static qdouble HyperbolicComponent(qdouble direction, qdouble z, bool odd) {
            qdouble magnitude = odd ? qdouble.Sinh(z) : qdouble.Cosh(z);
            if (!qdouble.IsInfinity(magnitude) || !qdouble.IsFinite(z)) {
                return ScaleComponent(magnitude, direction);
            }

            qdouble component = qdouble.Exp(qdouble.Abs(z) - qdouble.Ln2 + qdouble.Log(qdouble.Abs(direction)));
            qdouble sign = qdouble.IsNegative(magnitude) ? -direction : direction;
            return qdouble.CopySign(component, sign);
        }

        private static ComplexHP TanCore(qdouble sin, qdouble cos, qdouble y) {
            qdouble absY = qdouble.Abs(y);
            qdouble exponential = qdouble.Exp(-absY);
            qdouble difference = -qdouble.Expm1(-2d * absY);
            qdouble cosineTerm = 2d * exponential * cos;

            // The squared denominator is (1 - exp(-2|y|))^2 + (2 exp(-|y|) cos(x))^2.
            qdouble denominator = qdouble.Hypot(difference, cosineTerm);
            qdouble real = ((cosineTerm / denominator) * (2d * exponential * sin)) / denominator;
            qdouble imaginary = ((difference / denominator) * (1d + exponential * exponential)) / denominator;
            return new(real, qdouble.CopySign(imaginary, y));
        }
    }
}
