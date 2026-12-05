using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexHPPolarTests {
        [TestMethod()]
        public void PolarTest() {
            ComplexHP z = (3, 4);

            Assert.AreEqual<qdouble>(25, z.SquareNorm);
            Assert.IsTrue(qdouble.Abs(5d - ComplexHP.Abs(z)) < 1e-60);
            HighPrecisionAssert.AreEqual((3, -4), ComplexHP.Conjugate(z));
            HighPrecisionAssert.AreEqual(z, ComplexHP.FromPolarCoordinates(z.Magnitude, z.Phase), 1e-60);
            HighPrecisionAssert.AreEqual((0, 1), ComplexHP.FromPhasePi(0.5d));
            HighPrecisionAssert.AreEqual((-5, 0), ComplexHP.FromPolarPi(5d, 1d));
            HighPrecisionAssert.AreEqual(z, z.Normal * z.Norm, 1e-60);
        }
    }
}
