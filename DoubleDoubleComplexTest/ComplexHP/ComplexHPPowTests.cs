using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexHPPowTests {
        [TestMethod()]
        public void PowWithRealAndZeroOperandsTest() {
            HighPrecisionAssert.AreEqual((2, 0), ComplexHP.Pow((4, 0), (qdouble)0.5d), 1e-58);
            HighPrecisionAssert.AreEqual((0, 2), ComplexHP.Pow((-4, 0), (qdouble)0.5d), 1e-58);
            HighPrecisionAssert.AreEqual(ComplexHP.Sqrt((1, 1)), ComplexHP.Pow((1, 1), (qdouble)0.5d), 1e-58);
            HighPrecisionAssert.AreEqual((0.125, 0), ComplexHP.Pow((2, 0), -3L), 1e-58);
            HighPrecisionAssert.AreEqual((3, -4), ComplexHP.Pow((3, -4), 1L), 1e-58);
            HighPrecisionAssert.AreEqual(ComplexHP.One, ComplexHP.Pow((3, -4), 0L), 1e-58);
            HighPrecisionAssert.AreEqual(ComplexHP.Zero, ComplexHP.Pow(ComplexHP.Zero, (ComplexHP)(1, 1)), 1e-58);
            Assert.IsTrue(ComplexHP.IsNaN(ComplexHP.Pow(ComplexHP.Zero, (ComplexHP)(-1, 1))));
        }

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
