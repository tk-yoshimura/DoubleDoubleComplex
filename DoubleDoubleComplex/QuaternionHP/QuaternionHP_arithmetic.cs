using DoubleDouble;
using System.Numerics;

namespace DoubleDoubleComplex {
    public sealed partial class QuaternionHP :
        IAdditionOperators<QuaternionHP, QuaternionHP, QuaternionHP>,
        ISubtractionOperators<QuaternionHP, QuaternionHP, QuaternionHP>,
        IMultiplyOperators<QuaternionHP, QuaternionHP, QuaternionHP>,
        IDivisionOperators<QuaternionHP, QuaternionHP, QuaternionHP>,

        IUnaryPlusOperators<QuaternionHP, QuaternionHP>,
        IUnaryNegationOperators<QuaternionHP, QuaternionHP> {

        public static QuaternionHP operator +(QuaternionHP a) => a;
        public static QuaternionHP operator -(QuaternionHP a) => new(-a.R, -a.I, -a.J, -a.K);

        public static QuaternionHP operator +(QuaternionHP a, QuaternionHP b) => new(a.R + b.R, a.I + b.I, a.J + b.J, a.K + b.K);
        public static QuaternionHP operator +(QuaternionHP a, qdouble b) => new(a.R + b, a.I, a.J, a.K);
        public static QuaternionHP operator +(qdouble a, QuaternionHP b) => b + a;

        public static QuaternionHP operator +(QuaternionHP a, ddouble b) => new(a.R + b, a.I, a.J, a.K);
        public static QuaternionHP operator +(ddouble a, QuaternionHP b) => new(a + b.R, b.I, b.J, b.K);
        public static QuaternionHP operator +(QuaternionHP a, double b) => new(a.R + b, a.I, a.J, a.K);
        public static QuaternionHP operator +(double a, QuaternionHP b) => new(a + b.R, b.I, b.J, b.K);

        public static QuaternionHP operator -(QuaternionHP a, QuaternionHP b) => new(a.R - b.R, a.I - b.I, a.J - b.J, a.K - b.K);
        public static QuaternionHP operator -(QuaternionHP a, qdouble b) => new(a.R - b, a.I, a.J, a.K);
        public static QuaternionHP operator -(qdouble a, QuaternionHP b) => new(a - b.R, -b.I, -b.J, -b.K);

        public static QuaternionHP operator -(QuaternionHP a, ddouble b) => new(a.R - b, a.I, a.J, a.K);
        public static QuaternionHP operator -(ddouble a, QuaternionHP b) => new(a - b.R, -b.I, -b.J, -b.K);
        public static QuaternionHP operator -(QuaternionHP a, double b) => new(a.R - b, a.I, a.J, a.K);
        public static QuaternionHP operator -(double a, QuaternionHP b) => new(a - b.R, -b.I, -b.J, -b.K);

        public static QuaternionHP operator *(QuaternionHP a, QuaternionHP b) => new(
            a.R * b.R - a.I * b.I - a.J * b.J - a.K * b.K,
            a.I * b.R + a.R * b.I - a.K * b.J + a.J * b.K,
            a.J * b.R + a.K * b.I + a.R * b.J - a.I * b.K,
            a.K * b.R - a.J * b.I + a.I * b.J + a.R * b.K
        );

        public static QuaternionHP operator *(QuaternionHP a, qdouble b) => new(a.R * b, a.I * b, a.J * b, a.K * b);
        public static QuaternionHP operator *(qdouble a, QuaternionHP b) => b * a;

        public static QuaternionHP operator *(QuaternionHP a, ddouble b) => new(a.R * b, a.I * b, a.J * b, a.K * b);
        public static QuaternionHP operator *(ddouble a, QuaternionHP b) => new(a * b.R, a * b.I, a * b.J, a * b.K);
        public static QuaternionHP operator *(QuaternionHP a, double b) => new(a.R * b, a.I * b, a.J * b, a.K * b);
        public static QuaternionHP operator *(double a, QuaternionHP b) => new(a * b.R, a * b.I, a * b.J, a * b.K);

        public static QuaternionHP operator /(QuaternionHP a, QuaternionHP b) {
            int exponent = b.Exponent;
            if (exponent is not (int.MinValue or int.MaxValue) &&
                qdouble.IsZero(b.I) && qdouble.IsZero(b.J) && qdouble.IsZero(b.K)) {
                return a / b.R;
            }

            (int dividendShift, int divisorShift) = HPDivision.ScaleShifts(a.Exponent, exponent);
            a = Ldexp(a, dividendShift);
            b = Ldexp(b, divisorShift);
            qdouble reciprocal = 1d / b.SquareNorm;
            QuaternionHP quotient = (a * new QuaternionHP(b.R, -b.I, -b.J, -b.K)) * reciprocal;
            return Ldexp(quotient, divisorShift - dividendShift);
        }

        public static QuaternionHP operator /(QuaternionHP a, qdouble b) => new(a.R / b, a.I / b, a.J / b, a.K / b);
        public static QuaternionHP operator /(qdouble a, QuaternionHP b) {
            (int dividendShift, int divisorShift) = HPDivision.ScaleShifts(qdouble.ILogB(a), b.Exponent, scalarDividend: true);
            b = Ldexp(b, divisorShift);
            qdouble scale = qdouble.Ldexp(a, dividendShift) / b.SquareNorm;
            return Ldexp(b.ConjugateTimes(scale), divisorShift - dividendShift);
        }

        public static QuaternionHP operator /(QuaternionHP a, ddouble b) => new(a.R / b, a.I / b, a.J / b, a.K / b);

        public static QuaternionHP operator /(ddouble a, QuaternionHP b) {
            (int dividendShift, int divisorShift) = HPDivision.ScaleShifts(ddouble.ILogB(a), b.Exponent, scalarDividend: true);
            b = Ldexp(b, divisorShift);
            qdouble scale = ddouble.Ldexp(a, dividendShift) / b.SquareNorm;
            return Ldexp(b.ConjugateTimes(scale), divisorShift - dividendShift);
        }

        public static QuaternionHP operator /(QuaternionHP a, double b) => new(a.R / b, a.I / b, a.J / b, a.K / b);

        public static QuaternionHP operator /(double a, QuaternionHP b) {
            (int dividendShift, int divisorShift) = HPDivision.ScaleShifts(double.ILogB(a), b.Exponent, scalarDividend: true);
            b = Ldexp(b, divisorShift);
            qdouble scale = double.ScaleB(a, dividendShift) / b.SquareNorm;
            return Ldexp(b.ConjugateTimes(scale), divisorShift - dividendShift);
        }

        private qdouble SquareNorm => R * R + I * I + J * J + K * K;

        private QuaternionHP ConjugateTimes(qdouble scale) =>
            new(R * scale, -I * scale, -J * scale, -K * scale);
    }
}
