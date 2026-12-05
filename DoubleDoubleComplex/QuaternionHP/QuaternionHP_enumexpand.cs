using DoubleDouble;
using System.Collections.Generic;

namespace DoubleDoubleComplex {

    public static class QuaternionHPEnumerableExpand {
        public static QuaternionHP Sum(this IEnumerable<QuaternionHP> source) {
            QuaternionHP acc = QuaternionHP.Zero;

            foreach (QuaternionHP v in source) {
                acc += v;
            }

            return acc;
        }

        public static QuaternionHP Average(this IEnumerable<QuaternionHP> source) {
            QuaternionHP acc = QuaternionHP.Zero;
            int count = 0;

            foreach (QuaternionHP v in source) {
                acc += v;
                count = checked(count + 1);
            }

            return acc / count;
        }

        public static IEnumerable<qdouble> R(this IEnumerable<QuaternionHP> source) {
            foreach (QuaternionHP v in source) {
                yield return v.R;
            }
        }

        public static IEnumerable<qdouble> I(this IEnumerable<QuaternionHP> source) {
            foreach (QuaternionHP v in source) {
                yield return v.I;
            }
        }

        public static IEnumerable<qdouble> J(this IEnumerable<QuaternionHP> source) {
            foreach (QuaternionHP v in source) {
                yield return v.J;
            }
        }

        public static IEnumerable<qdouble> K(this IEnumerable<QuaternionHP> source) {
            foreach (QuaternionHP v in source) {
                yield return v.K;
            }
        }

        public static IEnumerable<qdouble> SquareNorm(this IEnumerable<QuaternionHP> source) {
            foreach (QuaternionHP v in source) {
                yield return v.SquareNorm;
            }
        }

        public static IEnumerable<qdouble> Norm(this IEnumerable<QuaternionHP> source) {
            foreach (QuaternionHP v in source) {
                yield return v.Norm;
            }
        }

        public static IEnumerable<qdouble> Magnitude(this IEnumerable<QuaternionHP> source) {
            foreach (QuaternionHP v in source) {
                yield return v.Magnitude;
            }
        }

        public static IEnumerable<QuaternionHP> Conjugate(this IEnumerable<QuaternionHP> source) {
            foreach (QuaternionHP v in source) {
                yield return v.Conj;
            }
        }

        public static IEnumerable<QuaternionHP> Normal(this IEnumerable<QuaternionHP> source) {
            foreach (QuaternionHP v in source) {
                yield return v.Normal;
            }
        }
    }
}
