using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class QuaternionHP {
        public readonly qdouble R, I, J, K;

        public QuaternionHP(qdouble r, qdouble i, qdouble j, qdouble k) {
            (R, I, J, K) = (r, i, j, k);
        }

        public void Deconstruct(out qdouble r, out qdouble i, out qdouble j, out qdouble k) => (r, i, j, k) = (R, I, J, K);
    }
}
