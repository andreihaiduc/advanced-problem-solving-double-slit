using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Double_Slit_Experiment;

namespace DoubleSlit.Tests
{
    [TestClass]
    public class MathsTests
    {
        // Abs

        [TestMethod]
        public void Abs_OfNegative()
        {
            Assert.AreEqual(5, Maths.Abs(-5));
        }

        [TestMethod]
        public void Abs_OfPositive()
        {
            Assert.AreEqual(5, Maths.Abs(5));
        }

        // Max si Min

        [TestMethod]
        public void Max_OfTwoNumbers()
        {
            Assert.AreEqual(7, Maths.Max(3, 7));
        }

        [TestMethod]
        public void Min_OfTwoNumbers()
        {
            Assert.AreEqual(3, Maths.Min(3, 7));
        }

        // Sin

        [TestMethod]
        public void Sin_OfZero()
        {
            Assert.AreEqual(0, Maths.Sin(0), 0.000001);
        }

        [TestMethod]
        public void Sin_OfTwo()
        {
            Assert.AreEqual(Math.Sin(2), Maths.Sin(2), 0.000001);
        }

        [TestMethod]
        public void Sin_OfNegativeNumber()
        {
            Assert.AreEqual(Math.Sin(-1.5), Maths.Sin(-1.5), 0.000001);
        }

        [TestMethod]
        public void Sin_OfBigNumber()
        {
            Assert.AreEqual(Math.Sin(100), Maths.Sin(100), 0.000001);
        }

        [TestMethod]
        public void Sin_OfNegativeNumberSmallerThanMinusPi()
        {
            Assert.AreEqual(Math.Sin(-4), Maths.Sin(-4), 0.000001);
        }

        // Cos

        [TestMethod]
        public void Cos_OfZero()
        {
            Assert.AreEqual(1, Maths.Cos(0), 0.000001);
        }

        [TestMethod]
        public void Cos_OfTwo()
        {
            Assert.AreEqual(Math.Cos(2), Maths.Cos(2), 0.000001);
        }

        [TestMethod]
        public void Cos_OfBigNumber()
        {
            Assert.AreEqual(Math.Cos(100), Maths.Cos(100), 0.000001);
        }

        // Sqrt

        [TestMethod]
        public void Sqrt_OfFour()
        {
            Assert.AreEqual(2, Maths.Sqrt(4), 0.000001);
        }

        [TestMethod]
        public void Sqrt_OfTwo()
        {
            Assert.AreEqual(Math.Sqrt(2), Maths.Sqrt(2), 0.000001);
        }

        [TestMethod]
        public void Sqrt_OfNumberSmallerThanOne()
        {
            Assert.AreEqual(0.5, Maths.Sqrt(0.25), 0.000001);
        }

        [TestMethod]
        public void Sqrt_OfZero()
        {
            Assert.AreEqual(0, Maths.Sqrt(0));
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Sqrt_OfNegativeNumber()
        {
            Maths.Sqrt(-9);
        }
    }
}