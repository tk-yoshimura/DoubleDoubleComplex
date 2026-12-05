using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexHPSinhCoshTests {
        [TestMethod()]
        public void SinhCoshTest() {
            ComplexHP z = (-0.75, 0.25);
            ComplexHP s = ComplexHP.Sinh(z), c = ComplexHP.Cosh(z);

            HighPrecisionAssert.AreEqual(ComplexHP.One, c * c - s * s, 1e-60);
            HighPrecisionAssert.AreEqual(s / c, ComplexHP.Tanh(z), 1e-60);
            HighPrecisionAssert.AreEqual((1, 0), ComplexHP.Tanh((1000, 0.75)));
        }
    }
}
