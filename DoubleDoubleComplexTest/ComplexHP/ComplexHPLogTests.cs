using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexHPLogTests {
        [TestMethod()]
        public void LogTest() {
            HighPrecisionAssert.AreEqual((3, 0), ComplexHP.Log2((8, 0)), 1e-60);
            HighPrecisionAssert.AreEqual((2, 0), ComplexHP.Log10((100, 0)), 1e-60);
            HighPrecisionAssert.AreEqual((3, 0), ComplexHP.Log((27, 0), 3d), 1e-60);
            HighPrecisionAssert.AreEqual((qdouble.Ln2, qdouble.Pi), ComplexHP.Log((-2, 0)), 1e-60);
            HighPrecisionAssert.AreEqual((qdouble.Ln2, -qdouble.Pi), ComplexHP.Log((-2, -0d)), 1e-60);

            qdouble small = qdouble.Ldexp(qdouble.One, -150);
            qdouble real = ComplexHP.Log((1, small)).R;
            Assert.IsTrue(qdouble.Abs(qdouble.Ldexp(real, 301) - 1d) < 1e-60);
        }

        [TestMethod()]
        public void Log1pSmallArgumentTest() {
            qdouble small = qdouble.Ldexp(qdouble.One, -300);
            ComplexHP value = ComplexHP.Log1p((small, -small));

            HighPrecisionAssert.AreEqual((1, -1), value / small, 1e-60);
        }

        [TestMethod()]
        public void LogWithOverflowingNormTest() {
            ComplexHP z = ComplexHP.Ldexp((3, 3), 1022);
            Assert.IsTrue(qdouble.IsPositiveInfinity(z.Norm));

            qdouble real = qdouble.Ldexp(qdouble.Log(18d), -1) + 1022d * qdouble.Ln2;
            HighPrecisionAssert.AreEqual((real, qdouble.Ldexp(qdouble.Pi, -2)), ComplexHP.Log(z), 1e-58);
        }
    }
}
