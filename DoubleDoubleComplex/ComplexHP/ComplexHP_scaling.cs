using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class ComplexHP {
        public static ComplexHP Ldexp(ComplexHP c, int n) =>
            n == 0 ? c : new(qdouble.Ldexp(c.R, n), qdouble.Ldexp(c.I, n));

        public static int ILogB(ComplexHP z) => z.Exponent;

        private int Exponent => int.Max(qdouble.ILogB(R), qdouble.ILogB(I));
    }
}
