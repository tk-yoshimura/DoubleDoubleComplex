using DoubleDouble;
using System.Numerics;

namespace DoubleDoubleComplex {

    public partial class Octonion :
        IAdditionOperators<Octonion, Octonion, Octonion>,
        ISubtractionOperators<Octonion, Octonion, Octonion>,
        IMultiplyOperators<Octonion, Octonion, Octonion>,
        IDivisionOperators<Octonion, Octonion, Octonion>,

        IUnaryPlusOperators<Octonion, Octonion>,
        IUnaryNegationOperators<Octonion, Octonion>,

        IEqualityOperators<Octonion, Octonion, bool> {

        public static Octonion operator +(Octonion o) {
            return o;
        }

        public static Octonion operator -(Octonion o) {
            return new(-o.R, -o.I, -o.J, -o.K, -o.W, -o.X, -o.Y, -o.Z);
        }

        public static Octonion operator +(Octonion a, Octonion b) {
            return new(a.R + b.R, a.I + b.I, a.J + b.J, a.K + b.K, a.W + b.W, a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        public static Octonion operator +(Octonion a, ddouble b) {
            return new(a.R + b, a.I, a.J, a.K, a.W, a.X, a.Y, a.Z);
        }

        public static Octonion operator +(Octonion a, double b) {
            return new(a.R + b, a.I, a.J, a.K, a.W, a.X, a.Y, a.Z);
        }

        public static Octonion operator +(Octonion a, Complex b) {
            return new(a.R + b.R, a.I + b.I, a.J, a.K, a.W, a.X, a.Y, a.Z);
        }

        public static Octonion operator +(Octonion a, Quaternion b) {
            return new(a.R + b.R, a.I + b.I, a.J + b.J, a.K + b.K, a.W, a.X, a.Y, a.Z);
        }

        public static Octonion operator +(ddouble a, Octonion b) {
            return new(a + b.R, b.I, b.J, b.K, b.W, b.X, b.Y, b.Z);
        }

        public static Octonion operator +(double a, Octonion b) {
            return new(a + b.R, b.I, b.J, b.K, b.W, b.X, b.Y, b.Z);
        }

        public static Octonion operator +(Complex a, Octonion b) {
            return new(a.R + b.R, a.I + b.I, b.J, b.K, b.W, b.X, b.Y, b.Z);
        }

        public static Octonion operator +(Quaternion a, Octonion b) {
            return new(a.R + b.R, a.I + b.I, a.J + b.J, a.K + b.K, b.W, b.X, b.Y, b.Z);
        }

        public static Octonion operator -(Octonion a, Octonion b) {
            return new(a.R - b.R, a.I - b.I, a.J - b.J, a.K - b.K, a.W - b.W, a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }

        public static Octonion operator -(Octonion a, ddouble b) {
            return new(a.R - b, a.I, a.J, a.K, a.W, a.X, a.Y, a.Z);
        }

        public static Octonion operator -(Octonion a, double b) {
            return new(a.R - b, a.I, a.J, a.K, a.W, a.X, a.Y, a.Z);
        }

        public static Octonion operator -(Octonion a, Complex b) {
            return new(a.R - b.R, a.I - b.I, a.J, a.K, a.W, a.X, a.Y, a.Z);
        }

        public static Octonion operator -(Octonion a, Quaternion b) {
            return new(a.R - b.R, a.I - b.I, a.J - b.J, a.K - b.K, a.W, a.X, a.Y, a.Z);
        }

        public static Octonion operator -(ddouble a, Octonion b) {
            return new(a - b.R, -b.I, -b.J, -b.K, -b.W, -b.X, -b.Y, -b.Z);
        }

        public static Octonion operator -(double a, Octonion b) {
            return new(a - b.R, -b.I, -b.J, -b.K, -b.W, -b.X, -b.Y, -b.Z);
        }

        public static Octonion operator -(Complex a, Octonion b) {
            return new(a.R - b.R, a.I - b.I, -b.J, -b.K, -b.W, -b.X, -b.Y, -b.Z);
        }

        public static Octonion operator -(Quaternion a, Octonion b) {
            return new(a.R - b.R, a.I - b.I, a.J - b.J, a.K - b.K, -b.W, -b.X, -b.Y, -b.Z);
        }

        public static Octonion operator *(Octonion a, Octonion b) {
            ddouble r = a.R * b.R - a.I * b.I - a.J * b.J - a.K * b.K - a.W * b.W - a.X * b.X - a.Y * b.Y - a.Z * b.Z;
            ddouble i = a.R * b.I + a.I * b.R + a.J * b.K - a.K * b.J + a.W * b.X - a.X * b.W - a.Y * b.Z + a.Z * b.Y;
            ddouble j = a.R * b.J - a.I * b.K + a.J * b.R + a.K * b.I + a.W * b.Y + a.X * b.Z - a.Y * b.W - a.Z * b.X;
            ddouble k = a.R * b.K + a.I * b.J - a.J * b.I + a.K * b.R + a.W * b.Z - a.X * b.Y + a.Y * b.X - a.Z * b.W;
            ddouble w = a.R * b.W - a.I * b.X - a.J * b.Y - a.K * b.Z + a.W * b.R + a.X * b.I + a.Y * b.J + a.Z * b.K;
            ddouble x = a.R * b.X + a.I * b.W - a.J * b.Z + a.K * b.Y - a.W * b.I + a.X * b.R - a.Y * b.K + a.Z * b.J;
            ddouble y = a.R * b.Y + a.I * b.Z + a.J * b.W - a.K * b.X - a.W * b.J + a.X * b.K + a.Y * b.R - a.Z * b.I;
            ddouble z = a.R * b.Z - a.I * b.Y + a.J * b.X + a.K * b.W - a.W * b.K - a.X * b.J + a.Y * b.I + a.Z * b.R;

            return new(r, i, j, k, w, x, y, z);
        }

        public static Octonion operator *(Octonion a, ddouble b) {
            ddouble r = a.R * b;
            ddouble i = a.I * b;
            ddouble j = a.J * b;
            ddouble k = a.K * b;
            ddouble w = a.W * b;
            ddouble x = a.X * b;
            ddouble y = a.Y * b;
            ddouble z = a.Z * b;

            return new(r, i, j, k, w, x, y, z);
        }

        public static Octonion operator *(Octonion a, double b) {
            ddouble r = a.R * b;
            ddouble i = a.I * b;
            ddouble j = a.J * b;
            ddouble k = a.K * b;
            ddouble w = a.W * b;
            ddouble x = a.X * b;
            ddouble y = a.Y * b;
            ddouble z = a.Z * b;

            return new(r, i, j, k, w, x, y, z);
        }

        public static Octonion operator *(ddouble a, Octonion b) {
            ddouble r = a * b.R;
            ddouble i = a * b.I;
            ddouble j = a * b.J;
            ddouble k = a * b.K;
            ddouble w = a * b.W;
            ddouble x = a * b.X;
            ddouble y = a * b.Y;
            ddouble z = a * b.Z;

            return new(r, i, j, k, w, x, y, z);
        }

        public static Octonion operator *(double a, Octonion b) {
            ddouble r = a * b.R;
            ddouble i = a * b.I;
            ddouble j = a * b.J;
            ddouble k = a * b.K;
            ddouble w = a * b.W;
            ddouble x = a * b.X;
            ddouble y = a * b.Y;
            ddouble z = a * b.Z;

            return new(r, i, j, k, w, x, y, z);
        }

        public static Octonion operator *(Octonion a, Complex b) {
            ddouble r = a.R * b.R - a.I * b.I;
            ddouble i = a.R * b.I + a.I * b.R;
            ddouble j = a.J * b.R + a.K * b.I;
            ddouble k = -a.J * b.I + a.K * b.R;
            ddouble w = a.W * b.R + a.X * b.I;
            ddouble x = -a.W * b.I + a.X * b.R;
            ddouble y = a.Y * b.R - a.Z * b.I;
            ddouble z = a.Y * b.I + a.Z * b.R;

            return new(r, i, j, k, w, x, y, z);
        }

        public static Octonion operator *(Complex a, Octonion b) {
            ddouble r = a.R * b.R - a.I * b.I;
            ddouble i = a.R * b.I + a.I * b.R;
            ddouble j = a.R * b.J - a.I * b.K;
            ddouble k = a.R * b.K + a.I * b.J;
            ddouble w = a.R * b.W - a.I * b.X;
            ddouble x = a.R * b.X + a.I * b.W;
            ddouble y = a.R * b.Y + a.I * b.Z;
            ddouble z = a.R * b.Z - a.I * b.Y;

            return new(r, i, j, k, w, x, y, z);
        }

        public static Octonion operator *(Octonion a, Quaternion b) {
            ddouble r = a.R * b.R - a.I * b.I - a.J * b.J - a.K * b.K;
            ddouble i = a.R * b.I + a.I * b.R + a.J * b.K - a.K * b.J;
            ddouble j = a.R * b.J - a.I * b.K + a.J * b.R + a.K * b.I;
            ddouble k = a.R * b.K + a.I * b.J - a.J * b.I + a.K * b.R;
            ddouble w = +a.W * b.R + a.X * b.I + a.Y * b.J + a.Z * b.K;
            ddouble x = -a.W * b.I + a.X * b.R - a.Y * b.K + a.Z * b.J;
            ddouble y = -a.W * b.J + a.X * b.K + a.Y * b.R - a.Z * b.I;
            ddouble z = -a.W * b.K - a.X * b.J + a.Y * b.I + a.Z * b.R;

            return new(r, i, j, k, w, x, y, z);
        }

        public static Octonion operator *(Quaternion a, Octonion b) {
            ddouble r = a.R * b.R - a.I * b.I - a.J * b.J - a.K * b.K;
            ddouble i = a.R * b.I + a.I * b.R + a.J * b.K - a.K * b.J;
            ddouble j = a.R * b.J - a.I * b.K + a.J * b.R + a.K * b.I;
            ddouble k = a.R * b.K + a.I * b.J - a.J * b.I + a.K * b.R;
            ddouble w = a.R * b.W - a.I * b.X - a.J * b.Y - a.K * b.Z;
            ddouble x = a.R * b.X + a.I * b.W - a.J * b.Z + a.K * b.Y;
            ddouble y = a.R * b.Y + a.I * b.Z + a.J * b.W - a.K * b.X;
            ddouble z = a.R * b.Z - a.I * b.Y + a.J * b.X + a.K * b.W;

            return new(r, i, j, k, w, x, y, z);
        }

        public static Octonion operator /(Octonion a, Octonion b) {
            if (IsRealDivisor(b)) {
                return a / b.R;
            }

            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(Octonion.ILogB(a), Octonion.ILogB(b));
            if (divisorShift != 0) {
                b = Octonion.Ldexp(b, divisorShift);
            }

            ddouble n = 1d / b.SquareNorm;
            Octonion quotient = Divide(divisorShift);
            if (dividendShift != divisorShift && !IsFinite(quotient)) {
                // Retry with extra headroom only when the joint scaling could not keep the quotient finite.
                quotient = Ldexp(Divide(dividendShift), divisorShift - dividendShift);
            }

            return quotient;

            Octonion Divide(int shift) {
                Octonion numerator = shift == 0 ? a : Octonion.Ldexp(a, shift);

                ddouble r = (+numerator.R * b.R + numerator.I * b.I + numerator.J * b.J + numerator.K * b.K + numerator.W * b.W + numerator.X * b.X + numerator.Y * b.Y + numerator.Z * b.Z) * n;
                ddouble i = (-numerator.R * b.I + numerator.I * b.R - numerator.J * b.K + numerator.K * b.J - numerator.W * b.X + numerator.X * b.W + numerator.Y * b.Z - numerator.Z * b.Y) * n;
                ddouble j = (-numerator.R * b.J + numerator.I * b.K + numerator.J * b.R - numerator.K * b.I - numerator.W * b.Y - numerator.X * b.Z + numerator.Y * b.W + numerator.Z * b.X) * n;
                ddouble k = (-numerator.R * b.K - numerator.I * b.J + numerator.J * b.I + numerator.K * b.R - numerator.W * b.Z + numerator.X * b.Y - numerator.Y * b.X + numerator.Z * b.W) * n;
                ddouble w = (-numerator.R * b.W + numerator.I * b.X + numerator.J * b.Y + numerator.K * b.Z + numerator.W * b.R - numerator.X * b.I - numerator.Y * b.J - numerator.Z * b.K) * n;
                ddouble x = (-numerator.R * b.X - numerator.I * b.W + numerator.J * b.Z - numerator.K * b.Y + numerator.W * b.I + numerator.X * b.R + numerator.Y * b.K - numerator.Z * b.J) * n;
                ddouble y = (-numerator.R * b.Y - numerator.I * b.Z - numerator.J * b.W + numerator.K * b.X + numerator.W * b.J - numerator.X * b.K + numerator.Y * b.R + numerator.Z * b.I) * n;
                ddouble z = (-numerator.R * b.Z + numerator.I * b.Y - numerator.J * b.X - numerator.K * b.W + numerator.W * b.K + numerator.X * b.J - numerator.Y * b.I + numerator.Z * b.R) * n;

                return new(r, i, j, k, w, x, y, z);
            }
        }

        public static Octonion operator /(ddouble a, Octonion b) {
            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(ddouble.ILogB(a), Octonion.ILogB(b), scalarDividend: true);
            if (dividendShift != 0 || divisorShift != 0) {
                (a, b) = (ddouble.Ldexp(a, dividendShift), Octonion.Ldexp(b, divisorShift));
            }

            ddouble n = a / b.SquareNorm;

            ddouble r = +b.R * n;
            ddouble i = -b.I * n;
            ddouble j = -b.J * n;
            ddouble k = -b.K * n;
            ddouble w = -b.W * n;
            ddouble x = -b.X * n;
            ddouble y = -b.Y * n;
            ddouble z = -b.Z * n;

            Octonion quotient = new(r, i, j, k, w, x, y, z);

            int resultShift = divisorShift - dividendShift;
            return resultShift == 0 ? quotient : Ldexp(quotient, resultShift);
        }

        public static Octonion operator /(double a, Octonion b) {
            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(double.ILogB(a), Octonion.ILogB(b), scalarDividend: true);
            if (dividendShift != 0 || divisorShift != 0) {
                (a, b) = (double.ScaleB(a, dividendShift), Octonion.Ldexp(b, divisorShift));
            }

            ddouble n = a / b.SquareNorm;

            ddouble r = +b.R * n;
            ddouble i = -b.I * n;
            ddouble j = -b.J * n;
            ddouble k = -b.K * n;
            ddouble w = -b.W * n;
            ddouble x = -b.X * n;
            ddouble y = -b.Y * n;
            ddouble z = -b.Z * n;

            Octonion quotient = new(r, i, j, k, w, x, y, z);

            int resultShift = divisorShift - dividendShift;
            return resultShift == 0 ? quotient : Ldexp(quotient, resultShift);
        }

        public static Octonion operator /(Octonion a, ddouble b) {
            return (a.R / b, a.I / b, a.J / b, a.K / b, a.W / b, a.X / b, a.Y / b, a.Z / b);
        }

        public static Octonion operator /(Octonion a, double b) {
            return (a.R / b, a.I / b, a.J / b, a.K / b, a.W / b, a.X / b, a.Y / b, a.Z / b);
        }

        public static Octonion operator /(Octonion a, Complex b) {
            if (Complex.IsRealDivisor(b)) {
                return a / b.R;
            }

            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(Octonion.ILogB(a), Complex.ILogB(b));
            if (divisorShift != 0) {
                b = Complex.Ldexp(b, divisorShift);
            }

            ddouble n = 1d / b.SquareNorm;
            Octonion quotient = Divide(divisorShift);
            if (dividendShift != divisorShift && !IsFinite(quotient)) {
                // Retry with extra headroom only when the joint scaling could not keep the quotient finite.
                quotient = Ldexp(Divide(dividendShift), divisorShift - dividendShift);
            }

            return quotient;

            Octonion Divide(int shift) {
                Octonion numerator = shift == 0 ? a : Octonion.Ldexp(a, shift);

                ddouble r = (+numerator.R * b.R + numerator.I * b.I) * n;
                ddouble i = (-numerator.R * b.I + numerator.I * b.R) * n;
                ddouble j = (numerator.J * b.R - numerator.K * b.I) * n;
                ddouble k = (numerator.J * b.I + numerator.K * b.R) * n;
                ddouble w = (numerator.W * b.R - numerator.X * b.I) * n;
                ddouble x = (numerator.W * b.I + numerator.X * b.R) * n;
                ddouble y = (+numerator.Y * b.R + numerator.Z * b.I) * n;
                ddouble z = (-numerator.Y * b.I + numerator.Z * b.R) * n;

                return new(r, i, j, k, w, x, y, z);
            }
        }

        public static Octonion operator /(Complex a, Octonion b) {
            if (IsRealDivisor(b)) {
                return a / b.R;
            }

            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(Complex.ILogB(a), Octonion.ILogB(b));
            if (divisorShift != 0) {
                b = Octonion.Ldexp(b, divisorShift);
            }

            ddouble n = 1d / b.SquareNorm;
            Octonion quotient = Divide(divisorShift);
            if (dividendShift != divisorShift && !IsFinite(quotient)) {
                // Retry with extra headroom only when the joint scaling could not keep the quotient finite.
                quotient = Ldexp(Divide(dividendShift), divisorShift - dividendShift);
            }

            return quotient;

            Octonion Divide(int shift) {
                Complex numerator = shift == 0 ? a : Complex.Ldexp(a, shift);

                ddouble r = (+numerator.R * b.R + numerator.I * b.I) * n;
                ddouble i = (-numerator.R * b.I + numerator.I * b.R) * n;
                ddouble j = (-numerator.R * b.J + numerator.I * b.K) * n;
                ddouble k = (-numerator.R * b.K - numerator.I * b.J) * n;
                ddouble w = (-numerator.R * b.W + numerator.I * b.X) * n;
                ddouble x = (-numerator.R * b.X - numerator.I * b.W) * n;
                ddouble y = (-numerator.R * b.Y - numerator.I * b.Z) * n;
                ddouble z = (-numerator.R * b.Z + numerator.I * b.Y) * n;

                return new(r, i, j, k, w, x, y, z);
            }
        }

        public static Octonion operator /(Octonion a, Quaternion b) {
            if (Quaternion.IsRealDivisor(b)) {
                return a / b.R;
            }

            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(Octonion.ILogB(a), Quaternion.ILogB(b));
            if (divisorShift != 0) {
                b = Quaternion.Ldexp(b, divisorShift);
            }

            ddouble n = 1d / b.SquareNorm;
            Octonion quotient = Divide(divisorShift);
            if (dividendShift != divisorShift && !IsFinite(quotient)) {
                // Retry with extra headroom only when the joint scaling could not keep the quotient finite.
                quotient = Ldexp(Divide(dividendShift), divisorShift - dividendShift);
            }

            return quotient;

            Octonion Divide(int shift) {
                Octonion numerator = shift == 0 ? a : Octonion.Ldexp(a, shift);

                ddouble r = (+numerator.R * b.R + numerator.I * b.I + numerator.J * b.J + numerator.K * b.K) * n;
                ddouble i = (-numerator.R * b.I + numerator.I * b.R - numerator.J * b.K + numerator.K * b.J) * n;
                ddouble j = (-numerator.R * b.J + numerator.I * b.K + numerator.J * b.R - numerator.K * b.I) * n;
                ddouble k = (-numerator.R * b.K - numerator.I * b.J + numerator.J * b.I + numerator.K * b.R) * n;
                ddouble w = (numerator.W * b.R - numerator.X * b.I - numerator.Y * b.J - numerator.Z * b.K) * n;
                ddouble x = (numerator.W * b.I + numerator.X * b.R + numerator.Y * b.K - numerator.Z * b.J) * n;
                ddouble y = (numerator.W * b.J - numerator.X * b.K + numerator.Y * b.R + numerator.Z * b.I) * n;
                ddouble z = (numerator.W * b.K + numerator.X * b.J - numerator.Y * b.I + numerator.Z * b.R) * n;

                return new(r, i, j, k, w, x, y, z);
            }
        }

        public static Octonion operator /(Quaternion a, Octonion b) {
            if (IsRealDivisor(b)) {
                return a / b.R;
            }

            (int dividendShift, int divisorShift) = DivisionScaling.ScaleShifts(Quaternion.ILogB(a), Octonion.ILogB(b));
            if (divisorShift != 0) {
                b = Octonion.Ldexp(b, divisorShift);
            }

            ddouble n = 1d / b.SquareNorm;
            Octonion quotient = Divide(divisorShift);
            if (dividendShift != divisorShift && !IsFinite(quotient)) {
                // Retry with extra headroom only when the joint scaling could not keep the quotient finite.
                quotient = Ldexp(Divide(dividendShift), divisorShift - dividendShift);
            }

            return quotient;

            Octonion Divide(int shift) {
                Quaternion numerator = shift == 0 ? a : Quaternion.Ldexp(a, shift);

                ddouble r = (+numerator.R * b.R + numerator.I * b.I + numerator.J * b.J + numerator.K * b.K) * n;
                ddouble i = (-numerator.R * b.I + numerator.I * b.R - numerator.J * b.K + numerator.K * b.J) * n;
                ddouble j = (-numerator.R * b.J + numerator.I * b.K + numerator.J * b.R - numerator.K * b.I) * n;
                ddouble k = (-numerator.R * b.K - numerator.I * b.J + numerator.J * b.I + numerator.K * b.R) * n;
                ddouble w = (-numerator.R * b.W + numerator.I * b.X + numerator.J * b.Y + numerator.K * b.Z) * n;
                ddouble x = (-numerator.R * b.X - numerator.I * b.W + numerator.J * b.Z - numerator.K * b.Y) * n;
                ddouble y = (-numerator.R * b.Y - numerator.I * b.Z - numerator.J * b.W + numerator.K * b.X) * n;
                ddouble z = (-numerator.R * b.Z + numerator.I * b.Y - numerator.J * b.X - numerator.K * b.W) * n;

                return new(r, i, j, k, w, x, y, z);
            }
        }

        private static bool IsRealDivisor(Octonion z) =>
            ddouble.IsFinite(z.R) && !ddouble.IsZero(z.R) && ddouble.IsZero(z.I) && ddouble.IsZero(z.J) && ddouble.IsZero(z.K) &&
            ddouble.IsZero(z.W) && ddouble.IsZero(z.X) && ddouble.IsZero(z.Y) && ddouble.IsZero(z.Z);

        public static Octonion Inverse(Octonion o) {
            int exp = 0;
            if (IsFinite(o) && !IsZero(o)) {
                exp = ILogB(o);
                o = Ldexp(o, -exp);
            }

            ddouble n = 1d / o.SquareNorm;

            ddouble r = +o.R * n;
            ddouble i = -o.I * n;
            ddouble j = -o.J * n;
            ddouble k = -o.K * n;
            ddouble w = -o.W * n;
            ddouble x = -o.X * n;
            ddouble y = -o.Y * n;
            ddouble z = -o.Z * n;

            return Ldexp(new(r, i, j, k, w, x, y, z), -exp);
        }
    }
}
