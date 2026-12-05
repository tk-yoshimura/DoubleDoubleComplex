using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexHPAsinhAcoshTests {
        [TestMethod()]
        public void AtanhSpecialArgumentsTest() {
            Assert.IsTrue(ComplexHP.IsNaN(ComplexHP.Atanh((double.NaN, 1))));
            Assert.IsTrue(qdouble.IsPositiveInfinity(ComplexHP.Atanh((1, 0)).R));
            Assert.IsTrue(qdouble.IsNegativeInfinity(ComplexHP.Atanh((-1, 0)).R));
        }

        [TestMethod()]
        public void AtanhRetainsSmallRealPartTest() {
            qdouble large = qdouble.Ldexp(qdouble.One, 700);
            ComplexHP value = ComplexHP.Atanh((large, 0));

            Assert.IsTrue(qdouble.Abs(value.R * large - 1d) < 1e-60);
            Assert.IsTrue(qdouble.Abs(value.I - qdouble.Ldexp(qdouble.Pi, -1)) < 1e-60);
        }

        [TestMethod()]
        public void InverseFunctionTest() {
            foreach (ComplexHP z in new[] { (-1.5, -0.75), (-0.625, 0.25), (0.5, -0.75), (1.25, 0.125) }) {
                HighPrecisionAssert.AreEqual(z, ComplexHP.Sinh(ComplexHP.Asinh(z)), 1e-59);
                HighPrecisionAssert.AreEqual(z, ComplexHP.Cosh(ComplexHP.Acosh(z)), 1e-59);
                HighPrecisionAssert.AreEqual(z, ComplexHP.Tanh(ComplexHP.Atanh(z)), 1e-59);
            }
        }

        [TestMethod()]
        public void InverseBranchCutTest() {
            qdouble halfPi = qdouble.Ldexp(qdouble.Pi, -1);
            qdouble acosh2 = qdouble.Log(2d + qdouble.Sqrt(3d));
            qdouble halfLog3 = qdouble.Ldexp(qdouble.Log(3d), -1);

            HighPrecisionAssert.AreEqual((acosh2, -qdouble.Pi), ComplexHP.Acosh((-2, -0d)), 1e-60);
            HighPrecisionAssert.AreEqual((halfLog3, halfPi), ComplexHP.Atanh((2, 0)), 1e-60);
            HighPrecisionAssert.AreEqual((halfLog3, -halfPi), ComplexHP.Atanh((2, -0d)), 1e-60);
            Assert.IsTrue(qdouble.IsPositiveInfinity(ComplexHP.Atanh((1, 0)).R));
        }
    }
}
