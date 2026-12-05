using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexHPExpTests {
        [TestMethod()]
        public void ExpTest() {
            ComplexHP z = (2, -3);
            HighPrecisionAssert.AreEqual(z, ComplexHP.Exp(ComplexHP.Log(z)), 1e-60);
        }

        [TestMethod()]
        public void ExpWithOverflowingMagnitudeTest() {
            ComplexHP value = ComplexHP.Exp((710, qdouble.Ldexp(qdouble.Pi, -2)));
            qdouble component = qdouble.Exp(710d - qdouble.Ldexp(qdouble.Ln2, -1));

            Assert.IsTrue(ComplexHP.IsFinite(value));
            HighPrecisionAssert.AreEqual(ComplexHP.One + ComplexHP.ImaginaryOne, value / component, 1e-58);
        }
    }
}
