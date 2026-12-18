using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class QuaternionHP {
        public static implicit operator QuaternionHP((qdouble r, qdouble i, qdouble j, qdouble k) v) =>
            new(v.r, v.i, v.j, v.k);

        public static implicit operator QuaternionHP(qdouble v) => new(v, qdouble.Zero, qdouble.Zero, qdouble.Zero);
        public static implicit operator QuaternionHP(ddouble v) => (qdouble)v;
        public static implicit operator QuaternionHP(double v) => (qdouble)v;
        public static implicit operator QuaternionHP(int v) => (qdouble)v;
        public static implicit operator QuaternionHP(long v) => (qdouble)(ddouble)v;
        public static implicit operator QuaternionHP(string v) => Parse(v);
        public static implicit operator QuaternionHP(ComplexHP v) => new(v.R, v.I, qdouble.Zero, qdouble.Zero);
        public static implicit operator QuaternionHP(Complex v) => (ComplexHP)v;
        public static implicit operator QuaternionHP(Quaternion v) => new(v.R, v.I, v.J, v.K);
        public static implicit operator QuaternionHP(System.Numerics.Quaternion v) => new(v.W, v.X, v.Y, v.Z);

        public static implicit operator (qdouble r, qdouble i, qdouble j, qdouble k)(QuaternionHP v) => (v.R, v.I, v.J, v.K);
        public static explicit operator Quaternion(QuaternionHP v) => new((ddouble)v.R, (ddouble)v.I, (ddouble)v.J, (ddouble)v.K);
        public static explicit operator System.Numerics.Quaternion(QuaternionHP v) =>
            new((float)(double)v.I, (float)(double)v.J, (float)(double)v.K, (float)(double)v.R);
    }
}
