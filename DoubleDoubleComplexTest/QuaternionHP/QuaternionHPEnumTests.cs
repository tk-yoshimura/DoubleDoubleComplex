using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class QuaternionHPEnumTests {
        [TestMethod()]
        public void SumAndAverageTest() {
            QuaternionHP[] values = [(1, 2, 2, 0), (-1, 2, -2, 4)];
            int passes = 0;

            HighPrecisionAssert.AreEqual((0, 4, 0, 4), values.Sum());
            HighPrecisionAssert.AreEqual((0, 2, 0, 2), Values().Average());
            Assert.AreEqual(1, passes);

            IEnumerable<QuaternionHP> Values() {
                Assert.AreEqual(1, ++passes);
                foreach (QuaternionHP value in values) {
                    yield return value;
                }
            }
        }

        [TestMethod()]
        public void EmptySequenceTest() {
            QuaternionHP[] values = [];

            HighPrecisionAssert.AreEqual(QuaternionHP.Zero, values.Sum());
            Assert.IsTrue(qdouble.IsNaN(values.Average().R));
        }

        [TestMethod()]
        public void ComponentsTest() {
            QuaternionHP[] values = [(1, 2, 2, 0), (-1, 2, -2, 4)];

            CollectionAssert.AreEqual(new qdouble[] { 1, -1 }, values.R().ToArray());
            CollectionAssert.AreEqual(new qdouble[] { 2, 2 }, values.I().ToArray());
            CollectionAssert.AreEqual(new qdouble[] { 2, -2 }, values.J().ToArray());
            CollectionAssert.AreEqual(new qdouble[] { 0, 4 }, values.K().ToArray());
        }

        [TestMethod()]
        public void NormTest() {
            QuaternionHP[] values = [(1, 2, 2, 0), (-1, 2, -2, 4)];
            qdouble[] norms = values.Norm().ToArray();

            CollectionAssert.AreEqual(new qdouble[] { 9, 25 }, values.SquareNorm().ToArray());
            Assert.IsTrue(qdouble.Abs(norms[0] - qdouble.Sqrt(9d)) < 1e-60);
            Assert.IsTrue(qdouble.Abs(norms[1] - qdouble.Sqrt(25d)) < 1e-60);
            CollectionAssert.AreEqual(norms, values.Magnitude().ToArray());
        }

        [TestMethod()]
        public void ConjugateAndNormalTest() {
            QuaternionHP[] values = [(1, 2, 2, 0), (-1, 2, -2, 4)];
            QuaternionHP[] conjugates = values.Conjugate().ToArray();
            QuaternionHP[] normalized = values.Normal().ToArray();

            HighPrecisionAssert.AreEqual((1, -2, -2, 0), conjugates[0]);
            HighPrecisionAssert.AreEqual((-1, -2, 2, -4), conjugates[1]);
            HighPrecisionAssert.AreEqual(values[0], normalized[0] * values[0].Norm, 1e-60);
            HighPrecisionAssert.AreEqual(values[1], normalized[1] * values[1].Norm, 1e-60);
        }

        [TestMethod()]
        public void NormalWithOverflowingNormTest() {
            QuaternionHP[] values = [QuaternionHP.Ldexp((3, 0, 0, 3), 1022)];

            Assert.IsTrue(qdouble.IsPositiveInfinity(values.Norm().Single()));
            Assert.IsTrue(qdouble.Abs(values.Normal().Single().Norm - 1d) < 1e-60);
        }
    }
}
