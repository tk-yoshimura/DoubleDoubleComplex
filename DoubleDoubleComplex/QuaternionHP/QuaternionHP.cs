using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class QuaternionHP {
        public readonly qdouble R, I, J, K;

        public static QuaternionHP Zero { get; } = qdouble.Zero;

        public qdouble SquareNorm => R * R + I * I + J * J + K * K;

        public qdouble Norm {
            get {
                int exponent = Exponent;
                if (exponent == int.MinValue) {
                    return qdouble.Zero;
                }
                if (exponent == int.MaxValue) {
                    bool hasInfinity = qdouble.IsInfinity(R) || qdouble.IsInfinity(I) || qdouble.IsInfinity(J) || qdouble.IsInfinity(K);
                    return hasInfinity ? qdouble.PositiveInfinity : qdouble.NaN;
                }

                QuaternionHP scaled = Ldexp(this, -exponent);
                return qdouble.Ldexp(qdouble.Sqrt(scaled.SquareNorm), exponent);
            }
        }

        public qdouble Magnitude => Norm;
        public QuaternionHP Conj => Conjugate(this);

        public QuaternionHP Normal {
            get {
                int exponent = Exponent;
                QuaternionHP z = exponent is int.MinValue or int.MaxValue ? this : Ldexp(this, -exponent);
                return z / z.Norm;
            }
        }

        public static QuaternionHP Conjugate(QuaternionHP z) => new(z.R, -z.I, -z.J, -z.K);

        public QuaternionHP(qdouble r, qdouble i, qdouble j, qdouble k) {
            (R, I, J, K) = (r, i, j, k);
        }

        public void Deconstruct(out qdouble r, out qdouble i, out qdouble j, out qdouble k) => (r, i, j, k) = (R, I, J, K);
    }
}
