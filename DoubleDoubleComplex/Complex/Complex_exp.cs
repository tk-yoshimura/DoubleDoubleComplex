using DoubleDouble;

namespace DoubleDoubleComplex {

    public partial class Complex {

        public static Complex Exp(Complex z) => ScaleExponential(ddouble.Exp(z.R), z.R, FromPhase(z.I));

        private static Complex ScaleExponential(ddouble magnitude, ddouble exponent, Complex direction) {
            if (!ddouble.IsInfinity(magnitude) || !ddouble.IsFinite(exponent)) {
                return ScalePolar(magnitude, direction);
            }

            // The magnitude can overflow while individual components remain finite.
            return (Scale(direction.R), Scale(direction.I));

            ddouble Scale(ddouble component) =>
                ddouble.CopySign(ddouble.Exp(exponent + ddouble.Log(ddouble.Abs(component))), component);
        }
    }
}
