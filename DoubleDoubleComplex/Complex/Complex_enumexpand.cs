using DoubleDouble;
using System.Collections.Generic;

namespace DoubleDoubleComplex {

    public static class ComplexEnumerableExpand {
        public static Complex Sum(this IEnumerable<Complex> source) {
            Complex acc = Complex.Zero, carry = Complex.Zero;

            foreach (Complex v in source) {
                Accumulate(v, ref acc, ref carry);
            }

            return acc;
        }

        public static Complex Average(this IEnumerable<Complex> source) {
            Complex acc = Complex.Zero, carry = Complex.Zero;
            int count = 0;

            foreach (Complex v in source) {
                Accumulate(v, ref acc, ref carry);
                count = checked(count + 1);
            }

            return acc / count;
        }

        private static void Accumulate(Complex v, ref Complex acc, ref Complex carry) {
            Complex d = v - carry;
            Complex next = acc + d;

            carry = (next - acc) - d;
            acc = next;
        }

        public static IEnumerable<ddouble> R(this IEnumerable<Complex> source) {
            foreach (var v in source) {
                yield return v.R;
            }
        }

        public static IEnumerable<ddouble> I(this IEnumerable<Complex> source) {
            foreach (var v in source) {
                yield return v.I;
            }
        }

        public static IEnumerable<ddouble> SquareNorm(this IEnumerable<Complex> source) {
            foreach (var v in source) {
                yield return v.SquareNorm;
            }
        }

        public static IEnumerable<ddouble> Norm(this IEnumerable<Complex> source) {
            foreach (var v in source) {
                yield return v.Norm;
            }
        }

        public static IEnumerable<ddouble> Magnitude(this IEnumerable<Complex> source) {
            foreach (var v in source) {
                yield return v.Magnitude;
            }
        }

        public static IEnumerable<ddouble> Phase(this IEnumerable<Complex> source) {
            foreach (var v in source) {
                yield return v.Phase;
            }
        }

        public static IEnumerable<Complex> Conjugate(this IEnumerable<Complex> source) {
            foreach (var v in source) {
                yield return v.Conj;
            }
        }

        public static IEnumerable<Complex> Normal(this IEnumerable<Complex> source) {
            foreach (var v in source) {
                yield return v.Normal;
            }
        }
    }
}
