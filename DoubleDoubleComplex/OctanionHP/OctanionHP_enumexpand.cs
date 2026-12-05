using DoubleDouble;
using System.Collections.Generic;

namespace DoubleDoubleComplex {

    public static class OctanionHPEnumerableExpand {
        public static OctanionHP Sum(this IEnumerable<OctanionHP> source) {
            OctanionHP acc = OctanionHP.Zero;

            foreach (OctanionHP v in source) {
                acc += v;
            }

            return acc;
        }

        public static OctanionHP Average(this IEnumerable<OctanionHP> source) {
            OctanionHP acc = OctanionHP.Zero;
            int count = 0;

            foreach (OctanionHP v in source) {
                acc += v;
                count = checked(count + 1);
            }

            return acc / count;
        }

        public static IEnumerable<qdouble> R(this IEnumerable<OctanionHP> source) {
            foreach (OctanionHP v in source) {
                yield return v.R;
            }
        }

        public static IEnumerable<qdouble> I(this IEnumerable<OctanionHP> source) {
            foreach (OctanionHP v in source) {
                yield return v.I;
            }
        }

        public static IEnumerable<qdouble> J(this IEnumerable<OctanionHP> source) {
            foreach (OctanionHP v in source) {
                yield return v.J;
            }
        }

        public static IEnumerable<qdouble> K(this IEnumerable<OctanionHP> source) {
            foreach (OctanionHP v in source) {
                yield return v.K;
            }
        }

        public static IEnumerable<qdouble> W(this IEnumerable<OctanionHP> source) {
            foreach (OctanionHP v in source) {
                yield return v.W;
            }
        }

        public static IEnumerable<qdouble> X(this IEnumerable<OctanionHP> source) {
            foreach (OctanionHP v in source) {
                yield return v.X;
            }
        }

        public static IEnumerable<qdouble> Y(this IEnumerable<OctanionHP> source) {
            foreach (OctanionHP v in source) {
                yield return v.Y;
            }
        }

        public static IEnumerable<qdouble> Z(this IEnumerable<OctanionHP> source) {
            foreach (OctanionHP v in source) {
                yield return v.Z;
            }
        }

        public static IEnumerable<qdouble> SquareNorm(this IEnumerable<OctanionHP> source) {
            foreach (OctanionHP v in source) {
                yield return v.SquareNorm;
            }
        }

        public static IEnumerable<qdouble> Norm(this IEnumerable<OctanionHP> source) {
            foreach (OctanionHP v in source) {
                yield return v.Norm;
            }
        }

        public static IEnumerable<qdouble> Magnitude(this IEnumerable<OctanionHP> source) {
            foreach (OctanionHP v in source) {
                yield return v.Magnitude;
            }
        }

        public static IEnumerable<OctanionHP> Conjugate(this IEnumerable<OctanionHP> source) {
            foreach (OctanionHP v in source) {
                yield return v.Conj;
            }
        }

        public static IEnumerable<OctanionHP> Normal(this IEnumerable<OctanionHP> source) {
            foreach (OctanionHP v in source) {
                yield return v.Normal;
            }
        }
    }
}
