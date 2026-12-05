using DoubleDouble;

namespace DoubleDoubleComplex {

    public partial class Complex {

        public static Complex Sinh(Complex z) => MulMinusI(Sin(MulI(z)));

        public static Complex Cosh(Complex z) => Cos(MulI(z));

        public static Complex Tanh(Complex z) {
            return MulMinusI(Tan(MulI(z)));
        }
    }
}
