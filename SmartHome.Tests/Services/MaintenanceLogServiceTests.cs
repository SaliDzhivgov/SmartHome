using SmartHome.Tests.TestHelpers;
using SmartHome.Web.Common;
using SmartHome.Web.Data.Entities;
using SmartHome.Web.Services;
using SmartHome.Web.ViewModels.MaintenanceLogs;

namespace SmartHome.Tests.Services
{
    [TestFixture]
    public class MaintenanceLogServiceTests : ServiceTestBase
    {
        private const string OwnerId = "owner-id";
        private const string OtherUserId = "other-id";

        private MaintenanceLogService service = null!;

        [SetUp]
        public async Task SetUp()
        {
            DbContext.Users.AddRange(
                new ApplicationUser { Id = OwnerId, UserName = "owner@test.bg", Email = "owner@test.bg", DisplayName = "Иван" },
                new ApplicationUser { Id = OtherUserId, UserName = "other@test.bg", Email = "other@test.bg", DisplayName = "Мария" });

            DbContext.MaintenanceLogs.AddRange(
                new MaintenanceLog { Id = 1, DeviceId = 8, Title = "Стар запис", PerformedOn = new DateTime(2024, 1, 10), CreatedById = OwnerId, CreatedOn = DateTime.UtcNow },
                new MaintenanceLog { Id = 2, DeviceId = 8, Title = "Нов запис", PerformedOn = new DateTime(2025, 2, 20), Cost = 50m, CreatedById = OwnerId, CreatedOn = DateTime.UtcNow });

            await DbContext.SaveChangesAsync();

            service = new MaintenanceLogService(DbContext);
        }

        [Test]
        public async Task GetForDeviceAsync_ReturnsNewestFirstWithAuthorName()
        {
            var result = (await service.GetForDeviceAsync(8)).ToList();

            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(result[0].Title, Is.EqualTo("Нов запис"));
            Assert.That(result[0].CreatedByName, Is.EqualTo("Иван"));
        }

        [Test]
        public async Task GetForDeviceAsync_DeviceWithoutLogs_ReturnsEmpty()
        {
            Assert.That(await service.GetForDeviceAsync(1), Is.Empty);
        }

        [Test]
        public async Task GetDeviceNameAsync_ExistingAndMissing()
        {
            Assert.That(await service.GetDeviceNameAsync(1), Is.EqualTo("Лампа над дивана"));
            Assert.That(await service.GetDeviceNameAsync(999), Is.Null);
        }

        [Test]
        public async Task GetCreateModelAsync_ExistingDevice_PrefillsToday()
        {
            var result = await service.GetCreateModelAsync(1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.DeviceId, Is.EqualTo(1));
            Assert.That(result.PerformedOn, Is.EqualTo(DateTime.Today));
        }

        [Test]
        public async Task GetCreateModelAsync_MissingDevice_ReturnsNull()
        {
            Assert.That(await service.GetCreateModelAsync(999), Is.Null);
        }

        [Test]
        public async Task CreateAsync_TrimsValuesAndStoresAuthor()
        {
            var model = new MaintenanceLogFormModel
            {
                DeviceId = 1,
                Title = "  Смяна на крушката  ",
                Description = "   ",
                PerformedOn = new DateTime(2025, 3, 1, 15, 30, 0),
                Cost = 9.99m
            };

            int id = await service.CreateAsync(model, OtherUserId);
            var log = await DbContext.MaintenanceLogs.FindAsync(id);

            Assert.Multiple(() =>
            {
                Assert.That(log!.Title, Is.EqualTo("Смяна на крушката"));
                Assert.That(log.Description, Is.Null);
                Assert.That(log.PerformedOn, Is.EqualTo(new DateTime(2025, 3, 1)));
                Assert.That(log.CreatedById, Is.EqualTo(OtherUserId));
            });
        }

        [Test]
        public async Task DeleteAsync_ByOwner_Deletes()
        {
            var (result, deviceId) = await service.DeleteAsync(1, OwnerId, isAdministrator: false);

            Assert.That(result, Is.EqualTo(OwnedDeleteResult.Deleted));
            Assert.That(deviceId, Is.EqualTo(8));
        }

        [Test]
        public async Task DeleteAsync_ByAnotherUser_IsForbiddenAndKeepsLog()
        {
            var (result, _) = await service.DeleteAsync(1, OtherUserId, isAdministrator: false);

            Assert.That(result, Is.EqualTo(OwnedDeleteResult.Forbidden));
            Assert.That(await DbContext.MaintenanceLogs.FindAsync(1), Is.Not.Null);
        }

        [Test]
        public async Task DeleteAsync_ByAdministrator_DeletesForeignLog()
        {
            var (result, _) = await service.DeleteAsync(1, OtherUserId, isAdministrator: true);

            Assert.That(result, Is.EqualTo(OwnedDeleteResult.Deleted));
        }

        [Test]
        public async Task DeleteAsync_MissingLog_ReturnsNotFound()
        {
            var (result, _) = await service.DeleteAsync(999, OwnerId, isAdministrator: false);

            Assert.That(result, Is.EqualTo(OwnedDeleteResult.NotFound));
        }
    }
}