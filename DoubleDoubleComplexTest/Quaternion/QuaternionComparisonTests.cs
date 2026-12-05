using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class QuaternionComparisonTests {
        [TestMethod()]
        [DataRow(0)]
        [DataRow(1)]
        [DataRow(2)]
        [DataRow(3)]
        public void ComponentPredicatesTest(int component) {
            ddouble[] parts = [0, 0, 0, 0];
            parts[component] = 1d;
            Quaternion nonzero = new(parts[0], parts[1], parts[2], parts[3]);

            Assert.IsFalse(Quaternion.IsZero(nonzero));
            Assert.IsTrue(Quaternion.IsFinite(nonzero));
            Assert.IsTrue(nonzero != Quaternion.Zero);
            Assert.IsFalse(Quaternion.Zero.Equals((object)nonzero));

            parts[component] = ddouble.NaN;
            Quaternion invalid = new(parts[0], parts[1], parts[2], parts[3]);
            Assert.IsTrue(Quaternion.IsNaN(invalid));
            Assert.IsFalse(Quaternion.IsFinite(invalid));
        }

        [TestMethod()]
        public void ObjectEqualityTest() {
            Quaternion zero = (0, 0, 0, 0);

            Assert.IsTrue(Quaternion.Zero.Equals((object)zero));
            Assert.IsFalse(Quaternion.Zero.Equals((object)null));
            Assert.IsFalse(Quaternion.Zero.Equals((object)"0"));
        }
    }
}
