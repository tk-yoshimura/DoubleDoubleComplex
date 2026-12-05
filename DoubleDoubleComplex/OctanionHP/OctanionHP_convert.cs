using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class OctanionHP {
        public static implicit operator OctanionHP((qdouble r, qdouble i, qdouble j, qdouble k, qdouble w, qdouble x, qdouble y, qdouble z) v) =>
            new(v.r, v.i, v.j, v.k, v.w, v.x, v.y, v.z);

        public static implicit operator OctanionHP(qdouble v) =>
            new(v, qdouble.Zero, qdouble.Zero, qdouble.Zero, qdouble.Zero, qdouble.Zero, qdouble.Zero, qdouble.Zero);

        public static implicit operator OctanionHP(Octonion v) => new(v.R, v.I, v.J, v.K, v.W, v.X, v.Y, v.Z);

        public static explicit operator Octonion(OctanionHP v) =>
            new((ddouble)v.R, (ddouble)v.I, (ddouble)v.J, (ddouble)v.K, (ddouble)v.W, (ddouble)v.X, (ddouble)v.Y, (ddouble)v.Z);
    }
}
