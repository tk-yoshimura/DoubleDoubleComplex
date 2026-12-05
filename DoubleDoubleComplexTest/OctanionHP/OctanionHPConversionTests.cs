using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class OctanionHPConversionTests {
        [TestMethod()]
        public void CastTest() {
            ddouble real = 1d + ddouble.Ldexp(ddouble.One, -54);
            qdouble increment = qdouble.Ldexp(qdouble.One, -150);
            Octonion original = (real, -2 * real, 3 * real, -4 * real, 5 * real, -6 * real, 7 * real, -8 * real);
            OctanionHP widened = original;
            OctanionHP precise = (widened.R + increment, widened.I - increment, widened.J + increment, widened.K - increment,
                                  widened.W + increment, widened.X - increment, widened.Y + increment, widened.Z - increment);

            HighPrecisionAssert.AreEqual((real, -2 * real, 3 * real, -4 * real, 5 * real, -6 * real, 7 * real, -8 * real), widened);
            HighPrecisionAssert.AreEqual((2, 0, 0, 0, 0, 0, 0, 0), (OctanionHP)(qdouble)2);
            HighPrecisionAssert.AreEqual((increment, -increment, increment, -increment, increment, -increment, increment, -increment),
                                         precise - original);
            Assert.AreEqual(original, (Octonion)widened);
            Assert.AreEqual(original, (Octonion)precise);
        }

        [TestMethod()]
        public void DeconstructTest() {
            OctanionHP value = new(2, -3, 5, -7, 11, -13, 17, -19);
            (qdouble r, qdouble i, qdouble j, qdouble k, qdouble w, qdouble x, qdouble y, qdouble z) = value;

            Assert.AreEqual<qdouble>(2, r);
            Assert.AreEqual<qdouble>(-3, i);
            Assert.AreEqual<qdouble>(5, j);
            Assert.AreEqual<qdouble>(-7, k);
            Assert.AreEqual<qdouble>(11, w);
            Assert.AreEqual<qdouble>(-13, x);
            Assert.AreEqual<qdouble>(17, y);
            Assert.AreEqual<qdouble>(-19, z);
        }
    }
}
