using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexHPAsinAcosTests {
        [TestMethod()]
        public void InverseFunctionTest() {
            foreach (ComplexHP z in new[] { (-1.5, -0.75), (-0.625, 0.25), (0.5, -0.75), (1.25, 0.125) }) {
                HighPrecisionAssert.AreEqual(z, ComplexHP.Sin(ComplexHP.Asin(z)), 1e-59);
                HighPrecisionAssert.AreEqual(z, ComplexHP.Cos(ComplexHP.Acos(z)), 1e-59);
                HighPrecisionAssert.AreEqual(z, ComplexHP.Tan(ComplexHP.Atan(z)), 1e-59);
            }
        }

        [TestMethod()]
        public void InverseBranchCutTest() {
            qdouble halfPi = qdouble.Ldexp(qdouble.Pi, -1);
            qdouble acosh2 = qdouble.Log(2d + qdouble.Sqrt(3d));

            HighPrecisionAssert.AreEqual((halfPi, acosh2), ComplexHP.Asin((2, 0)), 1e-60);
            HighPrecisionAssert.AreEqual((halfPi, -acosh2), ComplexHP.Asin((2, -0d)), 1e-60);
            HighPrecisionAssert.AreEqual((0, -acosh2), ComplexHP.Acos((2, 0)), 1e-60);
        }

        [TestMethod()]
        public void InverseNearBranchPointTest() {
            qdouble small = qdouble.Ldexp(qdouble.One, -300);
            qdouble relative = ComplexHP.Asin((1, small)).I / qdouble.Sqrt(small);

            Assert.IsTrue(qdouble.Abs(relative - 1d) < 1e-60);
        }
    }
}
