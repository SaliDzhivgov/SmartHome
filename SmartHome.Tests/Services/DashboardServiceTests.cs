using SmartHome.Tests.TestHelpers;
using SmartHome.Web.Services;

namespace SmartHome.Tests.Services
{
    [TestFixture]
    public class DashboardServiceTests : ServiceTestBase
    {
        [Test]
        public async Task GetDashboardAsync_CalculatesTotalsFromSeedData()
        {
            var service = new DashboardService(DbContext, new RoomService(DbContext));

            var result = await service.GetDashboardAsync();

            Assert.Multiple(() =>
            {
                Assert.That(result.RoomsCount, Is.EqualTo(6));
                Assert.That(result.DevicesCount, Is.EqualTo(12));
                Assert.That(result.ActiveDevicesCount, Is.EqualTo(6));
                Assert.That(result.ActivePowerWatts, Is.EqualTo(187.5).Within(0.001));
            });
        }

        [Test]
        public async Task GetDashboardAsync_ReturnsFourMostRecentlyInstalledDevices()
        {
            var service = new DashboardService(DbContext, new RoomService(DbContext));

            var result = await service.GetDashboardAsync();

            Assert.That(result.RecentDevices.Select(d => d.Id), Is.EqualTo(new[] { 12, 5, 4, 9 }));
        }
    }
}