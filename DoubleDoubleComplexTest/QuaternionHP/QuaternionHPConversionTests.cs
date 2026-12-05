using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class QuaternionHPConversionTests {
        [TestMethod()]
        public void CastTest() {
            ddouble real = 1d + ddouble.Ldexp(ddouble.One, -54);
            qdouble increment = qdouble.Ldexp(qdouble.One, -150);
            Quaternion original = (real, -2 * real, 3 * real, -4 * real);
            QuaternionHP widened = original;
            QuaternionHP precise = (widened.R + increment, widened.I - increment, widened.J + increment, widened.K - increment);

            HighPrecisionAssert.AreEqual((real, -2 * real, 3 * real, -4 * real), widened);
            HighPrecisionAssert.AreEqual((2, 0, 0, 0), (QuaternionHP)(qdouble)2);
            HighPrecisionAssert.AreEqual((-increment, increment, -increment, increment), original - precise);
            Assert.AreEqual(original, (Quaternion)widened);
            Assert.AreEqual(original, (Quaternion)precise);
        }

        [TestMethod()]
        public void DeconstructTest() {
            QuaternionHP value = new(2, -3, 5, -7);
            (qdouble r, qdouble i, qdouble j, qdouble k) = value;

            Assert.AreEqual<qdouble>(2, r);
            Assert.AreEqual<qdouble>(-3, i);
            Assert.AreEqual<qdouble>(5, j);
            Assert.AreEqual<qdouble>(-7, k);
        }
    }
}
