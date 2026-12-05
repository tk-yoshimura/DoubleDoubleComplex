using DoubleDouble;

namespace DoubleDoubleComplex {

    public partial class Complex {

        public static Complex FromPolarCoordinates(ddouble magnitude, ddouble phase) => FromPolar(magnitude, phase);

        private static ddouble RealAxisPhasePi(Complex z) =>
            ddouble.IsNegative(z.R) ? ddouble.CopySign(ddouble.One, z.I) : z.I;

        private static Complex ScalePolar(ddouble magnitude, Complex direction) =>
            (ScaleComponent(magnitude, direction.R), ScaleComponent(magnitude, direction.I));

        private static ddouble ScaleComponent(ddouble magnitude, ddouble direction) =>
            ddouble.IsInfinity(magnitude) && ddouble.IsZero(direction)
                ? (ddouble.IsNegative(magnitude) ? -direction : direction)
                : magnitude * direction;
    }
}
