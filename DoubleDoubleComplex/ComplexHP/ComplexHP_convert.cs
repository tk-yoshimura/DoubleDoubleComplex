using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class ComplexHP {
        public static implicit operator ComplexHP((qdouble r, qdouble i) v) => new(v.r, v.i);
        public static implicit operator ComplexHP(qdouble v) => new(v, qdouble.Zero);
        public static implicit operator ComplexHP(Complex v) => new(v.R, v.I);
        public static explicit operator Complex(ComplexHP v) => new((ddouble)v.R, (ddouble)v.I);
    }
}
