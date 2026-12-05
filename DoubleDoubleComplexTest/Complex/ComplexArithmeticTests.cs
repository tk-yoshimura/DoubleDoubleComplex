using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    using NComplex = System.Numerics.Complex;

    [TestClass()]
    public class ComplexArithmeticTests {
        [TestMethod()]
        public void AddTest() {
            foreach (Complex a in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                foreach (Complex b in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                    Complex c = a + b;
                    NComplex nc = (NComplex)a + (NComplex)b;

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (Complex a in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                foreach (ddouble b in new[] { 1, 3, 4, -1, 2, 7 }) {
                    Complex c = a + b;
                    NComplex nc = (NComplex)a + new NComplex((double)b, 0);

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (ddouble a in new[] { 1, 3, 4, -1, 2, 7 }) {
                foreach (Complex b in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                    Complex c = a + b;
                    NComplex nc = new NComplex((double)a, 0) + (NComplex)b;

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (Complex a in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                foreach (double b in new[] { 1, 3, 4, -1, 2, 7 }) {
                    Complex c = a + b;
                    NComplex nc = (NComplex)a + new NComplex((double)b, 0);

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (double a in new[] { 1, 3, 4, -1, 2, 7 }) {
                foreach (Complex b in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                    Complex c = a + b;
                    NComplex nc = new NComplex((double)a, 0) + (NComplex)b;

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }
        }

        [TestMethod()]
        public void SubTest() {
            foreach (Complex a in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                foreach (Complex b in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                    Complex c = a - b;
                    NComplex nc = (NComplex)a - (NComplex)b;

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (Complex a in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                foreach (ddouble b in new[] { 1, 3, 4, -1, 2, 7 }) {
                    Complex c = a - b;
                    NComplex nc = (NComplex)a - new NComplex((double)b, 0);

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (ddouble a in new[] { 1, 3, 4, -1, 2, 7 }) {
                foreach (Complex b in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                    Complex c = a - b;
                    NComplex nc = new NComplex((double)a, 0) - (NComplex)b;

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (Complex a in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                foreach (double b in new[] { 1, 3, 4, -1, 2, 7 }) {
                    Complex c = a - b;
                    NComplex nc = (NComplex)a - new NComplex((double)b, 0);

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (double a in new[] { 1, 3, 4, -1, 2, 7 }) {
                foreach (Complex b in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                    Complex c = a - b;
                    NComplex nc = new NComplex((double)a, 0) - (NComplex)b;

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }
        }

        [TestMethod()]
        public void MulTest() {
            foreach (Complex a in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                foreach (Complex b in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                    Complex c = a * b;
                    NComplex nc = (NComplex)a * (NComplex)b;

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (Complex a in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                foreach (ddouble b in new[] { 1, 3, 4, -1, 2, 7 }) {
                    Complex c = a * b;
                    NComplex nc = (NComplex)a * new NComplex((double)b, 0);

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (ddouble a in new[] { 1, 3, 4, -1, 2, 7 }) {
                foreach (Complex b in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                    Complex c = a * b;
                    NComplex nc = new NComplex((double)a, 0) * (NComplex)b;

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (Complex a in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                foreach (double b in new[] { 1, 3, 4, -1, 2, 7 }) {
                    Complex c = a * b;
                    NComplex nc = (NComplex)a * new NComplex((double)b, 0);

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (double a in new[] { 1, 3, 4, -1, 2, 7 }) {
                foreach (Complex b in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                    Complex c = a * b;
                    NComplex nc = new NComplex((double)a, 0) * (NComplex)b;

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }
        }

        [TestMethod()]
        public void DivTest() {
            foreach (Complex a in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                foreach (Complex b in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                    Complex c = a / b;
                    NComplex nc = (NComplex)a / (NComplex)b;

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                    ComplexAssert.AreEqual(a, c * b, 1e-30);
                }
            }

            foreach (Complex a in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                foreach (ddouble b in new[] { 1, 3, 4, -1, 2, 7 }) {
                    Complex c = a / b;
                    NComplex nc = (NComplex)a / new NComplex((double)b, 0);

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (ddouble a in new[] { 1, 3, 4, -1, 2, 7 }) {
                foreach (Complex b in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                    Complex c = a / b;
                    NComplex nc = new NComplex((double)a, 0) / (NComplex)b;

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (Complex a in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                foreach (double b in new[] { 1, 3, 4, -1, 2, 7 }) {
                    Complex c = a / b;
                    NComplex nc = (NComplex)a / new NComplex((double)b, 0);

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (double a in new[] { 1, 3, 4, -1, 2, 7 }) {
                foreach (Complex b in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1) }) {
                    Complex c = a / b;
                    NComplex nc = new NComplex((double)a, 0) / (NComplex)b;

                    ComplexAssert.AreEqual(nc, c, 1e-7);
                }
            }

            ComplexAssert.AreEqual(new Complex(1, 2) / new Complex(5, 6), new Complex(1e200, 2e200) / new Complex(5e200, 6e200), 1e-7);
            ComplexAssert.AreEqual(new Complex(1, 2) / new Complex(5, 6), new Complex(1e-200, 2e-200) / new Complex(5e-200, 6e-200), 1e-7);
            ComplexAssert.AreEqual(3 / new Complex(5, 6), 3e200 / new Complex(5e200, 6e200), 1e-7);
            ComplexAssert.AreEqual(3 / new Complex(5, 6), 3e-200 / new Complex(5e-200, 6e-200), 1e-7);
        }


        [TestMethod()]
        public void DivAvoidsIntermediateOverflowTest() {
            double large = double.ScaleB(1d, 1023);
            ddouble thirds = 2d / (ddouble)3d;
            Complex b = (0.75, 0.75);
            Complex expected = (thirds, -thirds);

            ComplexAssert.AreEqual(expected, (large / b) / large, 1e-29);
            ComplexAssert.AreEqual(expected, ((ddouble)large / b) / large, 1e-29);
            Complex a = (large, large);
            ComplexAssert.AreEqual(Complex.One, (a / (Complex)(1, 1)) / large, 1e-29);
        }

        [TestMethod()]
        public void DivPreservesSmallComponentBesideLargeOneTest() {
            double large = double.ScaleB(1d, 1023);
            Complex a = (large, double.Epsilon), b = (0, 1);

            Assert.AreEqual((double.Epsilon, -large), a / b);
        }

        [TestMethod()]
        public void DivPreservesSubnormalComponentsTest() {
            double epsilon = double.Epsilon;
            Complex b = (1.5, 0.5);
            Complex a = (double.Epsilon, 0);
            Complex expected = (1, 0);

            Assert.AreEqual(a, epsilon / b);
            Assert.AreEqual(a, (ddouble)epsilon / b);
            Assert.AreEqual(expected, a / (ddouble)epsilon);
        }

        [TestMethod()]
        public void InverseTest() {
            foreach (Complex z in new[] { (1, 2), (2, 5), (6, -3), (7, -4), (3, -9), (7, 1), (-3, -4), (-1, -9), (-2, 1), (1e-200, 2e-200), (1e200, 2e200) }) {
                Complex c = Complex.Inverse(z);

                ComplexAssert.AreEqual(1, c * z, 1e-7);
            }
        }

        [TestMethod()]
        public void DivisionSpecialOperandsTest() {
            Complex divisor = (2, 1);
            Complex unbounded = (0, double.PositiveInfinity);

            Assert.AreEqual(Complex.Zero, Complex.Zero / divisor);
            Assert.IsTrue(Complex.IsNaN(Complex.NaN / divisor));
            Assert.IsTrue(Complex.IsNaN(Complex.One / Complex.Zero));
            Assert.IsTrue(Complex.IsNaN(Complex.One / unbounded));
        }

        [TestMethod()]
        public void PolarWithInfiniteMagnitudeTest() {
            Complex positive = Complex.FromPolar(ddouble.PositiveInfinity, 0d);
            Complex negative = Complex.FromPolarPi(ddouble.NegativeInfinity, 0.5d);

            Assert.IsTrue(ddouble.IsPositiveInfinity(positive.R));
            Assert.IsTrue(ddouble.IsPlusZero(positive.I));
            Assert.IsTrue(ddouble.IsZero(negative.R));
            Assert.IsTrue(ddouble.IsNegativeInfinity(negative.I));
        }

        [TestMethod()]
        public void FromPhaseTest() {
            foreach (double theta in new[] { 0.25, 0.5, 0.75 }) {

                Complex c = Complex.FromPhase(theta);
                NComplex nc = NComplex.FromPolarCoordinates(1, theta);

                ComplexAssert.AreEqual(nc, c, 1e-6);
            }

            foreach (double theta in new[] { 0.25, 0.5, 0.75 }) {

                Complex c = Complex.FromPhasePi(theta);
                NComplex nc = NComplex.FromPolarCoordinates(1, theta * double.Pi);

                ComplexAssert.AreEqual(nc, c, 1e-6);
            }
        }

        [TestMethod()]
        public void FromPolarTest() {
            foreach (double norm in new[] { 0.5, 1, 2, 4 }) {
                foreach (double theta in new[] { 0.25, 0.5, 0.75 }) {

                    Complex c = Complex.FromPolar(norm, theta);
                    NComplex nc = NComplex.FromPolarCoordinates(norm, theta);

                    ComplexAssert.AreEqual(nc, c, 1e-6);
                }
            }

            foreach (double norm in new[] { 0.5, 1, 2, 4 }) {
                foreach (double theta in new[] { 0.25, 0.5, 0.75 }) {

                    Complex c = Complex.FromPolarPi(norm, theta);
                    NComplex nc = NComplex.FromPolarCoordinates(norm, theta * double.Pi);

                    ComplexAssert.AreEqual(nc, c, 1e-6);
                }
            }
        }
    }
}
