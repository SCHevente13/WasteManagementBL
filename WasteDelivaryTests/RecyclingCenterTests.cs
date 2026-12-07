using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WasteManagement;

namespace RecyclingCenterTests
{
    [TestClass]
    public sealed class RecyclingCenterTests
    {
        private RecyclingCenter _center;
        [TestInitialize]
        public void Init()
        {
            _center = new RecyclingCenter();
        }
        [TestMethod]
        public void DeliveryCount_NewCenter_ReturnsZero()
        {
            Assert.AreEqual(0, _center.DeliveryCount());
        }
        [TestMethod]
        public void AddDelivery_ValidDelivery_ReturnsTrue()
        {
            WasteDelivery test = new WasteDelivery("H-001", WasteType.Paper, 40);
            Assert.AreEqual(true, _center.AddDelivery(test));
            Assert.AreEqual(1, _center.DeliveryCount());
        }
        [TestMethod]
        public void AddDelivery_InvalidDelivery_ReturnsFalse()
        {
            WasteDelivery test = new WasteDelivery("H-001", WasteType.Paper, 0);
            Assert.AreEqual(false, _center.AddDelivery(test));
            Assert.AreEqual(0, _center.DeliveryCount());
        }

    }
}
