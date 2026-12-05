using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexArsinhArcoshTests {
        [TestMethod()]
        public void AtanhSpecialArgumentsTest() {
            Assert.IsTrue(Complex.IsNaN(Complex.Atanh((double.NaN, 1))));
            Assert.IsTrue(ddouble.IsPositiveInfinity(Complex.Atanh((1, 0)).R));
            Assert.IsTrue(ddouble.IsNegativeInfinity(Complex.Atanh((-1, 0)).R));
        }

        [TestMethod()]
        public void AtanhRetainsSmallRealPartTest() {
            ddouble large = ddouble.Ldexp(1d, 700);
            Complex value = Complex.Atanh((large, 0));

            Assert.IsTrue(ddouble.Abs(value.R * large - 1d) < 1e-29);
            Assert.IsTrue(ddouble.Abs(value.I - ddouble.Ldexp(ddouble.Pi, -1)) < 1e-29);
        }


        [TestMethod()]
        public void AsinhTest() {
            foreach (Complex z in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                Complex c = Complex.Asinh(z);
                Complex d = Complex.Sinh(c);

                ComplexAssert.AreEqual(z, d, 1e-28);
            }
        }

        [TestMethod()]
        public void AcoshTest() {
            foreach (Complex z in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                Complex c = Complex.Acosh(z);
                Complex d = Complex.Cosh(c);

                ComplexAssert.AreEqual(z, d, 1e-28);
            }
        }

        [TestMethod()]
        public void AtanhTest() {
            foreach (Complex z in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                Complex c = Complex.Atanh(z);
                Complex d = Complex.Tanh(c);

                ComplexAssert.AreEqual(z, d, 1e-28);
            }
        }
    }
}
