using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexHPRootTests {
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
