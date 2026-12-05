using DoubleDouble;

namespace DoubleDoubleComplex {
    public sealed partial class ComplexHP {
        public static ComplexHP Sinh(ComplexHP z) => RotateMinusI(Sin(RotateI(z)));

        public static ComplexHP Cosh(ComplexHP z) => Cos(RotateI(z));

        public static ComplexHP Tanh(ComplexHP z) => RotateMinusI(Tan(RotateI(z)));
    }
}
