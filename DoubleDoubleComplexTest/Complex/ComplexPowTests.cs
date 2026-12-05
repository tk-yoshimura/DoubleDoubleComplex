using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    using NComplex = System.Numerics.Complex;

    [TestClass()]
    public class ComplexPowTests {
        [TestMethod()]
        public void PowWithRealAndZeroOperandsTest() {
            ComplexAssert.AreEqual((2, 0), Complex.Pow((4, 0), (ddouble)0.5d), 1e-28);
            ComplexAssert.AreEqual((0, 2), Complex.Pow((-4, 0), (ddouble)0.5d), 1e-28);
            ComplexAssert.AreEqual(Complex.Sqrt((1, 1)), Complex.Pow((1, 1), (ddouble)0.5d), 1e-28);
            ComplexAssert.AreEqual((0.125, 0), Complex.Pow((2, 0), -3L), 1e-28);
            ComplexAssert.AreEqual((3, -4), Complex.Pow((3, -4), 1L), 1e-28);
            ComplexAssert.AreEqual(Complex.One, Complex.Pow((3, -4), 0L), 1e-28);
            Assert.AreEqual(Complex.One, Complex.Pow((3, -4), Complex.Zero));
            ComplexAssert.AreEqual(Complex.Zero, Complex.Pow(Complex.Zero, (Complex)(1, 1)), 1e-28);
            Assert.IsTrue(Complex.IsNaN(Complex.Pow(Complex.NaN, 2L)));
            Assert.IsTrue(Complex.IsNaN(Complex.Pow((1, 1), ddouble.PositiveInfinity)));
        }

        [TestMethod()]
        public void PowRecoversSubnormalReciprocalTest() {
            ddouble value = ddouble.Ldexp(1d, 530);
            ddouble expected = ddouble.Ldexp(1d, -1060);

            Assert.AreEqual((expected, 0), Complex.Pow((value, 0), -2L));
            Assert.AreEqual(Complex.Zero, Complex.Pow((2, 0), long.MinValue));
        }

        [TestMethod()]
        public void IntegerPowWithOverflowingIntermediateProductTest() {
            Complex value = Complex.Ldexp(Complex.FromPolar(ddouble.Sqrt(1.25d), ddouble.Ldexp(ddouble.Pi, -3)), 512);
            Complex actual = Complex.Pow(value, 2L);
            ddouble component = 1.25d * ddouble.Sqrt2;

            Assert.IsTrue(Complex.IsFinite(actual));
            ComplexAssert.AreEqual((component, component), Complex.Ldexp(actual, -1023), 1e-27);
        }

        [TestMethod()]
        public void PowCombinesMagnitudeFactorsBeforeExponentiationTest() {
            Complex exponent = (2000, 2000d * ddouble.Ln2 / ddouble.Ldexp(ddouble.Pi, -1));
            Complex value = Complex.Pow((0, 2), exponent);

            Assert.IsTrue(ddouble.Abs(value.Norm - 1d) < 1e-26);
        }

        [TestMethod()]
        public void PowWithLargeIntegerExponentTest() {
            Assert.AreEqual((0, -1), Complex.Pow(Complex.ImaginaryOne, long.MaxValue));
            Assert.AreEqual(Complex.One, Complex.Pow(Complex.ImaginaryOne, long.MinValue));
        }

        [TestMethod()]
        public void Pow2WithOverflowingMagnitudeTest() {
            Complex value = Complex.Pow2((1024, ddouble.Ldexp(ddouble.Pi, -2) / ddouble.Ln2));

            Assert.IsTrue(Complex.IsFinite(value));
            ComplexAssert.AreEqual((ddouble.Sqrt2, ddouble.Sqrt2), Complex.Ldexp(value, -1023), 1e-27);
        }


        [TestMethod()]
        public void PowTest() {
            foreach (Complex p in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                foreach (Complex z in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                    Complex c = Complex.Pow(z, p);
                    NComplex nc = NComplex.Pow((NComplex)z, (NComplex)p);

                    ComplexAssert.AreEqual(nc, c, nc.Magnitude * 1e-7);
                }
            }

            foreach (Complex p in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                foreach (ddouble x in new[] { 1, 1.5, 2, 2.5, 3, 6, 7, 10 }) {
                    Complex c = Complex.Pow(x, p);
                    NComplex nc = NComplex.Pow((double)x, (NComplex)p);

                    ComplexAssert.AreEqual(nc, c, nc.Magnitude * 1e-7);
                }
            }

            foreach (ddouble p in new[] { 1, 1.5, 2, 2.5, 3, 6, 7, 10 }) {
                foreach (Complex z in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                    Complex c = Complex.Pow(z, p);
                    NComplex nc = NComplex.Pow((NComplex)z, (double)p);

                    ComplexAssert.AreEqual(nc, c, nc.Magnitude * 1e-7);
                }
            }
        }

        [TestMethod()]
        public void Pow2Test() {
            foreach (Complex p in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                Complex c = Complex.Pow2(p);
                NComplex nc = NComplex.Pow(2, (NComplex)p);

                ComplexAssert.AreEqual(nc, c, nc.Magnitude * 1e-7);
            }
        }

        [TestMethod()]
        public void PowNTest() {
            foreach (int n in new[] { 3, 5, 6 }) {
                foreach (Complex z in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                    Complex c = Complex.Pow(z, n);
                    NComplex nc = NComplex.Pow((NComplex)z, n);

                    ComplexAssert.AreEqual(nc, c, nc.Magnitude * 1e-7);
                }
            }
        }
    }
}
