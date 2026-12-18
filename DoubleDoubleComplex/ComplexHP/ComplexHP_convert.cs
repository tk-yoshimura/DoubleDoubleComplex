using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class ComplexHP {
        public static implicit operator ComplexHP((qdouble r, qdouble i) v) => new(v.r, v.i);
        public static implicit operator ComplexHP(qdouble v) => new(v, qdouble.Zero);
        public static implicit operator ComplexHP(ddouble v) => (qdouble)v;
        public static implicit operator ComplexHP(double v) => (qdouble)v;
        public static implicit operator ComplexHP(int v) => (qdouble)v;
        public static implicit operator ComplexHP(long v) => (qdouble)(ddouble)v;
        public static implicit operator ComplexHP(string v) => Parse(v);
        public static implicit operator ComplexHP(Complex v) => new(v.R, v.I);
        public static implicit operator ComplexHP(System.Numerics.Complex v) => new(v.Real, v.Imaginary);

        public static implicit operator (qdouble r, qdouble i)(ComplexHP v) => (v.R, v.I);
        public static explicit operator Complex(ComplexHP v) => new((ddouble)v.R, (ddouble)v.I);
        public static explicit operator System.Numerics.Complex(ComplexHP v) => new((double)v.R, (double)v.I);
    }
}
