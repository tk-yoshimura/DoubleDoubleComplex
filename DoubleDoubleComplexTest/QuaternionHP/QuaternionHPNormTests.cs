using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class QuaternionHPNormTests {
        [TestMethod()]
        public void ZeroNormAndNormalTest() {
            Assert.IsTrue(qdouble.IsZero(QuaternionHP.Zero.Norm));
            QuaternionHP normalized = QuaternionHP.Zero.Normal;

            Assert.IsTrue(qdouble.IsNaN(normalized.R));
            Assert.IsTrue(qdouble.IsNaN(normalized.I));
            Assert.IsTrue(qdouble.IsNaN(normalized.J));
            Assert.IsTrue(qdouble.IsNaN(normalized.K));
        }

        [TestMethod()]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        public void NormWithInfiniteComponentTest(int component) {
            qdouble[] parts = [0, 0, 0, 0];
            parts[component] = qdouble.NegativeInfinity;
            QuaternionHP value = new(parts[0], parts[1], parts[2], parts[3]);

            Assert.IsTrue(qdouble.IsPositiveInfinity(value.Norm));

            QuaternionHP normalized = value.Normal;
            qdouble[] normalizedParts = [normalized.R, normalized.I, normalized.J, normalized.K];
            Assert.IsTrue(qdouble.IsNaN(normalizedParts[component]));
            for (int i = 0; i < normalizedParts.Length; i++) {
                if (i != component) {
                    Assert.IsTrue(qdouble.IsZero(normalizedParts[i]));
                }
            }
        }

        [TestMethod()]
        public void NormWithNaNAndInfinityTest() {
            QuaternionHP invalid = (qdouble.NaN, 0, 0, 0);
            QuaternionHP unbounded = (qdouble.NaN, 0, 0, qdouble.PositiveInfinity);

            Assert.IsTrue(qdouble.IsNaN(invalid.Norm));
            Assert.IsTrue(qdouble.IsNaN(invalid.Normal.R));
            Assert.IsTrue(qdouble.IsPositiveInfinity(unbounded.Norm));
        }
    }
}
