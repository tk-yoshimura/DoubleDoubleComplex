using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class OctanionHPArithmeticTests {
        [TestMethod()]
        public void AddTest() {
            OctanionHP a = (2, 3, 5, 7, 11, 13, 17, 19), b = (1, 4, 9, 16, 25, 36, 49, 64);
            qdouble scalar = 2;

            HighPrecisionAssert.AreEqual((3, 7, 14, 23, 36, 49, 66, 83), a + b);
            HighPrecisionAssert.AreEqual(a, +a);
            OctanionHP expected = (4, 3, 5, 7, 11, 13, 17, 19);
            HighPrecisionAssert.AreEqual(expected, a + scalar);
            HighPrecisionAssert.AreEqual(expected, scalar + a);
            HighPrecisionAssert.AreEqual(expected, a + (ddouble)2);
            HighPrecisionAssert.AreEqual(expected, (ddouble)2 + a);
            HighPrecisionAssert.AreEqual(expected, a + 2d);
            HighPrecisionAssert.AreEqual(expected, 2d + a);
        }

        [TestMethod()]
        public void SubTest() {
            OctanionHP a = (2, 3, 5, 7, 11, 13, 17, 19), b = (1, 4, 9, 16, 25, 36, 49, 64);
            qdouble scalar = 2;

            HighPrecisionAssert.AreEqual((1, -1, -4, -9, -14, -23, -32, -45), a - b);
            HighPrecisionAssert.AreEqual((-2, -3, -5, -7, -11, -13, -17, -19), -a);
            OctanionHP right = (0, 3, 5, 7, 11, 13, 17, 19), left = (0, -3, -5, -7, -11, -13, -17, -19);
            HighPrecisionAssert.AreEqual(right, a - scalar);
            HighPrecisionAssert.AreEqual(left, scalar - a);
            HighPrecisionAssert.AreEqual(right, a - (ddouble)2);
            HighPrecisionAssert.AreEqual(left, (ddouble)2 - a);
            HighPrecisionAssert.AreEqual(right, a - 2d);
            HighPrecisionAssert.AreEqual(left, 2d - a);
        }

        [TestMethod()]
        public void MulTest() {
            OctanionHP a = (2, 3, 5, 7, 11, 13, 17, 19), b = (1, 4, 9, 16, 25, 36, 49, 64);
            qdouble scalar = 2;

            HighPrecisionAssert.AreEqual((-2959, -58, 265, 250, -231, 38, 213, 130), a * b);
            HighPrecisionAssert.AreEqual((-2959, 80, -219, -172, 353, 132, 17, 164), b * a);
            OctanionHP expected = (4, 6, 10, 14, 22, 26, 34, 38);
            HighPrecisionAssert.AreEqual(expected, a * scalar);
            HighPrecisionAssert.AreEqual(expected, scalar * a);
            HighPrecisionAssert.AreEqual(expected, a * (ddouble)2);
            HighPrecisionAssert.AreEqual(expected, (ddouble)2 * a);
            HighPrecisionAssert.AreEqual(expected, a * 2d);
            HighPrecisionAssert.AreEqual(expected, 2d * a);
        }

        [TestMethod()]
        public void DivTest() {
            OctanionHP a = (2, 3, 5, 7, 11, 13, 17, 19), b = (1, 4, 9, 16, 25, 36, 49, 64);
            OctanionHP i = (0, 1, 0, 0, 0, 0, 0, 0), w = (0, 0, 0, 0, 1, 0, 0, 0);
            qdouble scalar = 2, norm = 1027;

            HighPrecisionAssert.AreEqual((0, 0, 0, 0, 0, -1, 0, 0), i / w);
            HighPrecisionAssert.AreEqual((0, 0, 0, 0, 0, 1, 0, 0), w / i);
            HighPrecisionAssert.AreEqual(a, (a / b) * b, 1e-60);
            HighPrecisionAssert.AreEqual(a, (a * b) / b, 1e-60);
            qdouble third = 1d / (qdouble)3d;
            OctanionHP divided = (2 * third, 1, 5 * third, 7 * third, 11 * third, 13 * third, 17 * third, 19 * third);
            OctanionHP reciprocal = (4 / norm, -6 / norm, -10 / norm, -14 / norm,
                                  -22 / norm, -26 / norm, -34 / norm, -38 / norm);

            HighPrecisionAssert.AreEqual((1, 1.5, 2.5, 3.5, 5.5, 6.5, 8.5, 9.5), a / scalar);
            HighPrecisionAssert.AreEqual(divided, a / (ddouble)3, 1e-60);
            HighPrecisionAssert.AreEqual(divided, a / 3d, 1e-60);
            HighPrecisionAssert.AreEqual(reciprocal, scalar / a, 1e-60);
            HighPrecisionAssert.AreEqual(reciprocal, (ddouble)2 / a, 1e-60);
            HighPrecisionAssert.AreEqual(reciprocal, 2d / a, 1e-60);
        }

        [TestMethod()]
        [DataRow(-1000)]
        [DataRow(1000)]
        public void DivScaleTest(int exponent) {
            OctanionHP a = (2, 3, 5, 7, 11, 13, 17, 19), b = (1, 4, 9, 16, 25, 36, 49, 64);
            qdouble scale = qdouble.Ldexp(qdouble.One, exponent);
            OctanionHP scaledA = a * scale, scaledB = b * scale;

            HighPrecisionAssert.AreEqual(a / b, scaledA / scaledB, 1e-60);
            HighPrecisionAssert.AreEqual(2 / b, (2 * scale) / scaledB, 1e-60);
            HighPrecisionAssert.AreEqual((1, 0, 0, 0, 0, 0, 0, 0), scaledA / scaledA, 1e-60);
        }

        [TestMethod()]
        public void DivExtremeComponentsTest() {
            qdouble large = qdouble.Ldexp(qdouble.One, 1023);
            qdouble fraction = 2d / (qdouble)3d;
            OctanionHP divisor = (0.75d, 0, 0, 0, 0, 0, 0, 0.75d);
            OctanionHP value = (large, 0, 0, 0, 0, 0, 0, double.Epsilon);

            OctanionHP expected = (fraction, 0, 0, 0, 0, 0, 0, -fraction);
            HighPrecisionAssert.AreEqual(expected, (large / divisor) / large, 1e-60);
            HighPrecisionAssert.AreEqual(expected, ((ddouble)large / divisor) / large, 1e-60);
            HighPrecisionAssert.AreEqual(expected, ((double)large / divisor) / large, 1e-60);
            HighPrecisionAssert.AreEqual(value, value / (OctanionHP)Octonion.One);
        }

        [TestMethod()]
        public void DivSubnormalScalarTest() {
            OctanionHP divisor = (1.5, 0, 0, 0, 0, 0, 0, 0.5);
            OctanionHP expected = (double.Epsilon, 0, 0, 0, 0, 0, 0, 0);

            HighPrecisionAssert.AreEqual(expected, double.Epsilon / divisor);
            HighPrecisionAssert.AreEqual(expected, (ddouble)double.Epsilon / divisor);
            HighPrecisionAssert.AreEqual(expected, (qdouble)double.Epsilon / divisor);
        }
    }
}
