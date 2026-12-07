using WasteManagement;

namespace WasteDeliveryTests
{
    [TestClass]
    public sealed class WasteDeliveryTests
    {
        [TestMethod]
        public void Constructor_ValidData_SetsProperties()
        {
            WasteDelivery test = new WasteDelivery("H-001", WasteType.Paper, 30);
            Assert.AreEqual("H-001", test.HouseholdId);
            Assert.AreEqual(WasteType.Paper, test.Type);
            Assert.AreEqual(30, test.WeightKg);
        }
        [TestMethod]
        public void IsValid_WeightIsZero_ReturnsFalse()
        {
            WasteDelivery test = new WasteDelivery("H-001", WasteType.Glass, 0);
            Assert.AreEqual(false, test.IsValid());
        }
        [TestMethod]
        public void IsValid_WeightIs200_ReturnsTrue()
        {
            WasteDelivery test = new WasteDelivery("H-001", WasteType.Glass, 200);
            Assert.AreEqual(true, test.IsValid());
        }
        [TestMethod]
        public void IsValid_EmptyHouseholdId_ReturnsFalse()
        {
            WasteDelivery test = new WasteDelivery("", WasteType.Glass, 30);
            Assert.AreEqual(false, test.IsValid());
        }
        [TestMethod]
        public void PricePerKg_Plastic_Returns30()
        {
            WasteDelivery test = new WasteDelivery("H-001", WasteType.Plastic, 10);
            Assert.AreEqual(30, test.PricePerKg());
        }
        [TestMethod]
        public void PricePerKg_Electronic_ReturnsZero()
        {
            WasteDelivery test = new WasteDelivery("H-001", WasteType.Electronic, 10);
            Assert.AreEqual(0, test.PricePerKg());
        }
        [TestMethod]
        public void CalculateFee_WeightEqualsFreeLimit_ReturnsZero()
        {
            WasteDelivery test = new WasteDelivery("H-001", WasteType.Paper, 50);
            Assert.AreEqual(0, test.CalculateFee());
        }
        [TestMethod]
        public void CalculateFee_PlasticAboveFreeLimit_ReturnsFeeForExtraKg()
        {
            WasteDelivery test = new WasteDelivery("H-001", WasteType.Plastic, 60);
            Assert.AreEqual(300, test.CalculateFee());
        }
        [TestMethod]
        public void CalculateFee_SmallestWeightKg_ReturnsZero()
        {
            WasteDelivery test = new WasteDelivery("H-001", WasteType.Metal, 1);
            Assert.AreEqual(0, test.CalculateFee());
        }
        [TestMethod]
        public void CalculateFee_ElectronicHeavierThanFifty_ReturnsZero()
        {
            WasteDelivery test = new WasteDelivery("H-001", WasteType.Electronic, 200);
            Assert.AreEqual(0, test.CalculateFee());
        }
    }
}
