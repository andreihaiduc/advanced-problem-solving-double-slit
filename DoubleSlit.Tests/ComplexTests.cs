using Microsoft.VisualStudio.TestTools.UnitTesting;
using Double_Slit_Experiment;

namespace DoubleSlit.Tests
{
    [TestClass]
    public class ComplexTests
    {
        [TestMethod]
        public void Constructor_SetsRealPart()
        {
            Complex z = new Complex(3, 4);
            Assert.AreEqual(3, z.Re);
        }

        [TestMethod]
        public void Constructor_SetsImaginaryPart()
        {
            Complex z = new Complex(3, 4);
            Assert.AreEqual(4, z.Im);
        }

        [TestMethod]
        public void Add_TwoNumbers()
        {
            // (1 + 2i) + (3 + 4i) = 4 + 6i
            Complex z = new Complex(1, 2) + new Complex(3, 4);
            Assert.AreEqual(4, z.Re);
            Assert.AreEqual(6, z.Im);
        }

        [TestMethod]
        public void Multiply_TwoNumbers()
        {
            // (1 + 2i) * (3 + 4i) = -5 + 10i
            Complex z = new Complex(1, 2) * new Complex(3, 4);
            Assert.AreEqual(-5, z.Re);
            Assert.AreEqual(10, z.Im);
        }

        [TestMethod]
        public void Multiply_ByRealNumber()
        {
            // 2 * (1 + 3i) = 2 + 6i
            Complex z = 2 * new Complex(1, 3);
            Assert.AreEqual(2, z.Re);
            Assert.AreEqual(6, z.Im);
        }

        [TestMethod]
        public void Divide_ByRealNumber()
        {
            // (4 + 6i) / 2 = 2 + 3i
            Complex z = new Complex(4, 6) / 2;
            Assert.AreEqual(2, z.Re);
            Assert.AreEqual(3, z.Im);
        }

        [TestMethod]
        public void MagnitudeSquared_OfThreeFour()
        {
            // 3*3 + 4*4 = 25
            Complex z = new Complex(3, 4);
            Assert.AreEqual(25, z.MagnitudeSquared());
        }

        [TestMethod]
        public void FromPolar_AngleZero()
        {
            // 2 * (cos 0 + i sin 0) = 2 + 0i
            Complex z = Complex.FromPolar(2, 0);
            Assert.AreEqual(2, z.Re, 0.000001);
            Assert.AreEqual(0, z.Im, 0.000001);
        }

        [TestMethod]
        public void FromPolar_AngleHalfPi()
        {
            // 2 * (cos(PI/2) + i sin(PI/2)) = 0 + 2i
            Complex z = Complex.FromPolar(2, Maths.PI / 2);
            Assert.AreEqual(0, z.Re, 0.000001);
            Assert.AreEqual(2, z.Im, 0.000001);
        }
    }
}