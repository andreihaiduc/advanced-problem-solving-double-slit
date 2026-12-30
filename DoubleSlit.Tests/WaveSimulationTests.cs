using Microsoft.VisualStudio.TestTools.UnitTesting;
using Double_Slit_Experiment;

namespace DoubleSlit.Tests
{
    [TestClass]
    public class WaveSimulationTests
    {
        // A small simulation, so the tests are fast.
        WaveSimulation CreateWaves()
        {
            WaveSimulation waves = new WaveSimulation();
            waves.SetSize(300, 400);
            return waves;
        }

        // Moves the light until it reaches everywhere.
        void LightEverywhere(WaveSimulation waves)
        {
            for (int i = 0; i < 50; i++)
            {
                waves.Advance(1);
            }
            waves.ComputeFrame();
        }

        // size and position

        [TestMethod]
        public void SetSize_PlacesBarrierAndScreen()
        {
            WaveSimulation waves = CreateWaves();
            Assert.AreEqual(120, waves.BarrierX);       // 2/5 of the width
            Assert.AreEqual(240, waves.ScreenX);        // 300 - 60
            Assert.AreEqual(112, waves.DistanceToScreen());
        }

        [TestMethod]
        public void SetSlits_TwoSlitsAreSymmetric()
        {
            WaveSimulation waves = CreateWaves();
            waves.SetSlits(2, 40, 140);
            Assert.AreEqual(2, waves.SlitCenter.Length);
            Assert.AreEqual(130, waves.SlitCenter[0]);  // 200 - 70
            Assert.AreEqual(270, waves.SlitCenter[1]);  // 200 + 70
        }

        [TestMethod]
        public void SetSlits_ThreeSlits_OneInTheMiddle()
        {
            WaveSimulation waves = CreateWaves();
            waves.SetSlits(3, 20, 100);
            Assert.AreEqual(3, waves.SlitCenter.Length);
            Assert.AreEqual(200, waves.SlitCenter[1]);
        }

        [TestMethod]
        public void FringeSpacing_UsesTheFormula()
        {
            // lambda * L / d = 50 * 112 / 140 = 40
            WaveSimulation waves = CreateWaves();
            waves.SetWavelength(50);
            Assert.AreEqual(40, waves.FringeSpacing(), 0.000001);
        }

        [TestMethod]
        public void Busy_IsFalseAfterTheWavesAreComputed()
        {
            Assert.IsFalse(CreateWaves().Busy);
        }

        [TestMethod]
        public void SetWavelength_BeforeSize_KeepsTheValue()
        {
            WaveSimulation waves = new WaveSimulation();
            waves.SetWavelength(30);
            Assert.AreEqual(30, waves.Lambda);
            Assert.IsNull(waves.Pattern);       // nothing was computed yet
        }

        // interference

        [TestMethod]
        public void Pattern_MaximumIsOne()
        {
            double max = 0;
            foreach (double light in CreateWaves().Pattern)
            {
                Assert.IsTrue(light >= 0);
                max = Maths.Max(max, light);
            }
            Assert.AreEqual(1, max, 0.000001);
        }

        [TestMethod]
        public void Pattern_IsSymmetric()
        {
            double[] pattern = CreateWaves().Pattern;
            for (int y = 0; y < 200; y++)
            {
                Assert.AreEqual(pattern[y], pattern[399 - y], 0.001);
            }
        }

        [TestMethod]
        public void Pattern_TwoSlits_MiddleIsBright()
        {
            // the middle of the screen is at the same distance from both slits, so the waves add up
            double[] pattern = CreateWaves().Pattern;
            Assert.IsTrue(pattern[200] > pattern[185]);
            Assert.IsTrue(pattern[200] > pattern[215]);
        }

        [TestMethod]
        public void Pattern_FirstDarkFringe_IsWhereTheWavesCancel()
        {
            WaveSimulation waves = CreateWaves();
            waves.SetWavelength(40);
            waves.SetSlits(2, 10, 140);

            // go up from the bright middle until the light stops decreasing
            int y = 195;
            while (waves.Pattern[y - 1] < waves.Pattern[y])
            {
                y--;
            }

            // the distances from that row to the two slits must differ by half a wavelength (20 px)
            double dx = waves.DistanceToScreen();
            double r1 = Maths.Sqrt(dx * dx + (y - 130) * (y - 130));
            double r2 = Maths.Sqrt(dx * dx + (y - 270) * (y - 270));
            Assert.AreEqual(20, r2 - r1, 2);
        }

        [TestMethod]
        public void BrightFringes_BiggerWavelengthGivesFewerFringes()
        {
            WaveSimulation waves = CreateWaves();
            waves.SetWavelength(20);
            int small = waves.BrightFringes;
            waves.SetWavelength(80);
            int big = waves.BrightFringes;
            Assert.IsTrue(small > big);
            Assert.IsTrue(big > 0);
        }

        // moving light

        [TestMethod]
        public void ComputeFrame_NoLightAtTheBeginning()
        {
            WaveSimulation waves = CreateWaves();
            waves.ComputeFrame();
            foreach (float light in waves.ScreenLight)
            {
                Assert.AreEqual(0, light, 0.000001);
            }
        }

        [TestMethod]
        public void ComputeFrame_LightReachesTheScreen()
        {
            WaveSimulation waves = CreateWaves();
            LightEverywhere(waves);

            // when the light is everywhere, the screen shows exactly the final pattern
            for (int y = 0; y < 400; y++)
            {
                Assert.AreEqual(waves.Pattern[y], waves.ScreenLight[y], 0.001);
            }
        }

        [TestMethod]
        public void ComputeFrame_BrightnessIsBetweenLimits()
        {
            // long waves and close slits: near the barrier the sum of the waves is very strong
            WaveSimulation waves = CreateWaves();
            waves.SetWavelength(80);
            waves.SetSlits(2, 60, 80);
            LightEverywhere(waves);
            for (int frame = 0; frame < 10; frame++)
            {
                waves.Advance(0.1);
                waves.ComputeFrame();
                foreach (int value in waves.Brightness)
                {
                    Assert.IsTrue(value >= 0 && value <= 255);
                }
            }
        }

        [TestMethod]
        public void Reset_RemovesTheLight()
        {
            WaveSimulation waves = CreateWaves();
            LightEverywhere(waves);
            waves.Reset();
            waves.ComputeFrame();
            Assert.AreEqual(0, waves.ScreenLight[200], 0.000001);
        }

        [TestMethod]
        public void SetWavelength_KeepsTheLightInTheSamePlace()
        {
            // 5 seconds at 1.3 periods/s with 26 px = the light is at 169 px, before the screen
            WaveSimulation waves = CreateWaves();
            for (int i = 0; i < 5; i++)
            {
                waves.Advance(1);
            }
            waves.SetWavelength(80);        // without the correction the light would be at 520 px
            waves.ComputeFrame();
            Assert.AreEqual(0, waves.ScreenLight[200], 0.000001);
        }
    }
}