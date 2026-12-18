using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;

namespace DoubleDoubleComplexTest {
    [TestClass]
    public class HighPrecisionValueTests {
        [TestMethod]
        public void ComplexParseAndFormatPreserveHighPrecisionComponents() {
            const string digits = "1.0000000000000000000000000000000000000000000000123";
            ComplexHP z = $"-2e-40i+{digits}";
            ComplexHP expected = (qdouble.Parse(digits), qdouble.Parse("-2e-40"));

            Assert.AreEqual(expected, z);
            Assert.AreEqual(expected.GetHashCode(), z.GetHashCode());
            Assert.AreNotEqual(z, (ComplexHP)(Complex)z);
            Assert.AreEqual(z, Parse<ComplexHP>(z.ToString()));
            Assert.AreEqual($"{z.R.ToString("e10")}{z.I.ToString("e10")}i", z.ToString("e10"));
            Assert.IsTrue(z != null);
            Assert.IsFalse(ComplexHP.TryParse("1i-2i", out _));
        }

        [TestMethod]
        public void QuaternionParseAndFormatPreserveVectorComponents() {
            QuaternionHP q = "-k+2e-3J-i+3";
            QuaternionHP expected = (3, -1, qdouble.Parse("2e-3"), -1);

            Assert.IsTrue(expected == q);
            Assert.AreEqual(expected.GetHashCode(), q.GetHashCode());
            Assert.AreEqual(expected, Parse<QuaternionHP>(q.ToString()));
            Assert.AreEqual(q, QuaternionHP.RealPart(q) + QuaternionHP.FromVector(q.Vector));
            Assert.IsTrue(QuaternionHP.IsNaN(QuaternionHP.NaN));
            Assert.IsFalse(QuaternionHP.TryParse("3+w", out _));
        }

        [TestMethod]
        public void OctanionParseAndFormatUseAllEightComponents() {
            OctanionHP o = "-8z+5w-2i+1+3j-4k-6x+7y";
            OctanionHP expected = (1, -2, 3, -4, 5, -6, 7, -8);

            Assert.IsTrue(expected == o);
            Assert.AreEqual(expected.GetHashCode(), o.GetHashCode());
            Assert.AreNotEqual(o, (OctanionHP)(1, -2, 3, -4, 5, -6, 7, 8));
            Assert.AreEqual(expected, Parse<OctanionHP>(o.ToString()));
            Assert.IsTrue(OctanionHP.IsInfinity(OctanionHP.Parse("Infinity")));
            Assert.IsFalse(OctanionHP.TryParse("1e-+2i", out _));
        }

        [TestMethod]
        public void ScalarAndHypercomplexConversionsRetainHighPrecision() {
            ComplexHP complex = long.MaxValue;
            Assert.IsTrue(complex.R == long.MaxValue);
            ComplexHP z = (qdouble.Pi, qdouble.E);
            QuaternionHP q = z;
            OctanionHP o = q;

            (qdouble r, qdouble i, qdouble j, qdouble k) components = q;
            Assert.AreEqual((z.R, z.I, qdouble.Zero, qdouble.Zero), components);
            Assert.AreEqual(z.R, o.R);
            Assert.AreEqual(z.I, o.I);
            Assert.IsTrue(qdouble.IsZero(o.Z));

            Assert.AreEqual(QuaternionHP.One, QuaternionHP.IOne * QuaternionHP.Inverse(QuaternionHP.IOne));
            OctanionHP basis = (0, 0, 0, 0, 0, 0, 0, 1);
            Assert.AreEqual(OctanionHP.One, basis * OctanionHP.Inverse(basis));
        }

        private static T Parse<T>(string value) where T : IParsable<T> =>
            T.Parse(value, CultureInfo.InvariantCulture);
    }
}
