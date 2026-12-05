using DoubleDouble;
using System.Collections.Generic;

namespace DoubleDoubleComplex {

    public static class ComplexHPEnumerableExpand {
        public static ComplexHP Sum(this IEnumerable<ComplexHP> source) {
            ComplexHP acc = ComplexHP.Zero;

            foreach (ComplexHP v in source) {
                acc += v;
            }

            return acc;
        }

        public static ComplexHP Average(this IEnumerable<ComplexHP> source) {
            ComplexHP acc = ComplexHP.Zero;
            int count = 0;

            foreach (ComplexHP v in source) {
                acc += v;
                count = checked(count + 1);
            }

            return acc / count;
        }

        public static IEnumerable<qdouble> R(this IEnumerable<ComplexHP> source) {
            foreach (ComplexHP v in source) {
                yield return v.R;
            }
        }

        public static IEnumerable<qdouble> I(this IEnumerable<ComplexHP> source) {
            foreach (ComplexHP v in source) {
                yield return v.I;
            }
        }

        public static IEnumerable<qdouble> SquareNorm(this IEnumerable<ComplexHP> source) {
            foreach (ComplexHP v in source) {
                yield return v.SquareNorm;
            }
        }

        public static IEnumerable<qdouble> Norm(this IEnumerable<ComplexHP> source) {
            foreach (ComplexHP v in source) {
                yield return v.Norm;
            }
        }

        public static IEnumerable<qdouble> Magnitude(this IEnumerable<ComplexHP> source) {
            foreach (ComplexHP v in source) {
                yield return v.Magnitude;
            }
        }

        public static IEnumerable<qdouble> Phase(this IEnumerable<ComplexHP> source) {
            foreach (ComplexHP v in source) {
                yield return v.Phase;
            }
        }

        public static IEnumerable<ComplexHP> Conjugate(this IEnumerable<ComplexHP> source) {
            foreach (ComplexHP v in source) {
                yield return v.Conj;
            }
        }

        public static IEnumerable<ComplexHP> Normal(this IEnumerable<ComplexHP> source) {
            foreach (ComplexHP v in source) {
                yield return v.Normal;
            }
        }
    }
}
