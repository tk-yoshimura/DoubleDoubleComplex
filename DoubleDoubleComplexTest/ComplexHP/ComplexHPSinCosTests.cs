using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexHPSinCosTests {
        [TestMethod()]
        public void TanOnRealAxisTest() {
            HighPrecisionAssert.AreEqual((1, 0), ComplexHP.Tan((qdouble.Ldexp(qdouble.Pi, -2), 0)), 1e-60);
            Assert.IsTrue(qdouble.IsMinusZero(ComplexHP.Tan((0, -0d)).I));
        }

        [TestMethod()]
        public void SinWithOverflowingHyperbolicFactorsTest() {
            qdouble quarterPi = qdouble.Ldexp(qdouble.Pi, -2);
            qdouble component = qdouble.Exp(710.75d - 1.5d * qdouble.Ln2);

            HighPrecisionAssert.AreEqual((1, 1), ComplexHP.Sin((quarterPi, 710.75d)) / component, 1e-58);
            HighPrecisionAssert.AreEqual((1, -1), ComplexHP.Sin((quarterPi, -710.75d)) / component, 1e-58);
            Assert.IsTrue(qdouble.IsZero(ComplexHP.Sin((0, double.PositiveInfinity)).R));
        }

        [TestMethod()]
        public void SinCosTest() {
            ComplexHP z = (0.75, -0.25);
            ComplexHP s = ComplexHP.Sin(z), c = ComplexHP.Cos(z);

            HighPrecisionAssert.AreEqual(ComplexHP.One, s * s + c * c, 1e-60);
            HighPrecisionAssert.AreEqual(s / c, ComplexHP.Tan(z), 1e-60);
            HighPrecisionAssert.AreEqual((1, 0), ComplexHP.SinPi((0.5, 0)));
            HighPrecisionAssert.AreEqual((-1, 0), ComplexHP.CosPi((1, 0)));
            HighPrecisionAssert.AreEqual((1, 0), ComplexHP.TanPi((0.25, 0)), 1e-60);
            HighPrecisionAssert.AreEqual((0, 1), ComplexHP.Tan((0.75, 1000)));
        }

        [TestMethod()]
        public void TanPiNearPoleTest() {
            qdouble small = qdouble.Ldexp(qdouble.One, -300);
            ComplexHP value = ComplexHP.TanPi((0.5, small));

            HighPrecisionAssert.AreEqual((0, qdouble.RcpPi), value * small, 1e-60);
        }
    }
}
