using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexHPConversionTests {
        [TestMethod()]
        public void CastTest() {
            ddouble real = 1d + ddouble.Ldexp(ddouble.One, -54);
            qdouble increment = qdouble.Ldexp(qdouble.One, -150);
            Complex original = (real, -2 * real);
            ComplexHP widened = original;
            ComplexHP precise = (widened.R + increment, widened.I - increment);

            HighPrecisionAssert.AreEqual((real, -2 * real), widened);
            HighPrecisionAssert.AreEqual((2, 0), (ComplexHP)(qdouble)2);
            HighPrecisionAssert.AreEqual((increment, -increment), precise - original);
            Assert.AreEqual(original, (Complex)widened);
            Assert.AreEqual(original, (Complex)precise);
        }

        [TestMethod()]
        public void DeconstructTest() {
            ComplexHP value = new(2, -3);
            (qdouble r, qdouble i) = value;

            Assert.AreEqual<qdouble>(2, r);
            Assert.AreEqual<qdouble>(-3, i);
        }
    }
}
