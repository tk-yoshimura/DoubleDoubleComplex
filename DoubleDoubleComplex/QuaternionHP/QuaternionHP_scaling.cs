using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class QuaternionHP {
        public static QuaternionHP Ldexp(QuaternionHP q, int n) =>
            n == 0 ? q : new(qdouble.Ldexp(q.R, n), qdouble.Ldexp(q.I, n), qdouble.Ldexp(q.J, n), qdouble.Ldexp(q.K, n));

        public static int ILogB(QuaternionHP q) => q.Exponent;

        private int Exponent => int.Max(
            int.Max(qdouble.ILogB(R), qdouble.ILogB(I)), int.Max(qdouble.ILogB(J), qdouble.ILogB(K))
        );
    }
}
