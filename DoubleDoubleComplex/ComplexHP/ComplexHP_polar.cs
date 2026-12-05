using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class ComplexHP {
        public static ComplexHP FromPhase(qdouble phase) => new(qdouble.Cos(phase), qdouble.Sin(phase));

        public static ComplexHP FromPhasePi(qdouble phase) => new(qdouble.CosPi(phase), qdouble.SinPi(phase));

        public static ComplexHP FromPolar(qdouble magnitude, qdouble phase) => ScalePolar(magnitude, FromPhase(phase));

        public static ComplexHP FromPolarPi(qdouble magnitude, qdouble phase) => ScalePolar(magnitude, FromPhasePi(phase));

        public static ComplexHP FromPolarCoordinates(qdouble magnitude, qdouble phase) => FromPolar(magnitude, phase);

        private static qdouble RealAxisPhasePi(ComplexHP z) =>
            qdouble.IsNegative(z.R) ? qdouble.CopySign(qdouble.One, z.I) : z.I;

        private static ComplexHP ScalePolar(qdouble magnitude, ComplexHP direction) =>
            new(ScaleComponent(magnitude, direction.R), ScaleComponent(magnitude, direction.I));

        private static qdouble ScaleComponent(qdouble magnitude, qdouble direction) =>
            qdouble.IsInfinity(magnitude) && qdouble.IsZero(direction)
                ? (qdouble.IsNegative(magnitude) ? -direction : direction)
                : magnitude * direction;

        private static ComplexHP RotateI(ComplexHP z) => new(-z.I, z.R);

        private static ComplexHP RotateMinusI(ComplexHP z) => new(z.I, -z.R);
    }
}
