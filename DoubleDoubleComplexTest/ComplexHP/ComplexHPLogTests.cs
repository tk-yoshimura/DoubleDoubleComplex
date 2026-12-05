using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexHPLogTests {
        [TestMethod()]
        public void NonRealLogarithmBasesTest() {
            qdouble halfPi = qdouble.Ldexp(qdouble.Pi, -1);

            HighPrecisionAssert.AreEqual((0, halfPi / qdouble.Ln2), ComplexHP.Log2(ComplexHP.ImaginaryOne), 1e-58);
            HighPrecisionAssert.AreEqual((0, halfPi / qdouble.Log(10d)), ComplexHP.Log10(ComplexHP.ImaginaryOne), 1e-58);
        }

        [TestMethod()]
        public void LogAndLog1pSpecialValuesTest() {
            ComplexHP extreme = (qdouble.MaxValue, 0);

            HighPrecisionAssert.AreEqual(ComplexHP.Log(extreme), ComplexHP.Log1p(extreme), 1e-58);
            Assert.IsTrue(qdouble.IsPositiveInfinity(ComplexHP.Log((double.PositiveInfinity, 1)).R));
            Assert.IsTrue(qdouble.IsPositiveInfinity(ComplexHP.Log((double.NaN, double.PositiveInfinity)).R));
            Assert.IsTrue(qdouble.IsPositiveInfinity(ComplexHP.Log1p((double.PositiveInfinity, 0)).R));
            Assert.IsTrue(ComplexHP.IsNaN(ComplexHP.Log((double.NaN, 1))));
            Assert.IsTrue(ComplexHP.IsNaN(ComplexHP.Log((1, double.NaN))));
        }

        [TestMethod()]
        public void Log1pOutsideSmallArgumentRegionTest() {
            HighPrecisionAssert.AreEqual(ComplexHP.Log((2, 0.25)), ComplexHP.Log1p((1, 0.25)), 1e-60);
            HighPrecisionAssert.AreEqual(ComplexHP.Log((1.25, 1)), ComplexHP.Log1p((0.25, 1)), 1e-60);
        }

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
