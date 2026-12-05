using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class ComplexHP {
        public static ComplexHP Exp(ComplexHP z) => ScaleExponential(qdouble.Exp(z.R), z.R, FromPhase(z.I));

        private static ComplexHP ScaleExponential(qdouble magnitude, qdouble exponent, ComplexHP direction) {
            if (!qdouble.IsInfinity(magnitude) || !qdouble.IsFinite(exponent)) {
                return ScalePolar(magnitude, direction);
            }

            // The magnitude can overflow while an individual component remains finite.
            return new(Scale(direction.R), Scale(direction.I));

            qdouble Scale(qdouble component) =>
                qdouble.CopySign(qdouble.Exp(exponent + qdouble.Log(qdouble.Abs(component))), component);
        }
    }
}
