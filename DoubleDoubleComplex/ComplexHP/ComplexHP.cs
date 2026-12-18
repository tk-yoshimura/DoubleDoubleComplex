using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class ComplexHP {
        public const char ImaginaryUnit = 'i';

        public readonly qdouble R, I;

        public static ComplexHP Zero { get; } = qdouble.Zero;
        public static ComplexHP One { get; } = qdouble.One;
        public static ComplexHP ImaginaryOne { get; } = (0, 1);
        public static ComplexHP NaN { get; } = qdouble.NaN;

        public qdouble SquareNorm => R * R + I * I;
        public qdouble Norm => qdouble.Hypot(R, I);
        public qdouble Magnitude => Norm;
        public qdouble Phase => qdouble.Atan2(I, R);
        public ComplexHP Conj => Conjugate(this);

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
