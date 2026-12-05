using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class OctanionHPNormTests {
        [TestMethod()]
        public void ZeroNormAndNormalTest() {
            Assert.IsTrue(qdouble.IsZero(OctanionHP.Zero.Norm));
            OctanionHP normalized = OctanionHP.Zero.Normal;

            Assert.IsTrue(qdouble.IsNaN(normalized.R));
            Assert.IsTrue(qdouble.IsNaN(normalized.I));
            Assert.IsTrue(qdouble.IsNaN(normalized.J));
            Assert.IsTrue(qdouble.IsNaN(normalized.K));
            Assert.IsTrue(qdouble.IsNaN(normalized.W));
            Assert.IsTrue(qdouble.IsNaN(normalized.X));
            Assert.IsTrue(qdouble.IsNaN(normalized.Y));
            Assert.IsTrue(qdouble.IsNaN(normalized.Z));
        }

        [TestMethod()]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(4)]
        [DataRow(5)]
        [DataRow(6)]
        [DataRow(7)]
        public void NormWithInfiniteComponentTest(int component) {
            qdouble[] parts = [0, 0, 0, 0, 0, 0, 0, 0];
            parts[component] = qdouble.NegativeInfinity;
            OctanionHP value = new(parts[0], parts[1], parts[2], parts[3], parts[4], parts[5], parts[6], parts[7]);

            Assert.IsTrue(qdouble.IsPositiveInfinity(value.Norm));

            OctanionHP normalized = value.Normal;
            qdouble[] normalizedParts = [normalized.R, normalized.I, normalized.J, normalized.K, normalized.W, normalized.X, normalized.Y, normalized.Z];
            Assert.IsTrue(qdouble.IsNaN(normalizedParts[component]));
            for (int i = 0; i < normalizedParts.Length; i++) {
                if (i != component) {
                    Assert.IsTrue(qdouble.IsZero(normalizedParts[i]));
                }
            }
        }

        [TestMethod()]
        public void NormWithNaNAndInfinityTest() {
            OctanionHP invalid = (qdouble.NaN, 0, 0, 0, 0, 0, 0, 0);
            OctanionHP unbounded = (qdouble.NaN, 0, 0, 0, 0, 0, 0, qdouble.PositiveInfinity);

            Assert.IsTrue(qdouble.IsNaN(invalid.Norm));
            Assert.IsTrue(qdouble.IsNaN(invalid.Normal.R));
            Assert.IsTrue(qdouble.IsPositiveInfinity(unbounded.Norm));
        }
    }
}
