using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class OctonionArithmeticTests {
        [TestMethod()]
        public void AddTest() {
            Octonion o1 = (2, 3, 5, 7, 11, 13, 17, 19);
            Octonion o2 = (1, 4, 9, 16, 25, 36, 49, 64);
            Octonion o3 = (1, 8, 27, 64, 125, 216, 343, 512);
            Octonion o4 = (2, -3, 5, -7, 11, -13, 17, -19);

            OctonionAssert.AreEqual((3, 7, 14, 23, 36, 49, 66, 83), o1 + o2, 1e-30);
            OctonionAssert.AreEqual((3, 11, 32, 71, 136, 229, 360, 531), o1 + o3, 1e-30);
            OctonionAssert.AreEqual((4, 0, 10, 0, 22, 0, 34, 0), o1 + o4, 1e-30);
            OctonionAssert.AreEqual(o1, +o1, 1e-30);

            OctonionAssert.AreEqual(o1 + (2, 0, 0, 0, 0, 0, 0, 0), o1 + 2, 1e-30);
            OctonionAssert.AreEqual(o1 + (2, 0, 0, 0, 0, 0, 0, 0), o1 + (ddouble)2, 1e-30);
            OctonionAssert.AreEqual(o1 + (2, -3, 0, 0, 0, 0, 0, 0), o1 + (2, -3), 1e-30);
            OctonionAssert.AreEqual(o1 + (2, -3, 5, -7, 0, 0, 0, 0), o1 + (2, -3, 5, -7), 1e-30);

            OctonionAssert.AreEqual((2, 0, 0, 0, 0, 0, 0, 0) + o1, 2 + o1, 1e-30);
            OctonionAssert.AreEqual((2, 0, 0, 0, 0, 0, 0, 0) + o1, (ddouble)2 + o1, 1e-30);
            OctonionAssert.AreEqual((2, -3, 0, 0, 0, 0, 0, 0) + o1, (2, -3) + o1, 1e-30);
            OctonionAssert.AreEqual((2, -3, 5, -7, 0, 0, 0, 0) + o1, (2, -3, 5, -7) + o1, 1e-30);
        }

        [TestMethod()]
        public void SubTest() {
            Octonion o1 = (2, 3, 5, 7, 11, 13, 17, 19);
            Octonion o2 = (1, 4, 9, 16, 25, 36, 49, 64);
            Octonion o3 = (1, 8, 27, 64, 125, 216, 343, 512);
            Octonion o4 = (2, -3, 5, -7, 11, -13, 17, -19);

            OctonionAssert.AreEqual((1, -1, -4, -9, -14, -23, -32, -45), o1 - o2, 1e-30);
            OctonionAssert.AreEqual((1, -5, -22, -57, -114, -203, -326, -493), o1 - o3, 1e-30);
            OctonionAssert.AreEqual((0, 6, 0, 14, 0, 26, 0, 38), o1 - o4, 1e-30);
            OctonionAssert.AreEqual(Octonion.Zero - o1, -o1, 1e-30);

            OctonionAssert.AreEqual(o1 - (2, 0, 0, 0, 0, 0, 0, 0), o1 - 2, 1e-30);
            OctonionAssert.AreEqual(o1 - (2, 0, 0, 0, 0, 0, 0, 0), o1 - (ddouble)2, 1e-30);
            OctonionAssert.AreEqual(o1 - (2, -3, 0, 0, 0, 0, 0, 0), o1 - (2, -3), 1e-30);
            OctonionAssert.AreEqual(o1 - (2, -3, 5, -7, 0, 0, 0, 0), o1 - (2, -3, 5, -7), 1e-30);

            OctonionAssert.AreEqual((2, 0, 0, 0, 0, 0, 0, 0) - o1, 2 - o1, 1e-30);
            OctonionAssert.AreEqual((2, 0, 0, 0, 0, 0, 0, 0) - o1, (ddouble)2 - o1, 1e-30);
            OctonionAssert.AreEqual((2, -3, 0, 0, 0, 0, 0, 0) - o1, (2, -3) - o1, 1e-30);
            OctonionAssert.AreEqual((2, -3, 5, -7, 0, 0, 0, 0) - o1, (2, -3, 5, -7) - o1, 1e-30);
        }

        [TestMethod()]
        public void MulTest() {
            Octonion o1 = (2, 3, 5, 7, 11, 13, 17, 19);
            Octonion o2 = (1, 4, 9, 16, 25, 36, 49, 64);
            Octonion o3 = (1, 8, 27, 64, 125, 216, 343, 512);
            Octonion o4 = (2, -3, 5, -7, 11, -13, 17, -19);

            OctonionAssert.AreEqual((-2959, -58, 265, 250, -231, 38, 213, 130), o1 * o2, 1e-30);
            OctonionAssert.AreEqual((-20347, -1286, 4123, 2646, -3907, -2, 1735, 1050), o1 * o3, 1e-30);
            OctonionAssert.AreEqual((157, 290, 20, -830, 44, 494, 68, -78), o1 * o4, 1e-30);

            OctonionAssert.AreEqual(o1 * (2, 0, 0, 0, 0, 0, 0, 0), o1 * 2, 1e-30);
            OctonionAssert.AreEqual(o1 * (2, 0, 0, 0, 0, 0, 0, 0), o1 * (ddouble)2, 1e-30);
            OctonionAssert.AreEqual(o1 * (2, -3, 0, 0, 0, 0, 0, 0), o1 * (2, -3), 1e-30);
            OctonionAssert.AreEqual(o1 * (2, -3, 5, -7, 0, 0, 0, 0), o1 * (2, -3, 5, -7), 1e-30);

            OctonionAssert.AreEqual((2, 0, 0, 0, 0, 0, 0, 0) * o1, 2 * o1, 1e-30);
            OctonionAssert.AreEqual((2, 0, 0, 0, 0, 0, 0, 0) * o1, (ddouble)2 * o1, 1e-30);
            OctonionAssert.AreEqual((2, -3, 0, 0, 0, 0, 0, 0) * o1, (2, -3) * o1, 1e-30);
            OctonionAssert.AreEqual((2, -3, 5, -7, 0, 0, 0, 0) * o1, (2, -3, 5, -7) * o1, 1e-30);
        }

        [TestMethod()]
        public void DivTest() {
            Octonion o1 = (2, 3, 5, 7, 11, 13, 17, 19);
            Octonion o2 = (1, 4, 9, 16, 25, 36, 49, 64);
            Octonion o3 = (1, 8, 27, 64, 125, 216, 343, 512);
            Octonion o4 = (2, -3, 5, -7, 11, -13, 17, -19);
            Octonion o5 = (2e250, -3e250, 5e250, -7e250, 11e250, -13e250, 17e250, -19e250);
            Octonion o6 = (2e-250, -3e-250, 5e-250, -7e-250, 11e-250, -13e-250, 17e-250, -19e-250);
            Octonion o7 = (2e250, -3e250, 5e250, -7e250, 11e-250, -13e-250, 17e-250, -19e-250);

            OctonionAssert.AreEqual(o1, (o1 / o2) * o2, 1e-30);
            OctonionAssert.AreEqual(o1, (o1 / o3) * o3, 1e-30);
            OctonionAssert.AreEqual(o1, (o1 / o4) * o4, 1e-30);
            OctonionAssert.AreEqual(1d, o5 / o5, 1e-30);
            OctonionAssert.AreEqual(1d, o6 / o6, 1e-30);
            OctonionAssert.AreEqual(1d, o7 / o7, 1e-30);

            OctonionAssert.AreEqual(o1 / (2, 0, 0, 0, 0, 0, 0, 0), o1 / 2, 1e-30);
            OctonionAssert.AreEqual(o1 / (2, 0, 0, 0, 0, 0, 0, 0), o1 / (ddouble)2, 1e-30);
            OctonionAssert.AreEqual(o1 / (2, -3, 0, 0, 0, 0, 0, 0), o1 / (2, -3), 1e-30);
            OctonionAssert.AreEqual(o1 / (2, -3, 5, -7, 0, 0, 0, 0), o1 / (2, -3, 5, -7), 1e-30);

            OctonionAssert.AreEqual((2, 0, 0, 0, 0, 0, 0, 0) / o1, 2 / o1, 1e-30);
            OctonionAssert.AreEqual((2, 0, 0, 0, 0, 0, 0, 0) / o1, (ddouble)2 / o1, 1e-30);
            OctonionAssert.AreEqual((2, -3, 0, 0, 0, 0, 0, 0) / o1, (2, -3) / o1, 1e-30);
            OctonionAssert.AreEqual((2, -3, 5, -7, 0, 0, 0, 0) / o1, (2, -3, 5, -7) / o1, 1e-30);
        }


        [TestMethod()]
        public void DivAvoidsIntermediateOverflowTest() {
            double large = double.ScaleB(1d, 1023);
            ddouble thirds = 2d / (ddouble)3d;
            Octonion b = (0.75, 0, 0, 0, 0, 0, 0, 0.75);
            Octonion expected = (thirds, 0, 0, 0, 0, 0, 0, -thirds);

            OctonionAssert.AreEqual(expected, (large / b) / large, 1e-29);
            OctonionAssert.AreEqual(expected, ((ddouble)large / b) / large, 1e-29);
            Octonion a = (large, 0, 0, 0, 0, 0, 0, 0);
            OctonionAssert.AreEqual(expected, (a / b) / large, 1e-29);
        }

        [TestMethod()]
        public void DivMixedTypesWithRealOrUnitDivisorTest() {
            Complex c = (2, 4), real = (2, 0);
            Quaternion q = (2, 4, 6, 8), realQuaternion = (2, 0, 0, 0);
            Octonion o = (2, 4, 6, 8, 10, 12, 14, 16), realOctonion = (2, 0, 0, 0, 0, 0, 0, 0);
            Octonion imaginaryOne = (0, 1, 0, 0, 0, 0, 0, 0);

            Assert.AreEqual((1, 2, 3, 4, 5, 6, 7, 8), o / real);
            Assert.AreEqual((1, 2, 3, 4, 5, 6, 7, 8), o / realQuaternion);
            Assert.AreEqual((1, 2, 0, 0, 0, 0, 0, 0), c / realOctonion);
            Assert.AreEqual((1, 2, 3, 4, 0, 0, 0, 0), q / realOctonion);
            Assert.AreEqual((4, -2, -8, 6, -12, 10, 16, -14), o / Complex.ImaginaryOne);
            Assert.AreEqual((4, -2, -8, 6, -12, 10, 16, -14), o / Quaternion.IOne);
            Assert.AreEqual((4, -2, 0, 0, 0, 0, 0, 0), c / imaginaryOne);
            Assert.AreEqual((4, -2, -8, 6, 0, 0, 0, 0), q / imaginaryOne);
            Assert.AreEqual((0, -2, 0, 0, 0, 0, 0, 0), 2d / imaginaryOne);
            Assert.AreEqual((0, -2, 0, 0, 0, 0, 0, 0), (ddouble)2d / imaginaryOne);
        }

        [TestMethod()]
        public void DivPreservesSmallComponentBesideLargeOneTest() {
            double large = double.ScaleB(1d, 1023);
            Octonion a = (large, 0, 0, 0, 0, 0, 0, double.Epsilon), b = (0, 0, 0, 0, 0, 0, 0, 1);

            Assert.AreEqual((double.Epsilon, 0, 0, 0, 0, 0, 0, -large), a / b);
        }

        [TestMethod()]
        public void DivPreservesSubnormalComponentsTest() {
            double epsilon = double.Epsilon;
            Octonion b = (1.5, 0, 0, 0, 0, 0, 0, 0.5);
            Octonion a = (double.Epsilon, 0, 0, 0, 0, 0, 0, 0);
            Octonion expected = (1, 0, 0, 0, 0, 0, 0, 0);

            Assert.AreEqual(a, epsilon / b);
            Assert.AreEqual(a, (ddouble)epsilon / b);
            Assert.AreEqual(expected, a / (ddouble)epsilon);
        }

        [TestMethod()]
        public void DivMixedTypesAvoidsOverflowTest() {
            double large = double.ScaleB(1d, 1023);
            Complex complex = (large, 0), complexDivisor = (0.75, 0.75);
            Quaternion quaternion = (large, 0, 0, 0), quaternionDivisor = (0.75, 0.75, 0, 0);
            Octonion octonion = (large, 0, 0, 0, 0, 0, 0, 0), octonionDivisor = (0.75, 0.75, 0, 0, 0, 0, 0, 0);
            ddouble thirds = 2d / (ddouble)3d;
            Octonion expected = (thirds, -thirds, 0, 0, 0, 0, 0, 0);

            OctonionAssert.AreEqual(expected, (octonion / complexDivisor) / large, 1e-29);
            OctonionAssert.AreEqual(expected, (complex / octonionDivisor) / large, 1e-29);
            OctonionAssert.AreEqual(expected, (octonion / quaternionDivisor) / large, 1e-29);
            OctonionAssert.AreEqual(expected, (quaternion / octonionDivisor) / large, 1e-29);
        }

        [TestMethod()]
        public void InverseTest() {
            Octonion o1 = (2, 3, 5, 7, 11, 13, 17, 19);
            Octonion o2 = (1, 4, 9, 16, 25, 36, 49, 64);
            Octonion o3 = (1, 8, 27, 64, 125, 216, 343, 512);
            Octonion o4 = (2, -3, 5, -7, 11, -13, 17, -19);
            Octonion o5 = (2e250, -3e250, 5e250, -7e250, 11e250, -13e250, 17e250, -19e250);
            Octonion o6 = (2e-250, -3e-250, 5e-250, -7e-250, 11e-250, -13e-250, 17e-250, -19e-250);
            Octonion o7 = (2e250, -3e250, 5e250, -7e250, 11e-250, -13e-250, 17e-250, -19e-250);

            OctonionAssert.AreEqual(1d, Octonion.Inverse(o2) * o2, 1e-30);
            OctonionAssert.AreEqual(1d, Octonion.Inverse(o3) * o3, 1e-30);
            OctonionAssert.AreEqual(1d, Octonion.Inverse(o4) * o4, 1e-30);
            OctonionAssert.AreEqual(1d, Octonion.Inverse(o5) * o5, 1e-30);
            OctonionAssert.AreEqual(1d, Octonion.Inverse(o6) * o6, 1e-30);
            OctonionAssert.AreEqual(1d, Octonion.Inverse(o7) * o7, 1e-30);

            OctonionAssert.AreEqual(1d, o2 * Octonion.Inverse(o2), 1e-30);
            OctonionAssert.AreEqual(1d, o3 * Octonion.Inverse(o3), 1e-30);
            OctonionAssert.AreEqual(1d, o4 * Octonion.Inverse(o4), 1e-30);
            OctonionAssert.AreEqual(1d, o5 * Octonion.Inverse(o5), 1e-30);
            OctonionAssert.AreEqual(1d, o6 * Octonion.Inverse(o6), 1e-30);
            OctonionAssert.AreEqual(1d, o7 * Octonion.Inverse(o7), 1e-30);
        }
    }
}
