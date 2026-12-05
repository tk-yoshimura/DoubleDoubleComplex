using DoubleDouble;

namespace DoubleDoubleComplex {

    public partial class Complex {

        public static Complex Sin(Complex z) =>
            (HyperbolicComponent(ddouble.Sin(z.R), z.I, odd: false), HyperbolicComponent(ddouble.Cos(z.R), z.I, odd: true));

        public static Complex SinPi(Complex z) {
            ddouble y = z.I * ddouble.Pi;
            return (HyperbolicComponent(ddouble.SinPi(z.R), y, odd: false), HyperbolicComponent(ddouble.CosPi(z.R), y, odd: true));
        }

        public static Complex Cos(Complex z) =>
            (HyperbolicComponent(ddouble.Cos(z.R), z.I, odd: false), HyperbolicComponent(-ddouble.Sin(z.R), z.I, odd: true));

        public static Complex CosPi(Complex z) {
            ddouble y = z.I * ddouble.Pi;
            return (HyperbolicComponent(ddouble.CosPi(z.R), y, odd: false), HyperbolicComponent(-ddouble.SinPi(z.R), y, odd: true));
        }

        public static Complex Tan(Complex z) {
            if (ddouble.IsZero(z.I)) {
                return (ddouble.Tan(z.R), z.I);
            }
            if (ddouble.Abs(z.R) <= 0.25d) {
                return TanCore(ddouble.Sin(z.R), ddouble.Cos(z.R), z.I);
            }

            return TanPiCore(z.R * ddouble.RcpPi, z.I);
        }

        public static Complex TanPi(Complex z) => ddouble.IsZero(z.I)
            ? (ddouble.TanPi(z.R), z.I)
            : TanPiCore(z.R, z.I * ddouble.Pi);

        private static ddouble HyperbolicComponent(ddouble direction, ddouble z, bool odd) {
            ddouble magnitude = odd ? ddouble.Sinh(z) : ddouble.Cosh(z);
            if (!ddouble.IsInfinity(magnitude) || !ddouble.IsFinite(z)) {
                return ScaleComponent(magnitude, direction);
            }

            ddouble component = ddouble.Exp(ddouble.Abs(z) - ddouble.Ln2 + ddouble.Log(ddouble.Abs(direction)));
            ddouble sign = ddouble.IsNegative(magnitude) ? -direction : direction;
            return ddouble.CopySign(component, sign);
        }

        private static Complex TanPiCore(ddouble phase, ddouble y) {
            ddouble fraction = phase - ddouble.Round(phase);
            if (ddouble.Abs(fraction) > 0.25d) {
                // Reduce around the pole before evaluation so its small cosine is retained.
                ddouble offset = fraction - ddouble.CopySign(0.5d, fraction);
                return TanCore(ddouble.CosPi(offset), -ddouble.SinPi(offset), y);
            }

            return TanCore(ddouble.SinPi(fraction), ddouble.CosPi(fraction), y);
        }

        private static Complex TanCore(ddouble sin, ddouble cos, ddouble y) {
            ddouble absY = ddouble.Abs(y);
            ddouble exponential = ddouble.Exp(-absY);
            ddouble difference = -ddouble.Expm1(-2d * absY);
            ddouble cosineTerm = 2d * exponential * cos;

            // Use the square root of the factored denominator to avoid cancellation and underflow near a pole.
            ddouble denominator = ddouble.Hypot(difference, cosineTerm);
            ddouble real = ((cosineTerm / denominator) * (2d * exponential * sin)) / denominator;
            ddouble imaginary = ((difference / denominator) * (1d + exponential * exponential)) / denominator;
            return (real, ddouble.CopySign(imaginary, y));
        }
    }
}
