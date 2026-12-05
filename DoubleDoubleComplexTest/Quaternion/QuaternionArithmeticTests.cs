using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DoubleDoubleComplexTests {
    using NQuaternion = System.Numerics.Quaternion;

    [TestClass()]
    public class QuaternionArithmeticTests {
        [TestMethod()]
        public void AddTest() {
            foreach (Quaternion a in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                foreach (Quaternion b in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                    Quaternion c = a + b;
                    NQuaternion nc = (NQuaternion)a + (NQuaternion)b;

                    QuaternionAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (Quaternion a in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                foreach (ddouble b in new[] { 1, 2, 3, 4, -1, -3, -5 }) {
                    Quaternion c = a + b;
                    NQuaternion nc = (NQuaternion)a + new NQuaternion(0, 0, 0, (float)b);

                    QuaternionAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (ddouble a in new[] { 1, 2, 3, 4, -1, -3, -5 }) {
                foreach (Quaternion b in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                    Quaternion c = a + b;
                    NQuaternion nc = new NQuaternion(0, 0, 0, (float)a) + (NQuaternion)b;

                    QuaternionAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (Quaternion a in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                foreach (double b in new[] { 1, 2, 3, 4, -1, -3, -5 }) {
                    Quaternion c = a + b;
                    NQuaternion nc = (NQuaternion)a + new NQuaternion(0, 0, 0, (float)b);

                    QuaternionAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (double a in new[] { 1, 2, 3, 4, -1, -3, -5 }) {
                foreach (Quaternion b in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                    Quaternion c = a + b;
                    NQuaternion nc = new NQuaternion(0, 0, 0, (float)a) + (NQuaternion)b;

                    QuaternionAssert.AreEqual(nc, c, 1e-7);
                }
            }
        }

        [TestMethod()]
        public void SubTest() {
            foreach (Quaternion a in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                foreach (Quaternion b in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                    Quaternion c = a - b;
                    NQuaternion nc = (NQuaternion)a - (NQuaternion)b;

                    QuaternionAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (Quaternion a in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                foreach (ddouble b in new[] { 1, 2, 3, 4, -1, -3, -5 }) {
                    Quaternion c = a - b;
                    NQuaternion nc = (NQuaternion)a - new NQuaternion(0, 0, 0, (float)b);

                    QuaternionAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (ddouble a in new[] { 1, 2, 3, 4, -1, -3, -5 }) {
                foreach (Quaternion b in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                    Quaternion c = a - b;
                    NQuaternion nc = new NQuaternion(0, 0, 0, (float)a) - (NQuaternion)b;

                    QuaternionAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (Quaternion a in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                foreach (double b in new[] { 1, 2, 3, 4, -1, -3, -5 }) {
                    Quaternion c = a - b;
                    NQuaternion nc = (NQuaternion)a - new NQuaternion(0, 0, 0, (float)b);

                    QuaternionAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (double a in new[] { 1, 2, 3, 4, -1, -3, -5 }) {
                foreach (Quaternion b in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                    Quaternion c = a - b;
                    NQuaternion nc = new NQuaternion(0, 0, 0, (float)a) - (NQuaternion)b;

                    QuaternionAssert.AreEqual(nc, c, 1e-7);
                }
            }
        }

        [TestMethod()]
        public void MulTest() {
            foreach (Quaternion a in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                foreach (Quaternion b in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                    Quaternion c = a * b;
                    NQuaternion nc = (NQuaternion)a * (NQuaternion)b;

                    QuaternionAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (Quaternion a in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                foreach (ddouble b in new[] { 1, 2, 3, 4, -1, -3, -5 }) {
                    Quaternion c = a * b;
                    NQuaternion nc = (NQuaternion)a * new NQuaternion(0, 0, 0, (float)b);

                    QuaternionAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (ddouble a in new[] { 1, 2, 3, 4, -1, -3, -5 }) {
                foreach (Quaternion b in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                    Quaternion c = a * b;
                    NQuaternion nc = new NQuaternion(0, 0, 0, (float)a) * (NQuaternion)b;

                    QuaternionAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (Quaternion a in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                foreach (double b in new[] { 1, 2, 3, 4, -1, -3, -5 }) {
                    Quaternion c = a * b;
                    NQuaternion nc = (NQuaternion)a * new NQuaternion(0, 0, 0, (float)b);

                    QuaternionAssert.AreEqual(nc, c, 1e-7);
                }
            }

            foreach (double a in new[] { 1, 2, 3, 4, -1, -3, -5 }) {
                foreach (Quaternion b in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                    Quaternion c = a * b;
                    NQuaternion nc = new NQuaternion(0, 0, 0, (float)a) * (NQuaternion)b;

                    QuaternionAssert.AreEqual(nc, c, 1e-7);
                }
            }

            Quaternion q = (3, -9, 2, 4);

            QuaternionAssert.AreEqual(q * (2d, 0, 0, 0), q * 2, 1e-30);
            QuaternionAssert.AreEqual(q * (2d, -3, 0, 0), q * (2d, -3), 1e-30);
            QuaternionAssert.AreEqual(q * (2d, -3, 5, -7), q * (2d, -3, 5, -7), 1e-30);

            QuaternionAssert.AreEqual((2d, 0, 0, 0) * q, 2 * q, 1e-30);
            QuaternionAssert.AreEqual((2d, -3, 0, 0) * q, (2d, -3) * q, 1e-30);
            QuaternionAssert.AreEqual((2d, -3, 5, -7) * q, (2d, -3, 5, -7) * q, 1e-30);
        }

        [TestMethod()]
        public void DivTest() {
            foreach (Quaternion a in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                foreach (Quaternion b in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                    Quaternion c = a / b;
                    NQuaternion nc = (NQuaternion)a / (NQuaternion)b;

                    QuaternionAssert.AreEqual(nc, c, 1e-6);
                    QuaternionAssert.AreEqual(a, c * b, 1e-30);
                }
            }

            foreach (Quaternion a in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                foreach (ddouble b in new[] { 1, 2, 3, 4, -1, -3, -5 }) {
                    Quaternion c = a / b;
                    NQuaternion nc = (NQuaternion)a / new NQuaternion(0, 0, 0, (float)b);

                    QuaternionAssert.AreEqual(nc, c, 1e-6);
                }
            }

            foreach (ddouble a in new[] { 1, 2, 3, 4, -1, -3, -5 }) {
                foreach (Quaternion b in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                    Quaternion c = a / b;
                    NQuaternion nc = new NQuaternion(0, 0, 0, (float)a) / (NQuaternion)b;

                    QuaternionAssert.AreEqual(nc, c, 1e-6);
                }
            }

            foreach (Quaternion a in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                foreach (double b in new[] { 1, 2, 3, 4, -1, -3, -5 }) {
                    Quaternion c = a / b;
                    NQuaternion nc = (NQuaternion)a / new NQuaternion(0, 0, 0, (float)b);

                    QuaternionAssert.AreEqual(nc, c, 1e-6);
                }
            }

            foreach (double a in new[] { 1, 2, 3, 4, -1, -3, -5 }) {
                foreach (Quaternion b in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1) }) {
                    Quaternion c = a / b;
                    NQuaternion nc = new NQuaternion(0, 0, 0, (float)a) / (NQuaternion)b;

                    QuaternionAssert.AreEqual(nc, c, 1e-6);
                }
            }

            QuaternionAssert.AreEqual(new Quaternion(1, 2, 3, 4) / new Quaternion(5, 6, 7, 8), new Quaternion(1e200, 2e200, 3e200, 4e200) / new Quaternion(5e200, 6e200, 7e200, 8e200), 1e-7);
            QuaternionAssert.AreEqual(new Quaternion(1, 2, 3, 4) / new Quaternion(5, 6, 7, 8), new Quaternion(1e-200, 2e-200, 3e-200, 4e-200) / new Quaternion(5e-200, 6e-200, 7e-200, 8e-200), 1e-7);
            QuaternionAssert.AreEqual(3 / new Quaternion(5, 6, 7, 8), 3e200 / new Quaternion(5e200, 6e200, 7e200, 8e200), 1e-7);
            QuaternionAssert.AreEqual(3 / new Quaternion(5, 6, 7, 8), 3e-200 / new Quaternion(5e-200, 6e-200, 7e-200, 8e-200), 1e-7);

            Quaternion q = (3, -9, 2, 4);

            QuaternionAssert.AreEqual(q / (2d, 0, 0, 0), q / 2, 1e-30);
            QuaternionAssert.AreEqual(q / (2d, -3, 0, 0), q / (2, -3), 1e-30);
            QuaternionAssert.AreEqual(q / (2d, -3, 5, -7), q / (2d, -3, 5, -7), 1e-30);

            QuaternionAssert.AreEqual((2d, 0, 0, 0) / q, 2 / q, 1e-30);
            QuaternionAssert.AreEqual((2d, -3, 0, 0) / q, (2, -3) / q, 1e-30);
            QuaternionAssert.AreEqual((2d, -3, 5, -7) / q, (2d, -3, 5, -7) / q, 1e-30);
        }

        [TestMethod()]
        public void FromAxisAngleTest() {
            foreach ((double x, double y, double z) in new[] { (1, 2, 3), (2, -4, 5), (4, 2, 1) }) {
                foreach (double theta in new[] { 0.25, 0.5, 0.75 }) {

                    Quaternion c = Quaternion.FromAxisAngle((x, y, z), theta);
                    NQuaternion nc = NQuaternion.CreateFromAxisAngle(new System.Numerics.Vector3((float)x, (float)y, (float)z), (float)theta);

                    QuaternionAssert.AreEqual(nc, c, 1e-6);
                }
            }

            foreach ((double x, double y, double z) in new[] { (1, 2, 3), (2, -4, 5), (4, 2, 1) }) {
                foreach (double theta in new[] { 0.25, 0.5, 0.75 }) {

                    Quaternion c = Quaternion.FromAxisAnglePi((x, y, z), theta);
                    NQuaternion nc = NQuaternion.CreateFromAxisAngle(new System.Numerics.Vector3((float)x, (float)y, (float)z), (float)theta * float.Pi);

                    QuaternionAssert.AreEqual(nc, c, 1e-6);
                }
            }
        }

        [TestMethod()]
        public void FromYawPitchRollTest() {
            foreach ((double yaw, double pitch, double roll) in new[] { (1, 2, 3), (2, -4, 5), (4, 2, 1) }) {
                Quaternion c = Quaternion.FromYawPitchRoll(yaw, pitch, roll);
                NQuaternion nc = NQuaternion.CreateFromYawPitchRoll((float)yaw, (float)pitch, (float)roll);

                QuaternionAssert.AreEqual(nc, c, 1e-6);
            }

            foreach ((double yaw, double pitch, double roll) in new[] { (1, 2, 3), (2, -4, 5), (4, 2, 1) }) {
                Quaternion c = Quaternion.FromYawPitchRollPi(yaw, pitch, roll);
                NQuaternion nc = NQuaternion.CreateFromYawPitchRoll((float)yaw * float.Pi, (float)pitch * float.Pi, (float)roll * float.Pi);

                QuaternionAssert.AreEqual(nc, c, 1e-6);
            }
        }


        [TestMethod()]
        public void DivAvoidsIntermediateOverflowTest() {
            double large = double.ScaleB(1d, 1023);
            ddouble thirds = 2d / (ddouble)3d;
            Quaternion b = (0.75, 0, 0, 0.75);
            Quaternion expected = (thirds, 0, 0, -thirds);

            QuaternionAssert.AreEqual(expected, (large / b) / large, 1e-29);
            QuaternionAssert.AreEqual(expected, ((ddouble)large / b) / large, 1e-29);
            Quaternion a = (large, 0, 0, 0);
            QuaternionAssert.AreEqual(expected, (a / b) / large, 1e-29);
        }

        [TestMethod()]
        public void DivMixedTypesWithRealOrUnitDivisorTest() {
            Complex c = (2, 4), real = (2, 0);
            Quaternion q = (2, 4, 6, 8), realQuaternion = (2, 0, 0, 0);

            Assert.AreEqual((1, 2, 3, 4), q / real);
            Assert.AreEqual((1, 2, 0, 0), c / realQuaternion);
            Assert.AreEqual((4, -2, -8, 6), q / Complex.ImaginaryOne);
            Assert.AreEqual((4, -2, 0, 0), c / Quaternion.IOne);
            Assert.AreEqual((0, -2, 0, 0), 2d / Quaternion.IOne);
            Assert.AreEqual((0, -2, 0, 0), (ddouble)2d / Quaternion.IOne);
        }

        [TestMethod()]
        public void DivPreservesSmallComponentBesideLargeOneTest() {
            double large = double.ScaleB(1d, 1023);
            Quaternion a = (large, 0, 0, double.Epsilon), b = (0, 0, 0, 1);

            Assert.AreEqual((double.Epsilon, 0, 0, -large), a / b);
        }

        [TestMethod()]
        public void DivPreservesSubnormalComponentsTest() {
            double epsilon = double.Epsilon;
            Quaternion b = (1.5, 0, 0, 0.5);
            Quaternion a = (double.Epsilon, 0, 0, 0);
            Quaternion expected = (1, 0, 0, 0);

            Assert.AreEqual(a, epsilon / b);
            Assert.AreEqual(a, (ddouble)epsilon / b);
            Assert.AreEqual(expected, a / (ddouble)epsilon);
        }

        [TestMethod()]
        public void DivMixedTypesAvoidsOverflowTest() {
            double large = double.ScaleB(1d, 1023);
            Complex complex = (large, 0), complexDivisor = (0.75, 0.75);
            Quaternion quaternion = (large, 0, 0, 0), quaternionDivisor = (0.75, 0.75, 0, 0);
            ddouble thirds = 2d / (ddouble)3d;
            Quaternion expected = (thirds, -thirds, 0, 0);

            QuaternionAssert.AreEqual(expected, (quaternion / complexDivisor) / large, 1e-29);
            QuaternionAssert.AreEqual(expected, (complex / quaternionDivisor) / large, 1e-29);
        }

        [TestMethod()]
        public void InverseTest() {
            foreach (Quaternion q in new[] { (1, 2, 3, 4), (2, 5, -2, 6), (6, -3, 1, 2), (7, -4, 5, 1), (3, -9, 2, 4), (7, 1, -3, 2), (-3, 5, 2, -1), (1e200, 2e200, 3e200, 4e200), (1e-200, 2e-200, 3e-200, 4e-200) }) {
                Quaternion s = Quaternion.Inverse(q);

                QuaternionAssert.AreEqual(1, s * q, 1e-24);
            }
        }
    }
}
