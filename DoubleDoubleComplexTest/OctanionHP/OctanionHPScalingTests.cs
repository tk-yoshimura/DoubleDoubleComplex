using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class OctanionHPScalingTests {
        [TestMethod()]
        public void LdexpTest() {
            OctanionHP value = (2, 6, 3, 1, -2, -8, -7, 9);

            HighPrecisionAssert.AreEqual((8, 24, 12, 4, -8, -32, -28, 36), OctanionHP.Ldexp(value, 2));
            HighPrecisionAssert.AreEqual(value, OctanionHP.Ldexp(value, 0));
            HighPrecisionAssert.AreEqual((0.5, 1.5, 0.75, 0.25, -0.5, -2, -1.75, 2.25), OctanionHP.Ldexp(value, -2));
        }

        [TestMethod()]
        public void LdexpSubnormalTest() {
            double eps = double.Epsilon;
            OctanionHP value = (0, eps, -2 * eps, 3 * eps, -4 * eps, 5 * eps, -6 * eps, 7 * eps);
            OctanionHP scaled = OctanionHP.Ldexp(value, 1074);

            HighPrecisionAssert.AreEqual((0, 1, -2, 3, -4, 5, -6, 7), scaled);
            HighPrecisionAssert.AreEqual(value, OctanionHP.Ldexp(scaled, -1074));
        }
    }
}
