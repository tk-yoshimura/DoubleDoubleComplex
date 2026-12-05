using DoubleDouble;
using System.Numerics;

namespace DoubleDoubleComplex {

    public partial class Quaternion :
        IAdditionOperators<Quaternion, Quaternion, Quaternion>,
        ISubtractionOperators<Quaternion, Quaternion, Quaternion>,
        IMultiplyOperators<Quaternion, Quaternion, Quaternion>,
        IDivisionOperators<Quaternion, Quaternion, Quaternion>,

        IUnaryPlusOperators<Quaternion, Quaternion>,
        IUnaryNegationOperators<Quaternion, Quaternion>,

        IEqualityOperators<Quaternion, Quaternion, bool> {

        public static Quaternion operator +(Quaternion q) {
            return q;
        }

        public static Quaternion operator -(Quaternion q) {
            return new(-q.R, -q.I, -q.J, -q.K);
        }

        public static Quaternion operator +(Quaternion a, Quaternion b) {
            return new(a.R + b.R, a.I + b.I, a.J + b.J, a.K + b.K);
        }

        public static Quaternion operator +(Quaternion a, ddouble b) {
            return new(a.R + b, a.I, a.J, a.K);
        }

        public static Quaternion operator +(Quaternion a, double b) {
            return new(a.R + b, a.I, a.J, a.K);
        }

        public static Quaternion operator +(ddouble a, Quaternion b) {
            return new(a + b.R, b.I, b.J, b.K);
        }

        public static Quaternion operator +(double a, Quaternion b) {
            return new(a + b.R, b.I, b.J, b.K);
        }

        public static Quaternion operator -(Quaternion a, Quaternion b) {
            return new(a.R - b.R, a.I - b.I, a.J - b.J, a.K - b.K);
        }

        public static Quaternion operator -(Quaternion a, ddouble b) {
            return new(a.R - b, a.I, a.J, a.K);
        }

        public static Quaternion operator -(Quaternion a, double b) {
            return new(a.R - b, a.I, a.J, a.K);
        }

        public static Quaternion operator -(ddouble a, Quaternion b) {
            return new(a - b.R, -b.I, -b.J, -b.K);
        }

        public static Quaternion operator -(double a, Quaternion b) {
            return new(a - b.R, -b.I, -b.J, -b.K);
        }

        public static Quaternion operator *(Quaternion a, Quaternion b) {
            return new(
                a.R * b.R - a.I * b.I - a.J * b.J - a.K * b.K,
                a.I * b.R + a.R * b.I - a.K * b.J + a.J * b.K,
                a.J * b.R + a.K * b.I + a.R * b.J - a.I * b.K,
                a.K * b.R - a.J * b.I + a.I * b.J + a.R * b.K
            );
        }

        public static Quaternion operator *(Quaternion a, Complex b) {
            return new(
                a.R * b.R - a.I * b.I,
                a.I * b.R + a.R * b.I,
                a.J * b.R + a.K * b.I,
                a.K * b.R - a.J * b.I
            );
        }

        public static Quaternion operator *(Complex a, Quaternion b) {
            return new(
                a.R * b.R - a.I * b.I,
                a.I * b.R + a.R * b.I,
                a.R * b.J - a.I * b.K,
                a.I * b.J + a.R * b.K
            );
        }

        public static Quaternion operator *(Quaternion a, ddouble b) {
            return new(a.R * b, a.I * b, a.J * b, a.K * b);
        }

        public static Quaternion operator *(Quaternion a, double b) {
            return new(a.R * b, a.I * b, a.J * b, a.K * b);
        }

        public static Quaternion operator *(ddouble a, Quaternion b) {
            return new(a * b.R, a * b.I, a * b.J, a * b.K);
        }

        public static Quaternion operator *(double a, Quaternion b) {
            return new(a * b.R, a * b.I, a * b.J, a * b.K);
        }

        public static Quaternion operator /(Quaternion a, Quaternion b) {
            if (IsRealDivisor(b)) {
                return a / b.R;
            }

            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(Quaternion.ILogB(a), Quaternion.ILogB(b));
            if (divisorShift != 0) {
                b = Quaternion.Ldexp(b, divisorShift);
            }

            ddouble s = 1d / b.SquareNorm;
            Quaternion quotient = Divide(divisorShift);
            if (dividendShift != divisorShift && !IsFinite(quotient)) {
                // Retry with extra headroom only when the joint scaling could not keep the quotient finite.
                quotient = Ldexp(Divide(dividendShift), divisorShift - dividendShift);
            }

            return quotient;

            Quaternion Divide(int shift) {
                Quaternion numerator = shift == 0 ? a : Quaternion.Ldexp(a, shift);

                return new(
                    (numerator.R * b.R + numerator.I * b.I + numerator.J * b.J + numerator.K * b.K) * s,
                    (numerator.I * b.R - numerator.R * b.I + numerator.K * b.J - numerator.J * b.K) * s,
                    (numerator.J * b.R - numerator.K * b.I - numerator.R * b.J + numerator.I * b.K) * s,
                    (numerator.K * b.R + numerator.J * b.I - numerator.I * b.J - numerator.R * b.K) * s
                );
            }
        }

        public static Quaternion operator /(ddouble a, Quaternion b) {
            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(ddouble.ILogB(a), Quaternion.ILogB(b), scalarDividend: true);
            if (dividendShift != 0 || divisorShift != 0) {
                (a, b) = (ddouble.Ldexp(a, dividendShift), Quaternion.Ldexp(b, divisorShift));
            }

            ddouble s = a / b.SquareNorm;

            Quaternion quotient = new(b.R * s, -b.I * s, -b.J * s, -b.K * s);

            int resultShift = divisorShift - dividendShift;
            return resultShift == 0 ? quotient : Ldexp(quotient, resultShift);
        }

        public static Quaternion operator /(double a, Quaternion b) {
            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(double.ILogB(a), Quaternion.ILogB(b), scalarDividend: true);
            if (dividendShift != 0 || divisorShift != 0) {
                (a, b) = (double.ScaleB(a, dividendShift), Quaternion.Ldexp(b, divisorShift));
            }

            ddouble s = a / b.SquareNorm;

            Quaternion quotient = new(b.R * s, -b.I * s, -b.J * s, -b.K * s);

            int resultShift = divisorShift - dividendShift;
            return resultShift == 0 ? quotient : Ldexp(quotient, resultShift);
        }

        public static Quaternion operator /(Quaternion a, ddouble b) {
            return (a.R / b, a.I / b, a.J / b, a.K / b);
        }

        public static Quaternion operator /(Quaternion a, double b) {
            return (a.R / b, a.I / b, a.J / b, a.K / b);
        }

        public static Quaternion operator /(Quaternion a, Complex b) {
            if (Complex.IsRealDivisor(b)) {
                return a / b.R;
            }

            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(Quaternion.ILogB(a), Complex.ILogB(b));
            if (divisorShift != 0) {
                b = Complex.Ldexp(b, divisorShift);
            }

            ddouble s = 1d / b.SquareNorm;
            Quaternion quotient = Divide(divisorShift);
            if (dividendShift != divisorShift && !IsFinite(quotient)) {
                // Retry with extra headroom only when the joint scaling could not keep the quotient finite.
                quotient = Ldexp(Divide(dividendShift), divisorShift - dividendShift);
            }

            return quotient;

            Quaternion Divide(int shift) {
                Quaternion numerator = shift == 0 ? a : Quaternion.Ldexp(a, shift);

                return new(
                    (numerator.R * b.R + numerator.I * b.I) * s,
                    (numerator.I * b.R - numerator.R * b.I) * s,
                    (numerator.J * b.R - numerator.K * b.I) * s,
                    (numerator.K * b.R + numerator.J * b.I) * s
                );
            }
        }

        public static Quaternion operator /(Complex a, Quaternion b) {
            if (IsRealDivisor(b)) {
                return a / b.R;
            }

            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(Complex.ILogB(a), Quaternion.ILogB(b));
            if (divisorShift != 0) {
                b = Quaternion.Ldexp(b, divisorShift);
            }

            ddouble s = 1d / b.SquareNorm;
            Quaternion quotient = Divide(divisorShift);
            if (dividendShift != divisorShift && !IsFinite(quotient)) {
                // Retry with extra headroom only when the joint scaling could not keep the quotient finite.
                quotient = Ldexp(Divide(dividendShift), divisorShift - dividendShift);
            }

            return quotient;

            Quaternion Divide(int shift) {
                Complex numerator = shift == 0 ? a : Complex.Ldexp(a, shift);

                return new(
                    (numerator.R * b.R + numerator.I * b.I) * s,
                    (numerator.I * b.R - numerator.R * b.I) * s,
                    (-numerator.R * b.J + numerator.I * b.K) * s,
                    (-numerator.I * b.J - numerator.R * b.K) * s
                );
            }
        }

        internal static bool IsRealDivisor(Quaternion z) =>
            ddouble.IsFinite(z.R) && !ddouble.IsZero(z.R) && ddouble.IsZero(z.I) && ddouble.IsZero(z.J) && ddouble.IsZero(z.K);

        public static Quaternion Inverse(Quaternion q) {
            int exp = 0;
            if (IsFinite(q) && !IsZero(q)) {
                exp = ILogB(q);
                q = Ldexp(q, -exp);
            }

            ddouble s = 1d / q.SquareNorm;

            return Ldexp(new(q.R * s, -q.I * s, -q.J * s, -q.K * s), -exp);
        }
    }
}
