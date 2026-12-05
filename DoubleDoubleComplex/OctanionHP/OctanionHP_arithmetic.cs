using DoubleDouble;
using System.Numerics;

namespace DoubleDoubleComplex {
    public sealed partial class OctanionHP :
        IAdditionOperators<OctanionHP, OctanionHP, OctanionHP>,
        ISubtractionOperators<OctanionHP, OctanionHP, OctanionHP>,
        IMultiplyOperators<OctanionHP, OctanionHP, OctanionHP>,
        IDivisionOperators<OctanionHP, OctanionHP, OctanionHP>,

        IUnaryPlusOperators<OctanionHP, OctanionHP>,
        IUnaryNegationOperators<OctanionHP, OctanionHP> {

        public static OctanionHP operator +(OctanionHP a) => a;
        public static OctanionHP operator -(OctanionHP a) => new(-a.R, -a.I, -a.J, -a.K, -a.W, -a.X, -a.Y, -a.Z);

        public static OctanionHP operator +(OctanionHP a, OctanionHP b) =>
            new(a.R + b.R, a.I + b.I, a.J + b.J, a.K + b.K, a.W + b.W, a.X + b.X, a.Y + b.Y, a.Z + b.Z);

        public static OctanionHP operator +(OctanionHP a, qdouble b) => new(a.R + b, a.I, a.J, a.K, a.W, a.X, a.Y, a.Z);
        public static OctanionHP operator +(qdouble a, OctanionHP b) => b + a;

        public static OctanionHP operator +(OctanionHP a, ddouble b) => new(a.R + b, a.I, a.J, a.K, a.W, a.X, a.Y, a.Z);
        public static OctanionHP operator +(ddouble a, OctanionHP b) => new(a + b.R, b.I, b.J, b.K, b.W, b.X, b.Y, b.Z);
        public static OctanionHP operator +(OctanionHP a, double b) => new(a.R + b, a.I, a.J, a.K, a.W, a.X, a.Y, a.Z);
        public static OctanionHP operator +(double a, OctanionHP b) => new(a + b.R, b.I, b.J, b.K, b.W, b.X, b.Y, b.Z);

        public static OctanionHP operator -(OctanionHP a, OctanionHP b) =>
            new(a.R - b.R, a.I - b.I, a.J - b.J, a.K - b.K, a.W - b.W, a.X - b.X, a.Y - b.Y, a.Z - b.Z);

        public static OctanionHP operator -(OctanionHP a, qdouble b) => new(a.R - b, a.I, a.J, a.K, a.W, a.X, a.Y, a.Z);
        public static OctanionHP operator -(qdouble a, OctanionHP b) => new(a - b.R, -b.I, -b.J, -b.K, -b.W, -b.X, -b.Y, -b.Z);

        public static OctanionHP operator -(OctanionHP a, ddouble b) => new(a.R - b, a.I, a.J, a.K, a.W, a.X, a.Y, a.Z);
        public static OctanionHP operator -(ddouble a, OctanionHP b) => new(a - b.R, -b.I, -b.J, -b.K, -b.W, -b.X, -b.Y, -b.Z);
        public static OctanionHP operator -(OctanionHP a, double b) => new(a.R - b, a.I, a.J, a.K, a.W, a.X, a.Y, a.Z);
        public static OctanionHP operator -(double a, OctanionHP b) => new(a - b.R, -b.I, -b.J, -b.K, -b.W, -b.X, -b.Y, -b.Z);

        public static OctanionHP operator *(OctanionHP a, OctanionHP b) => new(
            a.R * b.R - a.I * b.I - a.J * b.J - a.K * b.K - a.W * b.W - a.X * b.X - a.Y * b.Y - a.Z * b.Z,
            a.R * b.I + a.I * b.R + a.J * b.K - a.K * b.J + a.W * b.X - a.X * b.W - a.Y * b.Z + a.Z * b.Y,
            a.R * b.J - a.I * b.K + a.J * b.R + a.K * b.I + a.W * b.Y + a.X * b.Z - a.Y * b.W - a.Z * b.X,
            a.R * b.K + a.I * b.J - a.J * b.I + a.K * b.R + a.W * b.Z - a.X * b.Y + a.Y * b.X - a.Z * b.W,
            a.R * b.W - a.I * b.X - a.J * b.Y - a.K * b.Z + a.W * b.R + a.X * b.I + a.Y * b.J + a.Z * b.K,
            a.R * b.X + a.I * b.W - a.J * b.Z + a.K * b.Y - a.W * b.I + a.X * b.R - a.Y * b.K + a.Z * b.J,
            a.R * b.Y + a.I * b.Z + a.J * b.W - a.K * b.X - a.W * b.J + a.X * b.K + a.Y * b.R - a.Z * b.I,
            a.R * b.Z - a.I * b.Y + a.J * b.X + a.K * b.W - a.W * b.K - a.X * b.J + a.Y * b.I + a.Z * b.R
        );

        public static OctanionHP operator *(OctanionHP a, qdouble b) =>
            new(a.R * b, a.I * b, a.J * b, a.K * b, a.W * b, a.X * b, a.Y * b, a.Z * b);

        public static OctanionHP operator *(qdouble a, OctanionHP b) => b * a;

        public static OctanionHP operator *(OctanionHP a, ddouble b) =>
            new(a.R * b, a.I * b, a.J * b, a.K * b, a.W * b, a.X * b, a.Y * b, a.Z * b);
        public static OctanionHP operator *(ddouble a, OctanionHP b) =>
            new(a * b.R, a * b.I, a * b.J, a * b.K, a * b.W, a * b.X, a * b.Y, a * b.Z);
        public static OctanionHP operator *(OctanionHP a, double b) =>
            new(a.R * b, a.I * b, a.J * b, a.K * b, a.W * b, a.X * b, a.Y * b, a.Z * b);
        public static OctanionHP operator *(double a, OctanionHP b) =>
            new(a * b.R, a * b.I, a * b.J, a * b.K, a * b.W, a * b.X, a * b.Y, a * b.Z);

        public static OctanionHP operator /(OctanionHP a, OctanionHP b) {
            int exponent = b.Exponent;
            if (exponent is not (int.MinValue or int.MaxValue) &&
                qdouble.IsZero(b.I) && qdouble.IsZero(b.J) && qdouble.IsZero(b.K) && qdouble.IsZero(b.W) &&
                qdouble.IsZero(b.X) && qdouble.IsZero(b.Y) && qdouble.IsZero(b.Z)) {
                return a / b.R;
            }

            (int dividendShift, int divisorShift) = HPDivision.ScaleShifts(a.Exponent, exponent);
            a = Ldexp(a, dividendShift);
            b = Ldexp(b, divisorShift);
            qdouble reciprocal = 1d / b.SquareNorm;
            OctanionHP quotient = (a * new OctanionHP(b.R, -b.I, -b.J, -b.K, -b.W, -b.X, -b.Y, -b.Z)) * reciprocal;
            return Ldexp(quotient, divisorShift - dividendShift);
        }

        public static OctanionHP operator /(OctanionHP a, qdouble b) =>
            new(a.R / b, a.I / b, a.J / b, a.K / b, a.W / b, a.X / b, a.Y / b, a.Z / b);

        public static OctanionHP operator /(qdouble a, OctanionHP b) {
            (int dividendShift, int divisorShift) = HPDivision.ScaleShifts(qdouble.ILogB(a), b.Exponent, scalarDividend: true);
            b = Ldexp(b, divisorShift);
            qdouble scale = qdouble.Ldexp(a, dividendShift) / b.SquareNorm;
            return Ldexp(b.ConjugateTimes(scale), divisorShift - dividendShift);
        }

        public static OctanionHP operator /(OctanionHP a, ddouble b) =>
            new(a.R / b, a.I / b, a.J / b, a.K / b, a.W / b, a.X / b, a.Y / b, a.Z / b);

        public static OctanionHP operator /(ddouble a, OctanionHP b) {
            (int dividendShift, int divisorShift) = HPDivision.ScaleShifts(ddouble.ILogB(a), b.Exponent, scalarDividend: true);
            b = Ldexp(b, divisorShift);
            qdouble scale = ddouble.Ldexp(a, dividendShift) / b.SquareNorm;
            return Ldexp(b.ConjugateTimes(scale), divisorShift - dividendShift);
        }

        public static OctanionHP operator /(OctanionHP a, double b) =>
            new(a.R / b, a.I / b, a.J / b, a.K / b, a.W / b, a.X / b, a.Y / b, a.Z / b);

        public static OctanionHP operator /(double a, OctanionHP b) {
            (int dividendShift, int divisorShift) = HPDivision.ScaleShifts(double.ILogB(a), b.Exponent, scalarDividend: true);
            b = Ldexp(b, divisorShift);
            qdouble scale = double.ScaleB(a, dividendShift) / b.SquareNorm;
            return Ldexp(b.ConjugateTimes(scale), divisorShift - dividendShift);
        }

        private qdouble SquareNorm => R * R + I * I + J * J + K * K + W * W + X * X + Y * Y + Z * Z;

        private OctanionHP ConjugateTimes(qdouble scale) =>
            new(R * scale, -I * scale, -J * scale, -K * scale, -W * scale, -X * scale, -Y * scale, -Z * scale);
    }
}
