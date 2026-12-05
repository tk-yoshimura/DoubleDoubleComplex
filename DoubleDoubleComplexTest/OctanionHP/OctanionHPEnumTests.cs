using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class OctanionHPEnumTests {
        [TestMethod()]
        public void SumAndAverageTest() {
            OctanionHP[] values = [(1, 2, 2, 2, 2, 2, 2, 0), (-2, 3, -4, 5, -6, 7, -8, 9)];
            int passes = 0;

            HighPrecisionAssert.AreEqual((-1, 5, -2, 7, -4, 9, -6, 9), values.Sum());
            HighPrecisionAssert.AreEqual((-0.5, 2.5, -1, 3.5, -2, 4.5, -3, 4.5), Values().Average());
            Assert.AreEqual(1, passes);

            IEnumerable<OctanionHP> Values() {
                Assert.AreEqual(1, ++passes);
                foreach (OctanionHP value in values) {
                    yield return value;
                }
            }
        }

        [TestMethod()]
        public void EmptySequenceTest() {
            OctanionHP[] values = [];

            HighPrecisionAssert.AreEqual(OctanionHP.Zero, values.Sum());
            Assert.IsTrue(qdouble.IsNaN(values.Average().R));
        }

        [TestMethod()]
        public void ComponentsTest() {
            OctanionHP[] values = [(1, 2, 2, 2, 2, 2, 2, 0), (-2, 3, -4, 5, -6, 7, -8, 9)];

            CollectionAssert.AreEqual(new qdouble[] { 1, -2 }, values.R().ToArray());
            CollectionAssert.AreEqual(new qdouble[] { 2, 3 }, values.I().ToArray());
            CollectionAssert.AreEqual(new qdouble[] { 2, -4 }, values.J().ToArray());
            CollectionAssert.AreEqual(new qdouble[] { 2, 5 }, values.K().ToArray());
            CollectionAssert.AreEqual(new qdouble[] { 2, -6 }, values.W().ToArray());
            CollectionAssert.AreEqual(new qdouble[] { 2, 7 }, values.X().ToArray());
            CollectionAssert.AreEqual(new qdouble[] { 2, -8 }, values.Y().ToArray());
            CollectionAssert.AreEqual(new qdouble[] { 0, 9 }, values.Z().ToArray());
        }

        [TestMethod()]
        public void NormTest() {
            OctanionHP[] values = [(1, 2, 2, 2, 2, 2, 2, 0), (-2, 3, -4, 5, -6, 7, -8, 9)];
            qdouble[] norms = values.Norm().ToArray();

            CollectionAssert.AreEqual(new qdouble[] { 25, 284 }, values.SquareNorm().ToArray());
            Assert.IsTrue(qdouble.Abs(norms[0] - qdouble.Sqrt(25d)) < 1e-60);
            Assert.IsTrue(qdouble.Abs(norms[1] - qdouble.Sqrt(284d)) < 1e-60);
            CollectionAssert.AreEqual(norms, values.Magnitude().ToArray());
        }

        [TestMethod()]
        public void ConjugateAndNormalTest() {
            OctanionHP[] values = [(1, 2, 2, 2, 2, 2, 2, 0), (-2, 3, -4, 5, -6, 7, -8, 9)];
            OctanionHP[] conjugates = values.Conjugate().ToArray();
            OctanionHP[] normalized = values.Normal().ToArray();

            HighPrecisionAssert.AreEqual((1, -2, -2, -2, -2, -2, -2, 0), conjugates[0]);
            HighPrecisionAssert.AreEqual((-2, -3, 4, -5, 6, -7, 8, -9), conjugates[1]);
            HighPrecisionAssert.AreEqual(values[0], normalized[0] * values[0].Norm, 1e-60);
            HighPrecisionAssert.AreEqual(values[1], normalized[1] * values[1].Norm, 1e-60);
        }

        [TestMethod()]
        public void NormalWithOverflowingNormTest() {
            OctanionHP[] values = [OctanionHP.Ldexp((3, 0, 0, 0, 0, 0, 0, 3), 1022)];

            Assert.IsTrue(qdouble.IsPositiveInfinity(values.Norm().Single()));
            Assert.IsTrue(qdouble.Abs(values.Normal().Single().Norm - 1d) < 1e-60);
        }
    }
}
