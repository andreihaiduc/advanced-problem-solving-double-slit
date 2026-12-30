using Microsoft.VisualStudio.TestTools.UnitTesting;
using Double_Slit_Experiment;

namespace DoubleSlit.Tests
{
    [TestClass]
    public class ParticleSimulationTests
    {
        WaveSimulation waves;
        ParticleSimulation particles;

        // Runs before each test.
        [TestInitialize]
        public void Setup()
        {
            waves = new WaveSimulation();
            waves.SetSize(300, 400);
            particles = new ParticleSimulation(waves, 1);
        }

        // Runs the experiment until all the photons reach the screen.
        void SendAllPhotons()
        {
            waves.Speed = 3;
            for (int i = 0; i < 40; i++)
            {
                particles.Advance(1);
            }
        }

        [TestMethod]
        public void PhotonsPerSecond_DependsOnTheSpeed()
        {
            waves.Speed = 2;
            Assert.AreEqual(80, particles.PhotonsPerSecond(), 0.000001);
        }

        [TestMethod]
        public void Advance_BeforeTheWavesAreReady_SendsNothing()
        {
            ParticleSimulation empty = new ParticleSimulation(new WaveSimulation(), 1);
            empty.Advance(1);
            Assert.AreEqual(0, empty.Flying.Count);
        }

        [TestMethod]
        public void Advance_PhotonsStartAtTheSlits()
        {
            waves.Speed = 1;                // 40 photons per second
            particles.Advance(0.1);         // 4 photons
            Assert.AreEqual(4, particles.Flying.Count);
            foreach (Photon p in particles.Flying)
            {
                bool first = p.SlitY >= 110 && p.SlitY < 150;       // slit 1: 130 +- 20
                bool second = p.SlitY >= 250 && p.SlitY < 290;      // slit 2: 270 +- 20
                Assert.IsTrue(first || second);
                Assert.AreEqual(60, p.X, 0.000001);                 // 600 px/s * 0.1 s
            }
        }

        [TestMethod]
        public void Advance_AfterTheSlit_PhotonsGoToTheirRow()
        {
            waves.Speed = 1;
            particles.Advance(0.025);       // one photon, 15 px
            particles.Advance(0);
            Photon p = particles.Flying[0];
            while (p.X < waves.ScreenX)
            {
                particles.Advance(0.01);
            }
            // when it reaches the screen it is close to its row
            Assert.IsTrue(Maths.Abs(p.Y - p.TargetY) < 25);
        }

        [TestMethod]
        public void Advance_AllPhotonsReachTheScreen()
        {
            SendAllPhotons();
            Assert.AreEqual(0, particles.Flying.Count);
            Assert.AreEqual(ParticleSimulation.MaxPhotons, particles.HitY.Count);
            Assert.AreEqual(ParticleSimulation.MaxPhotons, particles.HitX.Count);
        }

        [TestMethod]
        public void Advance_HitsAreInsideTheScreen()
        {
            SendAllPhotons();
            for (int i = 0; i < particles.HitY.Count; i++)
            {
                Assert.IsTrue(particles.HitX[i] >= 0 && particles.HitX[i] < WaveSimulation.ScreenWidth);
                Assert.IsTrue(particles.HitY[i] >= 0 && particles.HitY[i] < 400);
            }
        }

        [TestMethod]
        public void Bins_ContainAllTheHits()
        {
            SendAllPhotons();
            int sum = 0;
            foreach (int count in particles.Bins)
            {
                sum = sum + count;
            }
            Assert.AreEqual(ParticleSimulation.MaxPhotons, sum);
        }

        [TestMethod]
        public void BarLength_WithoutPhotonsIsZero()
        {
            Assert.AreEqual(0, particles.BarLength(0), 0.000001);
        }

        [TestMethod]
        public void Reset_RemovesAllThePhotons()
        {
            SendAllPhotons();
            particles.Reset();
            Assert.AreEqual(0, particles.HitY.Count);
            Assert.AreEqual(0, particles.Flying.Count);
        }
    }
}