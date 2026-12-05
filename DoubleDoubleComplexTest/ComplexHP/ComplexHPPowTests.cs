using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexHPPowTests {
        [TestMethod()]
        public void PowTest() {
            ComplexHP z = (2, -3);
            HighPrecisionAssert.AreEqual((32, 0), ComplexHP.Pow2((5, 0)));
            HighPrecisionAssert.AreEqual((-5, -12), ComplexHP.Pow(z, 2L));
            HighPrecisionAssert.AreEqual((-5, -12), ComplexHP.Pow(z, (qdouble)2d));
            HighPrecisionAssert.AreEqual((0, 2), ComplexHP.Pow((-4, 0), qdouble.Point5));
            HighPrecisionAssert.AreEqual(ComplexHP.One, ComplexHP.Pow(ComplexHP.ImaginaryOne, long.MinValue));
            HighPrecisionAssert.AreEqual(ComplexHP.Exp(z), ComplexHP.Pow(qdouble.E, z), 1e-60);
            HighPrecisionAssert.AreEqual(ComplexHP.One, ComplexHP.Pow(ComplexHP.Zero, ComplexHP.Zero));
        }
    }
}
