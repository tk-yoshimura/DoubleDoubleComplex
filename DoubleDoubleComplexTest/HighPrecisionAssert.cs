using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    internal static class HighPrecisionAssert {
        public static void AreEqual(ComplexHP expected, ComplexHP actual, qdouble delta = null) {
            AreEqual(expected.R, actual.R, delta, nameof(actual.R));
            AreEqual(expected.I, actual.I, delta, nameof(actual.I));
        }

        public static void AreEqual(QuaternionHP expected, QuaternionHP actual, qdouble delta = null) {
            AreEqual(expected.R, actual.R, delta, nameof(actual.R));
            AreEqual(expected.I, actual.I, delta, nameof(actual.I));
            AreEqual(expected.J, actual.J, delta, nameof(actual.J));
            AreEqual(expected.K, actual.K, delta, nameof(actual.K));
        }

        public static void AreEqual(OctanionHP expected, OctanionHP actual, qdouble delta = null) {
            AreEqual(expected.R, actual.R, delta, nameof(actual.R));
            AreEqual(expected.I, actual.I, delta, nameof(actual.I));
            AreEqual(expected.J, actual.J, delta, nameof(actual.J));
            AreEqual(expected.K, actual.K, delta, nameof(actual.K));
            AreEqual(expected.W, actual.W, delta, nameof(actual.W));
            AreEqual(expected.X, actual.X, delta, nameof(actual.X));
            AreEqual(expected.Y, actual.Y, delta, nameof(actual.Y));
            AreEqual(expected.Z, actual.Z, delta, nameof(actual.Z));
        }

        private static void AreEqual(qdouble expected, qdouble actual, qdouble delta, string component) {
            Assert.IsTrue(qdouble.Abs(expected - actual) <= (delta ?? qdouble.Zero),
                          $"{component} expected {expected}, actual {actual}.");
        }
    }
}
