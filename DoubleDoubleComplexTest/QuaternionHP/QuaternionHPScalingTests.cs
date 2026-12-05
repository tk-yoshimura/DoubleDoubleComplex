using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class QuaternionHPScalingTests {
        [TestMethod()]
        public void LdexpTest() {
            QuaternionHP value = (2, 6, -3, 1);

            HighPrecisionAssert.AreEqual((8, 24, -12, 4), QuaternionHP.Ldexp(value, 2));
            HighPrecisionAssert.AreEqual(value, QuaternionHP.Ldexp(value, 0));
            HighPrecisionAssert.AreEqual((0.5, 1.5, -0.75, 0.25), QuaternionHP.Ldexp(value, -2));
        }

        [TestMethod()]
        public void LdexpSubnormalTest() {
            double eps = double.Epsilon;
            QuaternionHP value = (0, eps, -2 * eps, 3 * eps);
            QuaternionHP scaled = QuaternionHP.Ldexp(value, 1074);

            HighPrecisionAssert.AreEqual((0, 1, -2, 3), scaled);
            HighPrecisionAssert.AreEqual(value, QuaternionHP.Ldexp(scaled, -1074));
        }
    }
}
