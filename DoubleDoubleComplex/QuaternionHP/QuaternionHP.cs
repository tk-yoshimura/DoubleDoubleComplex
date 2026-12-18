using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class QuaternionHP {
        public readonly qdouble R, I, J, K;

        public static QuaternionHP Zero { get; } = qdouble.Zero;
        public static QuaternionHP NaN { get; } = qdouble.NaN;
        public static QuaternionHP One { get; } = qdouble.One;
        public static QuaternionHP IOne { get; } = (0, 1, 0, 0);
        public static QuaternionHP JOne { get; } = (0, 0, 1, 0);
        public static QuaternionHP KOne { get; } = (0, 0, 0, 1);

        public qdouble SquareNorm => R * R + I * I + J * J + K * K;

        public qdouble Norm {
            get {
                int exponent = Exponent;
                if (exponent == int.MinValue) {
                    return qdouble.Zero;
                }
                if (exponent == int.MaxValue) {
                    return IsInfinity(this) ? qdouble.PositiveInfinity : qdouble.NaN;
                }

                QuaternionHP scaled = Ldexp(this, -exponent);
                return qdouble.Ldexp(qdouble.Sqrt(scaled.SquareNorm), exponent);
            }
        }

        public qdouble Magnitude => Norm;
        public (qdouble x, qdouble y, qdouble z) Vector => (I, J, K);
        public QuaternionHP Conj => Conjugate(this);

        public QuaternionHP Normal {
            get {
                int exponent = Exponent;
                QuaternionHP z = exponent is int.MinValue or int.MaxValue ? this : Ldexp(this, -exponent);
                return z / z.Norm;
            }
        }

        public static qdouble Abs(QuaternionHP z) => z.Norm;
        public static QuaternionHP Conjugate(QuaternionHP z) => new(z.R, -z.I, -z.J, -z.K);
        public static QuaternionHP VectorPart(QuaternionHP q) => FromVector(q.Vector);
        public static QuaternionHP RealPart(QuaternionHP q) => q.R;
        public static QuaternionHP FromVector(qdouble x, qdouble y, qdouble z) => new(qdouble.Zero, x, y, z);
        public static QuaternionHP FromVector((qdouble x, qdouble y, qdouble z) v) => FromVector(v.x, v.y, v.z);

        public QuaternionHP(qdouble r, qdouble i, qdouble j, qdouble k) {
            (R, I, J, K) = (r, i, j, k);
        }

        public void Deconstruct(out qdouble r, out qdouble i, out qdouble j, out qdouble k) => (r, i, j, k) = (R, I, J, K);
    }
}
