using ComplexBessel;
using DoubleDouble;
using DoubleDoubleComplex;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace DoubleDoubleComplexTests {
    [TestClass()]
    public class ComplexBesselBranchTests {
        [TestMethod()]
        [DataRow(0d, 1d, 0d)]
        [DataRow(0d, 1d, 1d)]
        [DataRow(0d, 8d, 1d)]
        [DataRow(0d, 3d, 9d)]
        [DataRow(0d, 12d, 9d)]
        [DataRow(0d, 64d, 2d)]
        [DataRow(1d, 0.25d, 0.25d)]
        [DataRow(1d, 8d, 1d)]
        [DataRow(1d, 12d, 9d)]
        [DataRow(2d, 0.5d, 0.5d)]
        [DataRow(2d, 8d, 1d)]
        [DataRow(2d, 12d, 9d)]
        [DataRow(4d, 0.5d, 0.5d)]
        [DataRow(-1d, -1d, 1d)]
        [DataRow(-2d, 8d, -1d)]
        [DataRow(-3.5d, 1d, 1d)]
        [DataRow(-2.5d, 10d, 1d)]
        [DataRow(0.00390625d, 0.25d, 0.25d)]
        [DataRow(0.99609375d, 0.5d, 0.5d)]
        [DataRow(2.00390625d, 0.5d, 0.5d)]
        [DataRow(1.00390625d, 1d, 7d)]
        [DataRow(17d, 1d, 1d)]
        [DataRow(17d, 16d, 8d)]
        [DataRow(-17.5d, 4d, 3d)]
        public void MatchesReferenceAcrossAlgorithmRegionsTest(double order, double real, double imaginary) {
            Complex z = (real, imaginary);

            AssertClose(BesselN4.BesselJ(order, (real, imaginary)).ToString(), Complex.BesselJ(order, z), "J");
            AssertClose(BesselN4.BesselY(order, (real, imaginary)).ToString(), Complex.BesselY(order, z), "Y");
            AssertClose(BesselN4.BesselI(order, (real, imaginary)).ToString(), Complex.BesselI(order, z), "I");
            AssertClose(BesselN4.BesselK(order, (real, imaginary)).ToString(), Complex.BesselK(order, z), "K");
            AssertClose(BesselN4.HankelH1(order, (real, imaginary)).ToString(), Complex.HankelH1(order, z), "H1");
            AssertClose(BesselN4.HankelH2(order, (real, imaginary)).ToString(), Complex.HankelH2(order, z), "H2");

            void AssertClose(Complex expected, Complex actual, string function) {
                ddouble error = (actual - expected).Norm / expected.Norm;
                Assert.IsTrue(error < 4e-27, $"{function}({order}, {z}), relative error {error}");
            }
        }

        [TestMethod()]
        public void BesselAtOriginTest() {
            Assert.AreEqual(Complex.One, Complex.BesselJ(0, Complex.Zero));
            Assert.AreEqual(Complex.One, Complex.BesselI(0, Complex.Zero));
            Assert.AreEqual(Complex.Zero, Complex.BesselJ(-1, Complex.Zero));
            Assert.AreEqual(Complex.Zero, Complex.BesselI(1, Complex.Zero));
            Assert.AreEqual((ddouble.PositiveInfinity, 0), Complex.BesselJ(-0.5, Complex.Zero));
            Assert.AreEqual((ddouble.PositiveInfinity, 0), Complex.BesselI(-0.5, Complex.Zero));
            Assert.AreEqual((ddouble.NegativeInfinity, 0), Complex.BesselY(0, Complex.Zero));
            Assert.AreEqual((ddouble.PositiveInfinity, 0), Complex.BesselK(0, Complex.Zero));
        }

        [TestMethod()]
        public void BesselNonFiniteArgumentTest() {
            Complex z = (1, double.PositiveInfinity);

            Assert.IsTrue(Complex.IsNaN(Complex.BesselJ(1, z)));
            Assert.IsTrue(Complex.IsNaN(Complex.BesselY(1, z)));
            Assert.IsTrue(Complex.IsNaN(Complex.BesselI(1, z)));
            Assert.IsTrue(Complex.IsNaN(Complex.BesselK(1, z)));
        }

        [TestMethod()]
        [DataRow(-257d)]
        [DataRow(257d)]
        [DataRow(double.NaN)]
        public void BesselRejectsUnsupportedOrderTest(double order) {
            Complex z = (1, 1);

            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Complex.BesselJ(order, z));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Complex.BesselY(order, z));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Complex.BesselI(order, z));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Complex.BesselK(order, z));
        }
    }
}
