using SmartHome.Tests.TestHelpers;
using SmartHome.Web.Common;
using SmartHome.Web.Services;
using SmartHome.Web.ViewModels.Categories;

namespace SmartHome.Tests.Services
{
    [TestFixture]
    public class CategoryServiceTests : ServiceTestBase
    {
        private CategoryService service = null!;

        [SetUp]
        public void SetUp()
        {
            service = new CategoryService(DbContext);
        }

        [Test]
        public async Task GetAllAsync_ReturnsCategoriesWithDeviceCount()
        {
            var result = (await service.GetAllAsync()).ToList();

            Assert.That(result, Has.Count.EqualTo(6));
            Assert.That(result.Single(c => c.Id == 1).DeviceCount, Is.EqualTo(3));
        }

        [Test]
        public async Task GetForEditAsync_ExistingCategory_ReturnsFormModel()
        {
            var result = await service.GetForEditAsync(1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Name, Is.EqualTo("Осветление"));
            Assert.That(result.Icon, Is.EqualTo("bi-lightbulb"));
        }

        [Test]
        public async Task GetForEditAsync_MissingCategory_ReturnsNull()
        {
            Assert.That(await service.GetForEditAsync(999), Is.Null);
        }

        [Test]
        public async Task GetForDeleteAsync_ExistingCategory_ReturnsDeviceCount()
        {
            var result = await service.GetForDeleteAsync(2);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.DeviceCount, Is.EqualTo(2));
        }

        [Test]
        public async Task ValidateAsync_DuplicateName_ReturnsNameError()
        {
            var model = new CategoryFormModel { Name = "Осветление", Icon = "bi-lightbulb" };

            var errors = await service.ValidateAsync(model, null);

            Assert.That(errors, Does.ContainKey(nameof(CategoryFormModel.Name)));
        }

        [Test]
        public async Task ValidateAsync_InvalidIcon_ReturnsIconError()
        {
            var model = new CategoryFormModel { Name = "Градина", Icon = "bi-not-allowed" };

            var errors = await service.ValidateAsync(model, null);

            Assert.That(errors, Does.ContainKey(nameof(CategoryFormModel.Icon)));
        }

        [Test]
        public async Task ValidateAsync_ValidModel_ReturnsNoErrors()
        {
            var model = new CategoryFormModel { Name = "Градина", Icon = "bi-droplet" };

            Assert.That(await service.ValidateAsync(model, null), Is.Empty);
        }

        [Test]
        public async Task CreateAsync_ValidModel_SavesCategory()
        {
            int id = await service.CreateAsync(new CategoryFormModel { Name = "  Градина  ", Icon = "bi-droplet" });

            var category = await DbContext.Categories.FindAsync(id);
            Assert.That(category!.Name, Is.EqualTo("Градина"));
        }

        [Test]
        public async Task UpdateAsync_ExistingCategory_ReturnsTrue()
        {
            var model = new CategoryFormModel { Name = "Светлини", Icon = "bi-lightbulb" };

            Assert.That(await service.UpdateAsync(1, model), Is.True);
            Assert.That((await DbContext.Categories.FindAsync(1))!.Name, Is.EqualTo("Светлини"));
        }

        [Test]
        public async Task UpdateAsync_MissingCategory_ReturnsFalse()
        {
            var model = new CategoryFormModel { Name = "Няма", Icon = "bi-lightbulb" };

            Assert.That(await service.UpdateAsync(999, model), Is.False);
        }

        [Test]
        public async Task DeleteAsync_ReturnsCorrectResultForEachCase()
        {
            int emptyId = await service.CreateAsync(new CategoryFormModel { Name = "Празна", Icon = "bi-sun" });

            Assert.Multiple(async () =>
            {
                Assert.That(await service.DeleteAsync(1), Is.EqualTo(DeleteResult.HasDevices));
                Assert.That(await service.DeleteAsync(999), Is.EqualTo(DeleteResult.NotFound));
                Assert.That(await service.DeleteAsync(emptyId), Is.EqualTo(DeleteResult.Deleted));
            });
        }
    }
}