using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexHPEnumTests {
        [TestMethod()]
        public void SumAndAverageTest() {
            ComplexHP[] values = [(3, 4), (-5, 12)];
            int passes = 0;

            HighPrecisionAssert.AreEqual((-2, 16), values.Sum());
            HighPrecisionAssert.AreEqual((-1, 8), Values().Average());
            Assert.AreEqual(1, passes);

            IEnumerable<ComplexHP> Values() {
                Assert.AreEqual(1, ++passes);
                foreach (ComplexHP value in values) {
                    yield return value;
                }
            }
        }

        [TestMethod()]
        public void EmptySequenceTest() {
            ComplexHP[] values = [];

            HighPrecisionAssert.AreEqual(ComplexHP.Zero, values.Sum());
            Assert.IsTrue(qdouble.IsNaN(values.Average().R));
        }

        [TestMethod()]
        public void ComponentsTest() {
            ComplexHP[] values = [(3, 4), (-5, 12)];

            CollectionAssert.AreEqual(new qdouble[] { 3, -5 }, values.R().ToArray());
            CollectionAssert.AreEqual(new qdouble[] { 4, 12 }, values.I().ToArray());
        }

        [TestMethod()]
        public void NormTest() {
            ComplexHP[] values = [(3, 4), (-5, 12)];
            qdouble[] norms = values.Norm().ToArray();

            CollectionAssert.AreEqual(new qdouble[] { 25, 169 }, values.SquareNorm().ToArray());
            Assert.IsTrue(qdouble.Abs(norms[0] - qdouble.Sqrt(25d)) < 1e-60);
            Assert.IsTrue(qdouble.Abs(norms[1] - qdouble.Sqrt(169d)) < 1e-60);
            CollectionAssert.AreEqual(norms, values.Magnitude().ToArray());
            CollectionAssert.AreEqual(new qdouble[] { qdouble.Atan2(4, 3), qdouble.Atan2(12, -5) }, values.Phase().ToArray());
        }

        [TestMethod()]
        public void ConjugateAndNormalTest() {
            ComplexHP[] values = [(3, 4), (-5, 12)];
            ComplexHP[] conjugates = values.Conjugate().ToArray();
            ComplexHP[] normalized = values.Normal().ToArray();

            HighPrecisionAssert.AreEqual((3, -4), conjugates[0]);
            HighPrecisionAssert.AreEqual((-5, -12), conjugates[1]);
            HighPrecisionAssert.AreEqual(values[0], normalized[0] * values[0].Norm, 1e-60);
            HighPrecisionAssert.AreEqual(values[1], normalized[1] * values[1].Norm, 1e-60);
        }

        [TestMethod()]
        public void SumPreservesHighPrecisionComponentsTest() {
            ddouble real = 1d + ddouble.Ldexp(ddouble.One, -54);
            qdouble residual = qdouble.Ldexp(qdouble.One, -150);
            ComplexHP[] values = [(real + residual, 1), (-real, -1)];

            HighPrecisionAssert.AreEqual((residual, 0), values.Sum());
            HighPrecisionAssert.AreEqual((residual / 2d, 0), values.Average());
        }

        [TestMethod()]
        public void ComponentsAreEnumeratedLazilyTest() {
            int items = 0;
            IEnumerable<qdouble> components = Values().R();

            Assert.AreEqual(0, items);
            CollectionAssert.AreEqual(new qdouble[] { 3, -5 }, components.ToArray());
            Assert.AreEqual(2, items);

            IEnumerable<ComplexHP> Values() {
                items++;
                yield return (3, 4);
                items++;
                yield return (-5, 12);
            }
        }
    }
}
