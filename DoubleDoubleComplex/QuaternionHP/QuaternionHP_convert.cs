using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class QuaternionHP {
        public static implicit operator QuaternionHP((qdouble r, qdouble i, qdouble j, qdouble k) v) =>
            new(v.r, v.i, v.j, v.k);

        public static implicit operator QuaternionHP(qdouble v) => new(v, qdouble.Zero, qdouble.Zero, qdouble.Zero);
        public static implicit operator QuaternionHP(Quaternion v) => new(v.R, v.I, v.J, v.K);
        public static explicit operator Quaternion(QuaternionHP v) => new((ddouble)v.R, (ddouble)v.I, (ddouble)v.J, (ddouble)v.K);
    }
}
