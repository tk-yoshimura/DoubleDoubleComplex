using DoubleDouble;
using System.Numerics;

namespace DoubleDoubleComplex {

    public partial class Complex :
        IAdditionOperators<Complex, Complex, Complex>,
        ISubtractionOperators<Complex, Complex, Complex>,
        IMultiplyOperators<Complex, Complex, Complex>,
        IDivisionOperators<Complex, Complex, Complex>,

        IUnaryPlusOperators<Complex, Complex>,
        IUnaryNegationOperators<Complex, Complex>,

        IEqualityOperators<Complex, Complex, bool> {

        public static Complex operator +(Complex c) {
            return c;
        }

        public static Complex operator -(Complex c) {
            return new(-c.R, -c.I);
        }

        public static Complex operator +(Complex a, Complex b) {
            return new(a.R + b.R, a.I + b.I);
        }

        public static Complex operator +(Complex a, ddouble b) {
            return new(a.R + b, a.I);
        }

        public static Complex operator +(Complex a, double b) {
            return new(a.R + b, a.I);
        }

        public static Complex operator +(ddouble a, Complex b) {
            return new(a + b.R, b.I);
        }

        public static Complex operator +(double a, Complex b) {
            return new(a + b.R, b.I);
        }

        public static Complex operator -(Complex a, Complex b) {
            return new(a.R - b.R, a.I - b.I);
        }

        public static Complex operator -(Complex a, ddouble b) {
            return new(a.R - b, a.I);
        }

        public static Complex operator -(Complex a, double b) {
            return new(a.R - b, a.I);
        }

        public static Complex operator -(ddouble a, Complex b) {
            return new(a - b.R, -b.I);
        }

        public static Complex operator -(double a, Complex b) {
            return new(a - b.R, -b.I);
        }

        public static Complex operator *(Complex a, Complex b) {
            return new(a.R * b.R - a.I * b.I, a.I * b.R + a.R * b.I);
        }

        public static Complex operator *(Complex a, ddouble b) {
            return new(a.R * b, a.I * b);
        }

        public static Complex operator *(Complex a, double b) {
            return new(a.R * b, a.I * b);
        }

        public static Complex operator *(ddouble a, Complex b) {
            return new(a * b.R, a * b.I);
        }

        public static Complex operator *(double a, Complex b) {
            return new(a * b.R, a * b.I);
        }

        public static Complex operator /(Complex a, Complex b) {
            if (IsRealDivisor(b)) {
                return a / b.R;
            }

            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(Complex.ILogB(a), Complex.ILogB(b));
            if (divisorShift != 0) {
                b = Complex.Ldexp(b, divisorShift);
            }

            ddouble s = 1d / b.SquareNorm;
            Complex quotient = Divide(divisorShift);
            if (dividendShift != divisorShift && !IsFinite(quotient)) {
                // Retry with extra headroom only when the joint scaling could not keep the quotient finite.
                quotient = Ldexp(Divide(dividendShift), divisorShift - dividendShift);
            }

            return quotient;

            Complex Divide(int shift) {
                Complex numerator = shift == 0 ? a : Complex.Ldexp(a, shift);

                return new((numerator.R * b.R + numerator.I * b.I) * s, (numerator.I * b.R - numerator.R * b.I) * s);
            }
        }

        public static Complex operator /(ddouble a, Complex b) {
            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(ddouble.ILogB(a), Complex.ILogB(b), scalarDividend: true);
            if (dividendShift != 0 || divisorShift != 0) {
                (a, b) = (ddouble.Ldexp(a, dividendShift), Complex.Ldexp(b, divisorShift));
            }

            ddouble s = a / b.SquareNorm;

            Complex quotient = new(b.R * s, -b.I * s);

            int resultShift = divisorShift - dividendShift;
            return resultShift == 0 ? quotient : Ldexp(quotient, resultShift);
        }

        public static Complex operator /(double a, Complex b) {
            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(double.ILogB(a), Complex.ILogB(b), scalarDividend: true);
            if (dividendShift != 0 || divisorShift != 0) {
                (a, b) = (double.ScaleB(a, dividendShift), Complex.Ldexp(b, divisorShift));
            }

            ddouble s = a / b.SquareNorm;

            Complex quotient = new(b.R * s, -b.I * s);

            int resultShift = divisorShift - dividendShift;
            return resultShift == 0 ? quotient : Ldexp(quotient, resultShift);
        }

        public static Complex operator /(Complex a, ddouble b) {
            return (a.R / b, a.I / b);
        }

        public static Complex operator /(Complex a, double b) {
            return (a.R / b, a.I / b);
        }

        internal static bool IsRealDivisor(Complex z) =>
            ddouble.IsFinite(z.R) && !ddouble.IsZero(z.R) && ddouble.IsZero(z.I);

        public static Complex Inverse(Complex z) {
            int exp = 0;
            if (IsFinite(z) && !IsZero(z)) {
                exp = ILogB(z);
                z = Ldexp(z, -exp);
            }

            ddouble s = 1d / z.SquareNorm;

            return Ldexp(new(z.R * s, -z.I * s), -exp);
        }

        internal static Complex MulI(Complex z) {
            return new(-z.I, z.R);
        }

        internal static Complex MulMinusI(Complex z) {
            return new(z.I, -z.R);
        }
    }
}
