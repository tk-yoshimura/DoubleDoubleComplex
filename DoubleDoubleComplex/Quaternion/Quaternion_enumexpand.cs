using DoubleDouble;
using System.Collections.Generic;

namespace DoubleDoubleComplex {

    public static class QuaternionEnumerableExpand {
        public static Quaternion Sum(this IEnumerable<Quaternion> source) {
            Quaternion acc = Quaternion.Zero, carry = Quaternion.Zero;

            foreach (Quaternion v in source) {
                Accumulate(v, ref acc, ref carry);
            }

            return acc;
        }

        public static Quaternion Average(this IEnumerable<Quaternion> source) {
            Quaternion acc = Quaternion.Zero, carry = Quaternion.Zero;
            int count = 0;

            foreach (Quaternion v in source) {
                Accumulate(v, ref acc, ref carry);
                count = checked(count + 1);
            }

            return acc / count;
        }

        private static void Accumulate(Quaternion v, ref Quaternion acc, ref Quaternion carry) {
            Quaternion d = v - carry;
            Quaternion next = acc + d;

            carry = (next - acc) - d;
            acc = next;
        }

        public static IEnumerable<ddouble> R(this IEnumerable<Quaternion> source) {
            foreach (var v in source) {
                yield return v.R;
            }
        }

        public static IEnumerable<ddouble> I(this IEnumerable<Quaternion> source) {
            foreach (var v in source) {
                yield return v.I;
            }
        }

        public static IEnumerable<ddouble> J(this IEnumerable<Quaternion> source) {
            foreach (var v in source) {
                yield return v.J;
            }
        }

        public static IEnumerable<ddouble> K(this IEnumerable<Quaternion> source) {
            foreach (var v in source) {
                yield return v.K;
            }
        }

        public static IEnumerable<ddouble> SquareNorm(this IEnumerable<Quaternion> source) {
            foreach (var v in source) {
                yield return v.SquareNorm;
            }
        }

        public static IEnumerable<ddouble> Norm(this IEnumerable<Quaternion> source) {
            foreach (var v in source) {
                yield return v.Norm;
            }
        }

        public static IEnumerable<ddouble> Magnitude(this IEnumerable<Quaternion> source) {
            foreach (var v in source) {
                yield return v.Magnitude;
            }
        }

        public static IEnumerable<Quaternion> Conjugate(this IEnumerable<Quaternion> source) {
            foreach (var v in source) {
                yield return v.Conj;
            }
        }

        public static IEnumerable<Quaternion> Normal(this IEnumerable<Quaternion> source) {
            foreach (var v in source) {
                yield return v.Normal;
            }
        }
    }
}
