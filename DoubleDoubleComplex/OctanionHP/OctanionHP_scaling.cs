using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class OctanionHP {
        public static OctanionHP Ldexp(OctanionHP o, int n) => n == 0 ? o : new(
            qdouble.Ldexp(o.R, n), qdouble.Ldexp(o.I, n), qdouble.Ldexp(o.J, n), qdouble.Ldexp(o.K, n),
            qdouble.Ldexp(o.W, n), qdouble.Ldexp(o.X, n), qdouble.Ldexp(o.Y, n), qdouble.Ldexp(o.Z, n)
        );

        public static int ILogB(OctanionHP o) => o.Exponent;

        private int Exponent => int.Max(
            int.Max(int.Max(qdouble.ILogB(R), qdouble.ILogB(I)), int.Max(qdouble.ILogB(J), qdouble.ILogB(K))),
            int.Max(int.Max(qdouble.ILogB(W), qdouble.ILogB(X)), int.Max(qdouble.ILogB(Y), qdouble.ILogB(Z)))
        );
    }
}
