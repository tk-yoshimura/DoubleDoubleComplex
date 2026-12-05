using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class OctonionComparisonTests {
        [TestMethod()]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        [DataRow(4)]
        [DataRow(5)]
        [DataRow(6)]
        [DataRow(7)]
        public void ComponentPredicatesTest(int component) {
            ddouble[] parts = [0, 0, 0, 0, 0, 0, 0, 0];
            parts[component] = 1d;
            Octonion nonzero = new(parts[0], parts[1], parts[2], parts[3], parts[4], parts[5], parts[6], parts[7]);

            Assert.IsFalse(Octonion.IsZero(nonzero));
            Assert.IsTrue(Octonion.IsFinite(nonzero));
            Assert.IsTrue(nonzero != Octonion.Zero);
            Assert.IsFalse(Octonion.Zero.Equals((object)nonzero));

            parts[component] = ddouble.NaN;
            Octonion invalid = new(parts[0], parts[1], parts[2], parts[3], parts[4], parts[5], parts[6], parts[7]);
            Assert.IsTrue(Octonion.IsNaN(invalid));
            Assert.IsFalse(Octonion.IsFinite(invalid));
        }

        [TestMethod()]
        public void ObjectEqualityTest() {
            Octonion zero = (0, 0, 0, 0, 0, 0, 0, 0);

            Assert.IsTrue(Octonion.Zero.Equals((object)zero));
            Assert.IsFalse(Octonion.Zero.Equals((object)null));
            Assert.IsFalse(Octonion.Zero.Equals((object)"0"));
        }
    }
}
