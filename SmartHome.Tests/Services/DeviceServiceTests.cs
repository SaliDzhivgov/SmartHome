using SmartHome.Tests.TestHelpers;
using SmartHome.Web.Services;
using SmartHome.Web.ViewModels.Devices;

namespace SmartHome.Tests.Services
{
    [TestFixture]
    public class DeviceServiceTests : ServiceTestBase
    {
        private DeviceService service = null!;

        [SetUp]
        public void SetUp()
        {
            service = new DeviceService(DbContext);
        }

        private static DeviceFormModel CreateValidModel(string serial = "NEW-SERIAL-01")
            => new DeviceFormModel
            {
                Name = "  Нова лампа  ",
                SerialNumber = serial,
                PowerWatts = 10,
                InstalledOn = new DateTime(2024, 1, 1),
                IsOn = true,
                RoomId = 1,
                CategoryId = 1,
                ManufacturerId = 1
            };

        [Test]
        public async Task GetFilteredAsync_NoFilters_ReturnsFirstPage()
        {
            var result = await service.GetFilteredAsync(new DeviceFilterViewModel());

            Assert.Multiple(() =>
            {
                Assert.That(result.TotalCount, Is.EqualTo(12));
                Assert.That(result.Devices.Count(), Is.EqualTo(DeviceFilterViewModel.PageSize));
                Assert.That(result.TotalPages, Is.EqualTo(2));
                Assert.That(result.Rooms.Count(), Is.EqualTo(6));
                Assert.That(result.Categories.Count(), Is.EqualTo(6));
            });
        }

        [Test]
        public async Task GetFilteredAsync_SecondPage_ReturnsRemainingDevices()
        {
            var result = await service.GetFilteredAsync(new DeviceFilterViewModel { Page = 2 });

            Assert.That(result.Devices.Count(), Is.EqualTo(4));
        }

        [TestCase(999, 2)]
        [TestCase(0, 1)]
        [TestCase(-5, 1)]
        public async Task GetFilteredAsync_InvalidPage_IsClamped(int requestedPage, int expectedPage)
        {
            var result = await service.GetFilteredAsync(new DeviceFilterViewModel { Page = requestedPage });

            Assert.That(result.Page, Is.EqualTo(expectedPage));
        }

        [Test]
        public async Task GetFilteredAsync_SearchBySerial_ReturnsMatches()
        {
            var result = await service.GetFilteredAsync(new DeviceFilterViewModel { SearchTerm = "  HUE " });

            Assert.That(result.TotalCount, Is.EqualTo(2));
        }

        [Test]
        public async Task GetFilteredAsync_ByRoomAndCategory_ReturnsMatches()
        {
            var byRoom = await service.GetFilteredAsync(new DeviceFilterViewModel { RoomId = 1 });
            var byCategory = await service.GetFilteredAsync(new DeviceFilterViewModel { CategoryId = 3 });

            Assert.That(byRoom.TotalCount, Is.EqualTo(3));
            Assert.That(byCategory.TotalCount, Is.EqualTo(3));
        }

        [TestCase(DeviceStatusFilter.On, 6)]
        [TestCase(DeviceStatusFilter.Off, 6)]
        [TestCase(DeviceStatusFilter.All, 12)]
        public async Task GetFilteredAsync_ByStatus_ReturnsMatches(DeviceStatusFilter status, int expected)
        {
            var result = await service.GetFilteredAsync(new DeviceFilterViewModel { Status = status });

            Assert.That(result.TotalCount, Is.EqualTo(expected));
        }

        [Test]
        public async Task GetDetailsAsync_ExistingDevice_ReturnsDetails()
        {
            var result = await service.GetDetailsAsync(1);

            Assert.That(result, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(result!.Name, Is.EqualTo("Лампа над дивана"));
                Assert.That(result.RoomName, Is.EqualTo("Хол"));
                Assert.That(result.CategoryName, Is.EqualTo("Осветление"));
            });
        }

        [Test]
        public async Task GetDetailsAsync_MissingDevice_ReturnsNull()
        {
            Assert.That(await service.GetDetailsAsync(999), Is.Null);
        }

        [Test]
        public async Task GetForEditAsync_ExistingDevice_LoadsOptions()
        {
            var result = await service.GetForEditAsync(1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.SerialNumber, Is.EqualTo("PH-HUE-1001"));
            Assert.That(result.Manufacturers.Count(), Is.EqualTo(6));
        }

        [Test]
        public async Task GetForEditAsync_MissingDevice_ReturnsNull()
        {
            Assert.That(await service.GetForEditAsync(999), Is.Null);
        }

        [Test]
        public async Task ValidateAsync_DuplicateSerial_ReturnsError()
        {
            var errors = await service.ValidateAsync(CreateValidModel("PH-HUE-1001"), null);

            Assert.That(errors, Does.ContainKey(nameof(DeviceFormModel.SerialNumber)));
        }

        [Test]
        public async Task ValidateAsync_OwnSerialWhenEditing_ReturnsNoErrors()
        {
            var errors = await service.ValidateAsync(CreateValidModel("PH-HUE-1001"), 1);

            Assert.That(errors, Is.Empty);
        }

        [Test]
        public async Task ValidateAsync_MissingRelations_ReturnsErrorsForEach()
        {
            var model = CreateValidModel();
            model.RoomId = 999;
            model.CategoryId = 999;
            model.ManufacturerId = 999;

            var errors = await service.ValidateAsync(model, null);

            Assert.That(errors.Keys, Is.EquivalentTo(new[]
            {
                nameof(DeviceFormModel.RoomId),
                nameof(DeviceFormModel.CategoryId),
                nameof(DeviceFormModel.ManufacturerId)
            }));
        }

        [Test]
        public async Task CreateAsync_ValidModel_SavesDevice()
        {
            int id = await service.CreateAsync(CreateValidModel());

            var device = await DbContext.Devices.FindAsync(id);
            Assert.That(device, Is.Not.Null);
            Assert.That(device!.Name, Is.EqualTo("Нова лампа"));
        }

        [Test]
        public async Task UpdateAsync_ExistingAndMissing()
        {
            Assert.That(await service.UpdateAsync(1, CreateValidModel("PH-HUE-1001")), Is.True);
            Assert.That(await service.UpdateAsync(999, CreateValidModel()), Is.False);
        }

        [Test]
        public async Task DeleteAsync_ExistingAndMissing()
        {
            Assert.That(await service.DeleteAsync(1), Is.True);
            Assert.That(await DbContext.Devices.FindAsync(1), Is.Null);
            Assert.That(await service.DeleteAsync(999), Is.False);
        }

        [Test]
        public async Task ToggleAsync_SwitchesStateAndHandlesMissingDevice()
        {
            // Устройство 1 е включено в seed данните
            Assert.That(await service.ToggleAsync(1), Is.False);
            Assert.That(await service.ToggleAsync(1), Is.True);
            Assert.That(await service.ToggleAsync(999), Is.Null);
        }
    }
}