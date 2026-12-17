using SmartHome.Tests.TestHelpers;
using SmartHome.Web.Common;
using SmartHome.Web.Services;
using SmartHome.Web.ViewModels.Manufacturers;

namespace SmartHome.Tests.Services
{
    [TestFixture]
    public class ManufacturerServiceTests : ServiceTestBase
    {
        private ManufacturerService service = null!;

        [SetUp]
        public void SetUp()
        {
            service = new ManufacturerService(DbContext);
        }

        private static ManufacturerFormModel CreateModel(string name)
            => new ManufacturerFormModel { Name = name, Country = "  България  ", Website = "https://example.com" };

        [Test]
        public async Task GetAllAsync_ReturnsAllSeededManufacturers()
        {
            var result = (await service.GetAllAsync()).ToList();

            Assert.That(result, Has.Count.EqualTo(6));
            Assert.That(result.Single(m => m.Id == 3).DeviceCount, Is.EqualTo(3));
        }

        [Test]
        public async Task GetForEditAsync_ExistingAndMissing()
        {
            Assert.That(await service.GetForEditAsync(1), Is.Not.Null);
            Assert.That(await service.GetForEditAsync(999), Is.Null);
        }

        [Test]
        public async Task GetForDeleteAsync_ExistingManufacturer_ReturnsDeviceCount()
        {
            var result = await service.GetForDeleteAsync(6);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.DeviceCount, Is.EqualTo(1));
        }

        [Test]
        public async Task ValidateAsync_DuplicateName_ReturnsError()
        {
            string existingName = DbContext.Manufacturers.First(m => m.Id == 1).Name;

            var errors = await service.ValidateAsync(CreateModel(existingName), null);

            Assert.That(errors, Does.ContainKey(nameof(ManufacturerFormModel.Name)));
        }

        [Test]
        public async Task ValidateAsync_SameNameForSameManufacturer_ReturnsNoErrors()
        {
            string existingName = DbContext.Manufacturers.First(m => m.Id == 1).Name;

            Assert.That(await service.ValidateAsync(CreateModel(existingName), 1), Is.Empty);
        }

        [Test]
        public async Task CreateAsync_ValidModel_SavesTrimmedValues()
        {
            int id = await service.CreateAsync(CreateModel("  Нова марка  "));

            var manufacturer = await DbContext.Manufacturers.FindAsync(id);
            Assert.Multiple(() =>
            {
                Assert.That(manufacturer!.Name, Is.EqualTo("Нова марка"));
                Assert.That(manufacturer.Country, Is.EqualTo("България"));
            });
        }

        [Test]
        public async Task UpdateAsync_ExistingAndMissing()
        {
            Assert.That(await service.UpdateAsync(1, CreateModel("Променено име")), Is.True);
            Assert.That(await service.UpdateAsync(999, CreateModel("Няма")), Is.False);
        }

        [Test]
        public async Task DeleteAsync_ReturnsCorrectResultForEachCase()
        {
            int emptyId = await service.CreateAsync(CreateModel("Без устройства"));

            Assert.That(await service.DeleteAsync(1), Is.EqualTo(DeleteResult.HasDevices));
            Assert.That(await service.DeleteAsync(999), Is.EqualTo(DeleteResult.NotFound));
            Assert.That(await service.DeleteAsync(emptyId), Is.EqualTo(DeleteResult.Deleted));
        }
    }
}