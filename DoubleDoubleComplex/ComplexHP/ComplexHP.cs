using DoubleDouble;
using System.Diagnostics;

namespace DoubleDoubleComplex {
    [DebuggerDisplay("{ToString(),nq}")]
    public sealed partial class ComplexHP {
        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public const char ImaginaryUnit = 'i';

        public readonly qdouble R, I;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static ComplexHP Zero { get; } = qdouble.Zero;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static ComplexHP One { get; } = qdouble.One;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static ComplexHP ImaginaryOne { get; } = (0, 1);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public static ComplexHP NaN { get; } = qdouble.NaN;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble SquareNorm => R * R + I * I;

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public qdouble Norm => qdouble.Hypot(R, I);

        public qdouble Magnitude => Norm;
        public qdouble Phase => qdouble.Atan2(I, R);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ComplexHP Conj => Conjugate(this);

        [DebuggerBrowsable(DebuggerBrowsableState.Never)]
        public ComplexHP Normal {
            get {
                ComplexHP z = IsFinite(this) && !IsZero(this) ? Ldexp(this, -Exponent) : this;
                return z / z.Norm;
            }
        }

        public ComplexHP(qdouble r, qdouble i) {
            (R, I) = (r, i);
        }

        public static qdouble Abs(ComplexHP z) => z.Norm;
        public static ComplexHP Conjugate(ComplexHP z) => new(z.R, -z.I);

        public void Deconstruct(out qdouble r, out qdouble i) => (r, i) = (R, I);
    }
}
