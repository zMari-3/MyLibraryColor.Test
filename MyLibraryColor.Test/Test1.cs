using MyLibraryColors;

namespace MyLibraryColor.Test
{
    [TestClass]
    public sealed class ColorLibraryTests
    {

        [TestMethod]
        public void ConvertRGBtoHEX_ValidRGB_ReturnsCorrectHEX()
        {
            string result = Colors.ConvertRGBtoHEX(66, 134, 244);

            Assert.AreEqual("#4286F4", result);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void ConvertRGBtoHEX_ValueOutOfRange_ThrowsException()
        {
            Colors.ConvertRGBtoHEX(256, 100, 100);
        }

        [TestMethod]
        [DataRow("#4286F4", 66, 134, 244)]
        [DataRow("#000000", 0, 0, 0)]
        public void ConvertHEXtoRGB_ValidHex_ReturnsCorrectRGB(string hex, int expectedR, int expectedG, int expectedB)
        {
            var result = Colors.ConvertHEXtoRGB(hex);

            Assert.AreEqual(expectedR, result.r);
            Assert.AreEqual(expectedG, result.g);
            Assert.AreEqual(expectedB, result.b);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void ConvertHEXtoRGB_NullOrEmpty_ThrowsException()
        {
            Colors.ConvertHEXtoRGB(null);
        }


        [TestMethod]
        public void ConvertRGBtoHSL_ValidRGB_ReturnsCorrectHSL()
        {
            var result = Colors.ConvertRGBtoHSL(66, 134, 244);

            Assert.AreEqual(217.08, result.h, 0.01);      
            Assert.AreEqual(0.89, result.s, 0.01);       
            Assert.AreEqual(0.61, result.l, 0.01);    
        }

        [TestMethod]
        [DataRow(-10, 100, 100)]
        [DataRow(100, -10, 100)]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void ConvertRGBtoHSL_NegativeValue_ThrowsException(int r, int g, int b)
        {
     
            Colors.ConvertRGBtoHSL(r, g, b);
        }


    }
}