using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexHPArithmeticTests {
        [TestMethod()]
        public void AddTest() {
            ComplexHP a = (2, 3), b = (1, -4);
            qdouble scalar = 2;

            HighPrecisionAssert.AreEqual((3, -1), a + b);
            HighPrecisionAssert.AreEqual(a, +a);
            ComplexHP expected = (4, 3);
            HighPrecisionAssert.AreEqual(expected, a + scalar);
            HighPrecisionAssert.AreEqual(expected, scalar + a);
            HighPrecisionAssert.AreEqual(expected, a + (ddouble)2);
            HighPrecisionAssert.AreEqual(expected, (ddouble)2 + a);
            HighPrecisionAssert.AreEqual(expected, a + 2d);
            HighPrecisionAssert.AreEqual(expected, 2d + a);
        }

        [TestMethod()]
        public void SubTest() {
            ComplexHP a = (2, 3), b = (1, -4);
            qdouble scalar = 2;

            HighPrecisionAssert.AreEqual((1, 7), a - b);
            HighPrecisionAssert.AreEqual((-2, -3), -a);
            ComplexHP right = (0, 3), left = (0, -3);
            HighPrecisionAssert.AreEqual(right, a - scalar);
            HighPrecisionAssert.AreEqual(left, scalar - a);
            HighPrecisionAssert.AreEqual(right, a - (ddouble)2);
            HighPrecisionAssert.AreEqual(left, (ddouble)2 - a);
            HighPrecisionAssert.AreEqual(right, a - 2d);
            HighPrecisionAssert.AreEqual(left, 2d - a);
        }

        [TestMethod()]
        public void MulTest() {
            ComplexHP a = (2, 3), b = (1, -4);
            qdouble scalar = 2;

            HighPrecisionAssert.AreEqual((14, -5), a * b);
            HighPrecisionAssert.AreEqual((14, -5), b * a);
            ComplexHP expected = (4, 6);
            HighPrecisionAssert.AreEqual(expected, a * scalar);
            HighPrecisionAssert.AreEqual(expected, scalar * a);
            HighPrecisionAssert.AreEqual(expected, a * (ddouble)2);
            HighPrecisionAssert.AreEqual(expected, (ddouble)2 * a);
            HighPrecisionAssert.AreEqual(expected, a * 2d);
            HighPrecisionAssert.AreEqual(expected, 2d * a);
        }

        [TestMethod()]
        public void DivTest() {
            ComplexHP a = (2, 3), b = (1, -4);
            qdouble scalar = 2;
            ComplexHP quotient = a / b;

            HighPrecisionAssert.AreEqual((-10d / (qdouble)17, 11d / (qdouble)17), quotient, 1e-60);
            HighPrecisionAssert.AreEqual(a, quotient * b, 1e-60);
            qdouble third = 1d / (qdouble)3d;
            ComplexHP divided = (2 * third, 1);
            ComplexHP reciprocal = (4d / (qdouble)13, -6d / (qdouble)13);

            HighPrecisionAssert.AreEqual((1, 1.5), a / scalar);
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
            ComplexHP a = (2, 3), b = (1, -4);
            qdouble scale = qdouble.Ldexp(qdouble.One, exponent);
            ComplexHP scaledA = a * scale, scaledB = b * scale;

            HighPrecisionAssert.AreEqual(a / b, scaledA / scaledB, 1e-60);
            HighPrecisionAssert.AreEqual(2 / b, (2 * scale) / scaledB, 1e-60);
            HighPrecisionAssert.AreEqual((1, 0), scaledA / scaledA, 1e-60);
        }

        [TestMethod()]
        public void DivExtremeComponentsTest() {
            qdouble large = qdouble.Ldexp(qdouble.One, 1023);
            qdouble fraction = 2d / (qdouble)3d;
            ComplexHP divisor = (0.75d, 0.75d);
            ComplexHP value = (large, double.Epsilon);

            ComplexHP expected = (fraction, -fraction);
            HighPrecisionAssert.AreEqual(expected, (large / divisor) / large, 1e-60);
            HighPrecisionAssert.AreEqual(expected, ((ddouble)large / divisor) / large, 1e-60);
            HighPrecisionAssert.AreEqual(expected, ((double)large / divisor) / large, 1e-60);
            HighPrecisionAssert.AreEqual(value, value / (ComplexHP)Complex.One);
        }

        [TestMethod()]
        public void DivSubnormalScalarTest() {
            ComplexHP divisor = (1.5, 0.5);
            ComplexHP expected = (double.Epsilon, 0);

            HighPrecisionAssert.AreEqual(expected, double.Epsilon / divisor);
            HighPrecisionAssert.AreEqual(expected, (ddouble)double.Epsilon / divisor);
            HighPrecisionAssert.AreEqual(expected, (qdouble)double.Epsilon / divisor);
        }

        [TestMethod()]
        public void MulDivPrecisionTest() {
            ddouble real = 1d + ddouble.Ldexp(ddouble.One, -54);
            qdouble increment = qdouble.Ldexp(qdouble.One, -150);
            ComplexHP value = (real + increment, -2), factor = (1, 3);

            HighPrecisionAssert.AreEqual(value, (value * factor) / factor, 1e-60);
        }

        [TestMethod()]
        public void InverseTest() {
            ComplexHP z = (3, 4);

            HighPrecisionAssert.AreEqual(ComplexHP.One, ComplexHP.Inverse(z) * z, 1e-60);
        }
    }
}
