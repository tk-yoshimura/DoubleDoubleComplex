using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexHPRootTests {
        [TestMethod()]
        public void SqrtSpecialValuesTest() {
            ComplexHP positive = ComplexHP.Sqrt((double.PositiveInfinity, -1));
            Assert.IsTrue(qdouble.IsPositiveInfinity(positive.R));
            Assert.IsTrue(qdouble.IsMinusZero(positive.I));

            ComplexHP negative = ComplexHP.Sqrt((double.NegativeInfinity, -0d));
            Assert.IsTrue(qdouble.IsZero(negative.R));
            Assert.IsTrue(qdouble.IsNegativeInfinity(negative.I));

            ComplexHP imaginary = ComplexHP.Sqrt((double.NaN, double.NegativeInfinity));
            Assert.IsTrue(qdouble.IsPositiveInfinity(imaginary.R));
            Assert.IsTrue(qdouble.IsNegativeInfinity(imaginary.I));
            Assert.IsTrue(ComplexHP.IsNaN(ComplexHP.Sqrt((double.NaN, 1))));
            Assert.IsTrue(qdouble.IsMinusZero(ComplexHP.Sqrt((0, -0d)).I));
        }

        [TestMethod()]
        public void RootNDegreeAndDomainTest() {
            Assert.IsTrue(ComplexHP.IsNaN(ComplexHP.RootN((3, 4), 0)));
            Assert.IsTrue(ComplexHP.IsNaN(ComplexHP.RootN((double.PositiveInfinity, 1), 3)));
            HighPrecisionAssert.AreEqual((3, 4), ComplexHP.RootN((3, 4), 1));
            HighPrecisionAssert.AreEqual((2, 1), ComplexHP.RootN((3, 4), 2), 1e-60);
            HighPrecisionAssert.AreEqual((2, 0), ComplexHP.RootN((16, 0), 4), 1e-60);
        }

        [TestMethod()]
        public void CbrtWithOverflowingNormTest() {
            ComplexHP value = (1.5, 1.5);
            ComplexHP large = ComplexHP.Ldexp(value, 1023);

            Assert.IsTrue(qdouble.IsPositiveInfinity(large.Norm));
            HighPrecisionAssert.AreEqual(ComplexHP.Cbrt(value), ComplexHP.Ldexp(ComplexHP.Cbrt(large), -341), 1e-58);
        }

        [TestMethod()]
        public void RootTest() {
            HighPrecisionAssert.AreEqual((2, 1), ComplexHP.Sqrt((3, 4)), 1e-60);
            HighPrecisionAssert.AreEqual((0, 2), ComplexHP.Sqrt((-4, 0)));
            HighPrecisionAssert.AreEqual((0, -2), ComplexHP.Sqrt((-4, -0d)));
            HighPrecisionAssert.AreEqual((qdouble.SinPi(1d / (qdouble)3d) * 2d, 1), ComplexHP.Cbrt((0, 8)), 1e-60);
            HighPrecisionAssert.AreEqual((0, -0.5), ComplexHP.RootN((-4, 0), -2), 1e-60);
            Assert.IsTrue(ComplexHP.IsNaN(ComplexHP.RootN((3, 4), 0)));

            ComplexHP z = (2, -3);
            HighPrecisionAssert.AreEqual(z, ComplexHP.Pow(ComplexHP.RootN(z, 5), 5L), 1e-60);
        }

        [TestMethod()]
        public void RootWithOverflowingNormTest() {
            ComplexHP z = ComplexHP.Ldexp((3, 3), 1022);
            Assert.IsTrue(qdouble.IsPositiveInfinity(z.Norm));

            HighPrecisionAssert.AreEqual(ComplexHP.Sqrt((3, 3)), ComplexHP.Ldexp(ComplexHP.Sqrt(z), -511), 1e-60);
        }
    }
}
