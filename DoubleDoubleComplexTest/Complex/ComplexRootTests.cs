using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    using NComplex = System.Numerics.Complex;

    [TestClass()]
    public class ComplexRootTests {
        [TestMethod()]
        public void SqrtSpecialValuesTest() {
            Complex positive = Complex.Sqrt((double.PositiveInfinity, -1));
            Assert.IsTrue(ddouble.IsPositiveInfinity(positive.R));
            Assert.IsTrue(ddouble.IsMinusZero(positive.I));

            Complex negative = Complex.Sqrt((double.NegativeInfinity, -0d));
            Assert.IsTrue(ddouble.IsZero(negative.R));
            Assert.IsTrue(ddouble.IsNegativeInfinity(negative.I));

            Complex imaginary = Complex.Sqrt((double.NaN, double.NegativeInfinity));
            Assert.IsTrue(ddouble.IsPositiveInfinity(imaginary.R));
            Assert.IsTrue(ddouble.IsNegativeInfinity(imaginary.I));
            Assert.IsTrue(Complex.IsNaN(Complex.Sqrt((double.NaN, 1))));
            Assert.IsTrue(ddouble.IsMinusZero(Complex.Sqrt((0, -0d)).I));
        }

        [TestMethod()]
        public void RootNDegreeAndDomainTest() {
            Assert.IsTrue(Complex.IsNaN(Complex.RootN((3, 4), 0)));
            Assert.IsTrue(Complex.IsNaN(Complex.RootN((double.PositiveInfinity, 1), 3)));
            ComplexAssert.AreEqual((3, 4), Complex.RootN((3, 4), 1), 1e-29);
            ComplexAssert.AreEqual((2, 1), Complex.RootN((3, 4), 2), 1e-29);
        }


        [TestMethod()]
        public void SqrtTest() {
            foreach (Complex z in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                Complex c = Complex.Sqrt(z);
                NComplex nc = NComplex.Sqrt((NComplex)z);

                ComplexAssert.AreEqual(nc, c, 1e-7);
            }
        }

        [TestMethod()]
        public void CbrtTest() {
            foreach (Complex z in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                Complex c = Complex.Cbrt(z);
                NComplex nc = NComplex.Pow((NComplex)z, 1d / 3d);

                ComplexAssert.AreEqual(nc, c, 1e-7);
            }
        }

        [TestMethod()]
        public void SqrtPreservesSmallComponentTest() {
            ddouble tiny = ddouble.Ldexp(1d, -800);
            Complex above = Complex.Sqrt((-4, tiny)), below = Complex.Sqrt((-4, -tiny));

            ComplexAssert.AreEqual((0.25, 2), (ddouble.Ldexp(above.R, 800), above.I), 1e-29);
            ComplexAssert.AreEqual((0.25, -2), (ddouble.Ldexp(below.R, 800), below.I), 1e-29);
            Assert.AreEqual((0, -2), Complex.Sqrt((-4, -0d)));
        }

        [TestMethod()]
        public void RootsWithExtremeNormTest() {
            Complex squareInput = (3, 3);
            Complex largeSquare = Complex.Ldexp(squareInput, 1022);
            Complex cubeInput = (1.5, 1.5);
            Complex largeCube = Complex.Ldexp(cubeInput, 1023);
            Complex smallCube = (double.Epsilon, double.Epsilon);

            Assert.IsTrue(ddouble.IsPositiveInfinity(largeSquare.Norm));
            Assert.IsTrue(ddouble.IsPositiveInfinity(largeCube.Norm));
            ComplexAssert.AreEqual(Complex.Sqrt(squareInput), Complex.Ldexp(Complex.Sqrt(largeSquare), -511), 1e-29);
            ComplexAssert.AreEqual(Complex.Cbrt(cubeInput), Complex.Ldexp(Complex.Cbrt(largeCube), -341), 1e-27);
            ComplexAssert.AreEqual(Complex.Cbrt((1, 1)), Complex.Ldexp(Complex.Cbrt(smallCube), 358), 1e-27);
        }

        [TestMethod()]
        public void RootNTest() {
            foreach (int n in new[] { 1, 2, 3, 4, 5, 6, 7, 8 }) {
                foreach (Complex z in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                    Complex c = Complex.RootN(z, n);
                    NComplex nc = NComplex.Pow((NComplex)z, 1d / n);

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }
        }
    }
}
