using DoubleDouble;
using System.Diagnostics;

namespace DoubleDoubleComplex {
    [DebuggerDisplay("{ToString(),nq}")]
    public sealed partial class OctanionHP {
        public readonly qdouble R, I, J, K, W, X, Y, Z;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static OctanionHP Zero { get; } = qdouble.Zero;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static OctanionHP NaN { get; } = qdouble.NaN;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static OctanionHP One { get; } = qdouble.One;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble SquareNorm => R * R + I * I + J * J + K * K + W * W + X * X + Y * Y + Z * Z;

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

                OctanionHP scaled = Ldexp(this, -exponent);
                return qdouble.Ldexp(qdouble.Sqrt(scaled.SquareNorm), exponent);
            }
        }

        public qdouble Magnitude => Norm;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public OctanionHP Conj => Conjugate(this);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public OctanionHP Normal {
            get {
                int exponent = Exponent;
                OctanionHP z = exponent is int.MinValue or int.MaxValue ? this : Ldexp(this, -exponent);
                return z / z.Norm;
            }
        }

        public static qdouble Abs(OctanionHP z) => z.Norm;
        public static OctanionHP Conjugate(OctanionHP z) => new(z.R, -z.I, -z.J, -z.K, -z.W, -z.X, -z.Y, -z.Z);

        public OctanionHP(qdouble r, qdouble i, qdouble j, qdouble k, qdouble w, qdouble x, qdouble y, qdouble z) {
            (R, I, J, K, W, X, Y, Z) = (r, i, j, k, w, x, y, z);
        }

        public void Deconstruct(out qdouble r, out qdouble i, out qdouble j, out qdouble k, out qdouble w, out qdouble x, out qdouble y, out qdouble z)
            => (r, i, j, k, w, x, y, z) = (R, I, J, K, W, X, Y, Z);
    }
}
