using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class OctanionHP {
        public readonly qdouble R, I, J, K, W, X, Y, Z;

        public OctanionHP(qdouble r, qdouble i, qdouble j, qdouble k, qdouble w, qdouble x, qdouble y, qdouble z) {
            (R, I, J, K, W, X, Y, Z) = (r, i, j, k, w, x, y, z);
        }

        public void Deconstruct(out qdouble r, out qdouble i, out qdouble j, out qdouble k, out qdouble w, out qdouble x, out qdouble y, out qdouble z)
            => (r, i, j, k, w, x, y, z) = (R, I, J, K, W, X, Y, Z);
    }
}
