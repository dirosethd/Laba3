namespace Laba3
{
    [TestClass]
    public class UnitTest1
    {

        
            [TestMethod]
            public void Reduce_CommonFraction_Reduces()
            {
                var fraction = new OrdinaryFraction(4, 6);
                fraction.Reduce();
                Assert.AreEqual(2, fraction.Numerator);
                Assert.AreEqual(3, fraction.Denominator);
            }
        [TestMethod]
        public void ToDecimal_SimpleFraction_ReturnsDecimal()
        {
            var fraction = new OrdinaryFraction(1, 2);
            decimal result = fraction.ToDecimal();
            Assert.AreEqual(0.5m, result);
        }
        [TestMethod]
        public void ToDecimal_Precision_Works()
        {
            var fraction = new OrdinaryFraction(1, 3);
            decimal result = fraction.ToDecimal(3);
            Assert.AreEqual(0.333m, result);
        }
    }
}
