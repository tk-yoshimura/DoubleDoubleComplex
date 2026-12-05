using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexHPScalingTests {
        [TestMethod()]
        public void LdexpTest() {
            ComplexHP value = (2, -6);

            HighPrecisionAssert.AreEqual((8, -24), ComplexHP.Ldexp(value, 2));
            HighPrecisionAssert.AreEqual(value, ComplexHP.Ldexp(value, 0));
            HighPrecisionAssert.AreEqual((0.5, -1.5), ComplexHP.Ldexp(value, -2));
        }

        [TestMethod()]
        public void LdexpPrecisionTest() {
            ddouble real = 1d + ddouble.Ldexp(ddouble.One, -54);
            qdouble precise = real + qdouble.Ldexp(qdouble.One, -150);
            ComplexHP value = (precise, -precise);
            qdouble doubled = precise + precise;

            HighPrecisionAssert.AreEqual((doubled, -doubled), ComplexHP.Ldexp(value, 1));
        }

        [TestMethod()]
        public void LdexpSubnormalTest() {
            ComplexHP value = (double.Epsilon, -2 * double.Epsilon);
            ComplexHP scaled = ComplexHP.Ldexp(value, 1074);

            HighPrecisionAssert.AreEqual((1, -2), scaled);
            HighPrecisionAssert.AreEqual(value, ComplexHP.Ldexp(scaled, -1074));
        }
    }
}
