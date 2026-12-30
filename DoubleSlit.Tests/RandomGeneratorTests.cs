using Microsoft.VisualStudio.TestTools.UnitTesting;
using Double_Slit_Experiment;

namespace DoubleSlit.Tests
{
    [TestClass]
    public class RandomGeneratorTests
    {
        [TestMethod]
        public void Next_IsBetweenZeroAndOne()
        {
            RandomGenerator random = new RandomGenerator(1);
            for (int i = 0; i < 10000; i++)
            {
                double x = random.Next();
                Assert.IsTrue(x >= 0 && x < 1);
            }
        }

        [TestMethod]
        public void Next_SameSeedGivesSameNumbers()
        {
            RandomGenerator a = new RandomGenerator(5);
            RandomGenerator b = new RandomGenerator(5);
            for (int i = 0; i < 100; i++)
            {
                Assert.AreEqual(a.Next(), b.Next());
            }
        }

        [TestMethod]
        public void Next_AverageIsOneHalf()
        {
            RandomGenerator random = new RandomGenerator(1);
            double sum = 0;
            for (int i = 0; i < 100000; i++)
            {
                sum = sum + random.Next();
            }
            Assert.AreEqual(0.5, sum / 100000, 0.01);
        }
    }
}