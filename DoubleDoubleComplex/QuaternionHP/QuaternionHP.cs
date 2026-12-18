using DoubleDouble;
using System.Diagnostics;

namespace DoubleDoubleComplex {
    [DebuggerDisplay("{ToString(),nq}")]
    public sealed partial class QuaternionHP {
        public readonly qdouble R, I, J, K;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static QuaternionHP Zero { get; } = qdouble.Zero;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static QuaternionHP NaN { get; } = qdouble.NaN;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static QuaternionHP One { get; } = qdouble.One;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static QuaternionHP IOne { get; } = (0, 1, 0, 0);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static QuaternionHP JOne { get; } = (0, 0, 1, 0);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static QuaternionHP KOne { get; } = (0, 0, 0, 1);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble SquareNorm => R * R + I * I + J * J + K * K;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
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

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public (qdouble x, qdouble y, qdouble z) Vector => (I, J, K);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public QuaternionHP Conj => Conjugate(this);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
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
