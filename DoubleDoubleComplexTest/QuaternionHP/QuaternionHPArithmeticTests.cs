using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class QuaternionHPArithmeticTests {
        [TestMethod()]
        public void AddTest() {
            QuaternionHP a = (2, 3, 5, 7), b = (1, -2, 3, -4);
            qdouble scalar = 2;

            HighPrecisionAssert.AreEqual((3, 1, 8, 3), a + b);
            HighPrecisionAssert.AreEqual(a, +a);
            QuaternionHP expected = (4, 3, 5, 7);
            HighPrecisionAssert.AreEqual(expected, a + scalar);
            HighPrecisionAssert.AreEqual(expected, scalar + a);
            HighPrecisionAssert.AreEqual(expected, a + (ddouble)2);
            HighPrecisionAssert.AreEqual(expected, (ddouble)2 + a);
            HighPrecisionAssert.AreEqual(expected, a + 2d);
            HighPrecisionAssert.AreEqual(expected, 2d + a);
        }

        [TestMethod()]
        public void SubTest() {
            QuaternionHP a = (2, 3, 5, 7), b = (1, -2, 3, -4);
            qdouble scalar = 2;

            HighPrecisionAssert.AreEqual((1, 5, 2, 11), a - b);
            HighPrecisionAssert.AreEqual((-2, -3, -5, -7), -a);
            QuaternionHP right = (0, 3, 5, 7), left = (0, -3, -5, -7);
            HighPrecisionAssert.AreEqual(right, a - scalar);
            HighPrecisionAssert.AreEqual(left, scalar - a);
            HighPrecisionAssert.AreEqual(right, a - (ddouble)2);
            HighPrecisionAssert.AreEqual(left, (ddouble)2 - a);
            HighPrecisionAssert.AreEqual(right, a - 2d);
            HighPrecisionAssert.AreEqual(left, 2d - a);
        }

        [TestMethod()]
        public void MulTest() {
            QuaternionHP a = (2, 3, 5, 7), b = (1, -2, 3, -4);
            qdouble scalar = 2;

            HighPrecisionAssert.AreEqual((21, -42, 9, 18), a * b);
            HighPrecisionAssert.AreEqual((21, 40, 13, -20), b * a);
            QuaternionHP expected = (4, 6, 10, 14);
            HighPrecisionAssert.AreEqual(expected, a * scalar);
            HighPrecisionAssert.AreEqual(expected, scalar * a);
            HighPrecisionAssert.AreEqual(expected, a * (ddouble)2);
            HighPrecisionAssert.AreEqual(expected, (ddouble)2 * a);
            HighPrecisionAssert.AreEqual(expected, a * 2d);
            HighPrecisionAssert.AreEqual(expected, 2d * a);
        }

        [TestMethod()]
        public void DivTest() {
            QuaternionHP a = (2, 3, 5, 7), b = (1, -2, 3, -4);
            QuaternionHP i = Quaternion.IOne, j = Quaternion.JOne;
            qdouble scalar = 2, norm = 87;

            HighPrecisionAssert.AreEqual((0, 0, 0, 1), j / i);
            HighPrecisionAssert.AreEqual((0, 0, 0, -1), i / j);
            HighPrecisionAssert.AreEqual(a, (a / b) * b, 1e-60);
            qdouble third = 1d / (qdouble)3d;
            QuaternionHP divided = (2 * third, 1, 5 * third, 7 * third);
            QuaternionHP reciprocal = (4 / norm, -6 / norm, -10 / norm, -14 / norm);

            HighPrecisionAssert.AreEqual((1, 1.5, 2.5, 3.5), a / scalar);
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
            QuaternionHP a = (2, 3, 5, 7), b = (1, -2, 3, -4);
            qdouble scale = qdouble.Ldexp(qdouble.One, exponent);
            QuaternionHP scaledA = a * scale, scaledB = b * scale;

            HighPrecisionAssert.AreEqual(a / b, scaledA / scaledB, 1e-60);
            HighPrecisionAssert.AreEqual(2 / b, (2 * scale) / scaledB, 1e-60);
            HighPrecisionAssert.AreEqual((1, 0, 0, 0), scaledA / scaledA, 1e-60);
        }

        [TestMethod()]
        public void DivExtremeComponentsTest() {
            qdouble large = qdouble.Ldexp(qdouble.One, 1023);
            qdouble fraction = 2d / (qdouble)3d;
            QuaternionHP divisor = (0.75d, 0, 0, 0.75d);
            QuaternionHP value = (large, 0, 0, double.Epsilon);

            QuaternionHP expected = (fraction, 0, 0, -fraction);
            HighPrecisionAssert.AreEqual(expected, (large / divisor) / large, 1e-60);
            HighPrecisionAssert.AreEqual(expected, ((ddouble)large / divisor) / large, 1e-60);
            HighPrecisionAssert.AreEqual(expected, ((double)large / divisor) / large, 1e-60);
            HighPrecisionAssert.AreEqual(value, value / (QuaternionHP)Quaternion.One);
        }

        [TestMethod()]
        public void DivSubnormalScalarTest() {
            QuaternionHP divisor = (1.5, 0, 0, 0.5);
            QuaternionHP expected = (double.Epsilon, 0, 0, 0);

            HighPrecisionAssert.AreEqual(expected, double.Epsilon / divisor);
            HighPrecisionAssert.AreEqual(expected, (ddouble)double.Epsilon / divisor);
            HighPrecisionAssert.AreEqual(expected, (qdouble)double.Epsilon / divisor);
        }
    }
}
