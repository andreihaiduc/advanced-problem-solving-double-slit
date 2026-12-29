using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Double_Slit_Experiment;

namespace DoubleSlit.Tests
{
    // Each test sends a wrong value and expects an error.
    [TestClass]
    public class ValidationTests
    {
        // Check

        [TestMethod]
        public void Check_AcceptsTheLimits()
        {
            Validation.Check("Value", 1, 1, 5);
            Validation.Check("Value", 5, 1, 5);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Check_TooSmall()
        {
            Validation.Check("Value", 0, 1, 5);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Check_TooBig()
        {
            Validation.Check("Value", 6, 1, 5);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Check_NotANumber()
        {
            Validation.Check("Value", double.NaN, 1, 5);
        }

        // Maths

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Sin_EpsilonZero()
        {
            Maths.Sin(1, 0);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Cos_NegativeEpsilon()
        {
            Maths.Cos(1, -0.1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Sin_OfInfinity()
        {
            Maths.Sin(double.PositiveInfinity);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Sqrt_EpsilonZero()
        {
            Maths.Sqrt(2, 0);
        }

        // Complex

        [TestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        public void Complex_DivideByZero()
        {
            Complex z = new Complex(1, 2) / 0;
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Complex_NegativeLength()
        {
            Complex.FromPolar(-1, 0);
        }

        // RandomGenerator

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Random_NegativeSeed()
        {
            new RandomGenerator(-1);
        }

        // LightConverter

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Converter_WavelengthTooSmall()
        {
            LightConverter.NmToPixels(379);
        }

        // WaveSimulation

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Waves_PanelTooSmall()
        {
            new WaveSimulation().SetSize(200, 100);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Waves_LambdaZero()
        {
            new WaveSimulation().SetWavelength(0);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Waves_NoSlits()
        {
            new WaveSimulation().SetSlits(0, 40, 140);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Waves_NegativeSlitWidth()
        {
            new WaveSimulation().SetSlits(2, -5, 140);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Waves_SlitDistanceTooSmall()
        {
            new WaveSimulation().SetSlits(2, 40, 10);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Waves_NegativeSpeed()
        {
            WaveSimulation waves = new WaveSimulation();
            waves.Speed = -1;
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Waves_NegativeTime()
        {
            new WaveSimulation().Advance(-1);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Waves_FrameBeforeSize()
        {
            new WaveSimulation().ComputeFrame();
        }

        // a wrong value must not change the simulation
        [TestMethod]
        public void Waves_KeepOldValuesAfterError()
        {
            WaveSimulation waves = new WaveSimulation();
            try
            {
                waves.SetSlits(3, 40, 10);
            }
            catch (ArgumentException)
            {
            }
            Assert.AreEqual(2, waves.SlitCount);
            Assert.AreEqual(140, waves.SlitDistance);
        }

        // ParticleSimulation

        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void Particles_WithoutWaves()
        {
            new ParticleSimulation(null, 1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Particles_NegativeTime()
        {
            ParticleSimulation particles = new ParticleSimulation(new WaveSimulation(), 1);
            particles.Advance(-1);
        }

        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Particles_BarBeforeSize()
        {
            ParticleSimulation particles = new ParticleSimulation(new WaveSimulation(), 1);
            particles.BarLength(0);
        }
    }
}