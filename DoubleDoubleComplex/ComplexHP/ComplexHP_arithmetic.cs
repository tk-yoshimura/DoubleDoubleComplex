using DoubleDouble;
using System.Numerics;

namespace DoubleDoubleComplex {
    public sealed partial class ComplexHP :
        IAdditionOperators<ComplexHP, ComplexHP, ComplexHP>,
        ISubtractionOperators<ComplexHP, ComplexHP, ComplexHP>,
        IMultiplyOperators<ComplexHP, ComplexHP, ComplexHP>,
        IDivisionOperators<ComplexHP, ComplexHP, ComplexHP>,

        IUnaryPlusOperators<ComplexHP, ComplexHP>,
        IUnaryNegationOperators<ComplexHP, ComplexHP> {

        public static ComplexHP operator +(ComplexHP a) => a;
        public static ComplexHP operator -(ComplexHP a) => new(-a.R, -a.I);

        public static ComplexHP operator +(ComplexHP a, ComplexHP b) => new(a.R + b.R, a.I + b.I);
        public static ComplexHP operator +(ComplexHP a, qdouble b) => new(a.R + b, a.I);
        public static ComplexHP operator +(qdouble a, ComplexHP b) => b + a;

        public static ComplexHP operator +(ComplexHP a, ddouble b) => new(a.R + b, a.I);
        public static ComplexHP operator +(ddouble a, ComplexHP b) => new(a + b.R, b.I);
        public static ComplexHP operator +(ComplexHP a, double b) => new(a.R + b, a.I);
        public static ComplexHP operator +(double a, ComplexHP b) => new(a + b.R, b.I);

        public static ComplexHP operator -(ComplexHP a, ComplexHP b) => new(a.R - b.R, a.I - b.I);
        public static ComplexHP operator -(ComplexHP a, qdouble b) => new(a.R - b, a.I);
        public static ComplexHP operator -(qdouble a, ComplexHP b) => new(a - b.R, -b.I);

        public static ComplexHP operator -(ComplexHP a, ddouble b) => new(a.R - b, a.I);
        public static ComplexHP operator -(ddouble a, ComplexHP b) => new(a - b.R, -b.I);
        public static ComplexHP operator -(ComplexHP a, double b) => new(a.R - b, a.I);
        public static ComplexHP operator -(double a, ComplexHP b) => new(a - b.R, -b.I);

        public static ComplexHP operator *(ComplexHP a, ComplexHP b) =>
            new(a.R * b.R - a.I * b.I, a.I * b.R + a.R * b.I);

        public static ComplexHP operator *(ComplexHP a, qdouble b) => new(a.R * b, a.I * b);
        public static ComplexHP operator *(qdouble a, ComplexHP b) => b * a;

        public static ComplexHP operator *(ComplexHP a, ddouble b) => new(a.R * b, a.I * b);
        public static ComplexHP operator *(ddouble a, ComplexHP b) => new(a * b.R, a * b.I);
        public static ComplexHP operator *(ComplexHP a, double b) => new(a.R * b, a.I * b);
        public static ComplexHP operator *(double a, ComplexHP b) => new(a * b.R, a * b.I);

        public static ComplexHP operator /(ComplexHP a, ComplexHP b) {
            int exponent = b.Exponent;
            if (exponent is not (int.MinValue or int.MaxValue) && qdouble.IsZero(b.I)) {
                return a / b.R;
            }

            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(a.Exponent, exponent);
            a = Ldexp(a, dividendShift);
            b = Ldexp(b, divisorShift);
            qdouble reciprocal = 1d / b.SquareNorm;
            ComplexHP quotient = (a * b.Conj) * reciprocal;
            return Ldexp(quotient, divisorShift - dividendShift);
        }

        public static ComplexHP operator /(ComplexHP a, qdouble b) => new(a.R / b, a.I / b);
        public static ComplexHP operator /(qdouble a, ComplexHP b) {
            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(qdouble.ILogB(a), b.Exponent, scalarDividend: true);
            b = Ldexp(b, divisorShift);
            qdouble scale = qdouble.Ldexp(a, dividendShift) / b.SquareNorm;
            return Ldexp(b.ConjugateTimes(scale), divisorShift - dividendShift);
        }

        public static ComplexHP operator /(ComplexHP a, ddouble b) => new(a.R / b, a.I / b);

        public static ComplexHP operator /(ddouble a, ComplexHP b) {
            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(ddouble.ILogB(a), b.Exponent, scalarDividend: true);
            b = Ldexp(b, divisorShift);
            qdouble scale = ddouble.Ldexp(a, dividendShift) / b.SquareNorm;
            return Ldexp(b.ConjugateTimes(scale), divisorShift - dividendShift);
        }

        public static ComplexHP operator /(ComplexHP a, double b) => new(a.R / b, a.I / b);

        public static ComplexHP operator /(double a, ComplexHP b) {
            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(double.ILogB(a), b.Exponent, scalarDividend: true);
            b = Ldexp(b, divisorShift);
            qdouble scale = double.ScaleB(a, dividendShift) / b.SquareNorm;
            return Ldexp(b.ConjugateTimes(scale), divisorShift - dividendShift);
        }

        public static ComplexHP Inverse(ComplexHP z) => qdouble.One / z;

        private ComplexHP ConjugateTimes(qdouble scale) =>
            new(R * scale, -I * scale);
    }
}
