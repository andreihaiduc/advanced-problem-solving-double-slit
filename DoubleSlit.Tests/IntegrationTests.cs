using Microsoft.VisualStudio.TestTools.UnitTesting;
using Double_Slit_Experiment;

namespace DoubleSlit.Tests
{
    // The whole experiment, from the parameters chosen by the user to the result on the screen.
    // All the layers under the window work together: Validation, Services and Maths.
    [TestClass]
    public class IntegrationTests
    {
        // Wave-particle duality: the photons must draw the same fringes as the waves.
        void PhotonsFollowTheWaves(int nm, int slits, int slitWidth, int slitDistance)
        {
            WaveSimulation waves = new WaveSimulation();
            waves.SetSize(300, 400);
            waves.SetWavelength(LightConverter.NmToPixels(nm));
            waves.SetSlits(slits, slitWidth, slitDistance);
            waves.Speed = Validation.MaxSpeed;

            ParticleSimulation particles = new ParticleSimulation(waves, 1);
            for (int i = 0; i < 40; i++)
            {
                particles.Advance(1);
            }

            // the difference between the bars (photons) and the curve (waves), for each group of rows
            double difference = 0;
            int bins = 400 / ParticleSimulation.BinSize;
            for (int bin = 0; bin < bins; bin++)
            {
                double light = 0;
                for (int i = 0; i < ParticleSimulation.BinSize; i++)
                {
                    light = light + waves.Pattern[bin * ParticleSimulation.BinSize + i];
                }
                light = light / ParticleSimulation.BinSize;
                difference = difference + Maths.Abs(particles.BarLength(bin) - light);
            }
            Assert.IsTrue(difference / bins < 0.08);
        }

        [TestMethod]
        public void Duality_TwoSlits_BlueLight()
        {
            PhotonsFollowTheWaves(450, 2, 40, 140);
        }

        [TestMethod]
        public void Duality_TwoSlits_RedLight()
        {
            PhotonsFollowTheWaves(700, 2, 20, 100);
        }

        [TestMethod]
        public void Duality_ThreeSlits_GreenLight()
        {
            PhotonsFollowTheWaves(530, 3, 30, 120);
        }

        [TestMethod]
        public void MovingThePhotonsDoesNotChangeTheWaves()
        {
            WaveSimulation waves = new WaveSimulation();
            waves.SetSize(300, 400);
            double before = waves.Pattern[150];
            ParticleSimulation particles = new ParticleSimulation(waves, 1);
            particles.Advance(1);
            Assert.AreEqual(before, waves.Pattern[150]);
        }
    }
}