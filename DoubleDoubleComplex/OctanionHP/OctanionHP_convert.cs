using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class OctanionHP {
        public static implicit operator OctanionHP((qdouble r, qdouble i, qdouble j, qdouble k, qdouble w, qdouble x, qdouble y, qdouble z) v) =>
            new(v.r, v.i, v.j, v.k, v.w, v.x, v.y, v.z);

        public static implicit operator OctanionHP(qdouble v) =>
            new(v, qdouble.Zero, qdouble.Zero, qdouble.Zero, qdouble.Zero, qdouble.Zero, qdouble.Zero, qdouble.Zero);

        public static implicit operator OctanionHP(ddouble v) => (qdouble)v;
        public static implicit operator OctanionHP(double v) => (qdouble)v;
        public static implicit operator OctanionHP(int v) => (qdouble)v;
        public static implicit operator OctanionHP(long v) => (qdouble)(ddouble)v;
        public static implicit operator OctanionHP(string v) => Parse(v);
        public static implicit operator OctanionHP(ComplexHP v) => new(v.R, v.I, qdouble.Zero, qdouble.Zero, qdouble.Zero, qdouble.Zero, qdouble.Zero, qdouble.Zero);
        public static implicit operator OctanionHP(QuaternionHP v) => new(v.R, v.I, v.J, v.K, qdouble.Zero, qdouble.Zero, qdouble.Zero, qdouble.Zero);
        public static implicit operator OctanionHP(Complex v) => (ComplexHP)v;
        public static implicit operator OctanionHP(Quaternion v) => (QuaternionHP)v;
        public static implicit operator OctanionHP(Octonion v) => new(v.R, v.I, v.J, v.K, v.W, v.X, v.Y, v.Z);

        public static implicit operator (qdouble r, qdouble i, qdouble j, qdouble k, qdouble w, qdouble x, qdouble y, qdouble z)(OctanionHP v) =>
            (v.R, v.I, v.J, v.K, v.W, v.X, v.Y, v.Z);

        public static explicit operator Octonion(OctanionHP v) =>
            new((ddouble)v.R, (ddouble)v.I, (ddouble)v.J, (ddouble)v.K, (ddouble)v.W, (ddouble)v.X, (ddouble)v.Y, (ddouble)v.Z);
    }
}
