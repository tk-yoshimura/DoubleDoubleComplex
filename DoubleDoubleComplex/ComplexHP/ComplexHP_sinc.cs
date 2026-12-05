using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class ComplexHP {
        public static ComplexHP Sinc(ComplexHP z, bool normalized = true) {
            if (ILogB(z) > -53) {
                return normalized ? SinPi(z) / (z * qdouble.Pi) : Sin(z) / z;
            }

            if (normalized) {
                z *= qdouble.Pi;
            }

            ComplexHP square = z * z;
            return (120d + square * (-20d + square)) / 120d;
        }

        public static ComplexHP Sinhc(ComplexHP z) {
            if (ILogB(z) > -53) {
                return Sinh(z) / z;
            }

            ComplexHP square = z * z;
            return (120d + square * (20d + square)) / 120d;
        }
    }
}
