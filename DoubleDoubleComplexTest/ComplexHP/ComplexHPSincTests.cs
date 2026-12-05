using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexHPSincTests {
        [TestMethod()]
        public void SincTest() {
            HighPrecisionAssert.AreEqual(ComplexHP.One, ComplexHP.Sinc(ComplexHP.Zero));
            HighPrecisionAssert.AreEqual(ComplexHP.Zero, ComplexHP.Sinc(ComplexHP.One));
            HighPrecisionAssert.AreEqual(ComplexHP.One, ComplexHP.Sinhc(ComplexHP.Zero));

            ComplexHP z = (0.25, -0.125);
            HighPrecisionAssert.AreEqual(ComplexHP.Sin(z), ComplexHP.Sinc(z, normalized: false) * z, 1e-60);
            HighPrecisionAssert.AreEqual(ComplexHP.Sinh(z), ComplexHP.Sinhc(z) * z, 1e-60);
        }
    }
}
