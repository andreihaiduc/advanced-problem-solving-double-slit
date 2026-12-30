using Microsoft.VisualStudio.TestTools.UnitTesting;
using Double_Slit_Experiment;

namespace DoubleSlit.Tests
{
    [TestClass]
    public class LightConverterTests
    {
        [TestMethod]
        public void NmToPixels_SmallestWavelength()
        {
            Assert.AreEqual(20, LightConverter.NmToPixels(380));
        }

        [TestMethod]
        public void NmToPixels_BiggestWavelength()
        {
            Assert.AreEqual(80, LightConverter.NmToPixels(750));
        }

        [TestMethod]
        public void NmToPixels_MiddleWavelength()
        {
            // 565 nm is exactly between 380 and 750, so it gives 50 px
            Assert.AreEqual(50, LightConverter.NmToPixels(565));
        }
    }
}