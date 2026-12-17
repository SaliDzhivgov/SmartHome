using SmartHome.Tests.TestHelpers;
using SmartHome.Web.Common;
using SmartHome.Web.Services;
using SmartHome.Web.ViewModels.Rooms;

namespace SmartHome.Tests.Services
{
    [TestFixture]
    public class RoomServiceTests : ServiceTestBase
    {
        private RoomService service = null!;

        [SetUp]
        public void SetUp()
        {
            service = new RoomService(DbContext);
        }

        [Test]
        public async Task GetAllAsync_ReturnsAllSeededRoomsOrderedByFloor()
        {
            var result = (await service.GetAllAsync()).ToList();

            Assert.That(result, Has.Count.EqualTo(6));
            Assert.That(result.First().Name, Is.EqualTo("Гараж"));
        }

        [Test]
        public async Task GetAllAsync_CalculatesDeviceStatisticsPerRoom()
        {
            var livingRoom = (await service.GetAllAsync()).Single(r => r.Id == 1);

            Assert.Multiple(() =>
            {
                Assert.That(livingRoom.DeviceCount, Is.EqualTo(3));
                Assert.That(livingRoom.ActiveDeviceCount, Is.EqualTo(2));
                Assert.That(livingRoom.ActivePowerWatts, Is.EqualTo(12.5).Within(0.001));
            });
        }

        [Test]
        public async Task GetDetailsAsync_ExistingRoom_ReturnsRoomWithDevices()
        {
            var result = await service.GetDetailsAsync(1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Name, Is.EqualTo("Хол"));
            Assert.That(result.Devices.Count(), Is.EqualTo(3));
        }

        [Test]
        public async Task GetDetailsAsync_MissingRoom_ReturnsNull()
        {
            Assert.That(await service.GetDetailsAsync(999), Is.Null);
        }

        [Test]
        public async Task GetForEditAsync_ExistingRoom_ReturnsFormModel()
        {
            var result = await service.GetForEditAsync(2);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Name, Is.EqualTo("Кухня"));
            Assert.That(result.Floor, Is.EqualTo(1));
        }

        [Test]
        public async Task GetForEditAsync_MissingRoom_ReturnsNull()
        {
            Assert.That(await service.GetForEditAsync(999), Is.Null);
        }

        [Test]
        public async Task GetForDeleteAsync_RoomWithDevices_CannotBeDeleted()
        {
            var result = await service.GetForDeleteAsync(1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.DeviceCount, Is.EqualTo(3));
            Assert.That(result.CanDelete, Is.False);
        }

        [Test]
        public async Task ValidateAsync_DuplicateName_ReturnsError()
        {
            var model = new RoomFormModel { Name = "  Хол  ", Floor = 1 };

            var errors = await service.ValidateAsync(model, null);

            Assert.That(errors, Does.ContainKey(nameof(RoomFormModel.Name)));
        }

        [Test]
        public async Task ValidateAsync_SameNameWhenEditingSameRoom_ReturnsNoErrors()
        {
            var model = new RoomFormModel { Name = "Хол", Floor = 1 };

            var errors = await service.ValidateAsync(model, 1);

            Assert.That(errors, Is.Empty);
        }

        [Test]
        public async Task CreateAsync_ValidModel_SavesTrimmedRoom()
        {
            var model = new RoomFormModel { Name = "  Кабинет  ", Floor = 3, Description = "  Работно място  " };

            int id = await service.CreateAsync(model);
            var room = await DbContext.Rooms.FindAsync(id);

            Assert.That(room, Is.Not.Null);
            Assert.That(room!.Name, Is.EqualTo("Кабинет"));
            Assert.That(room.Description, Is.EqualTo("Работно място"));
        }

        [Test]
        public async Task UpdateAsync_ExistingRoom_UpdatesAndReturnsTrue()
        {
            var model = new RoomFormModel { Name = "Голям хол", Floor = 1 };

            bool updated = await service.UpdateAsync(1, model);

            Assert.That(updated, Is.True);
            Assert.That((await DbContext.Rooms.FindAsync(1))!.Name, Is.EqualTo("Голям хол"));
        }

        [Test]
        public async Task UpdateAsync_MissingRoom_ReturnsFalse()
        {
            var model = new RoomFormModel { Name = "Няма", Floor = 1 };

            Assert.That(await service.UpdateAsync(999, model), Is.False);
        }

        [Test]
        public async Task DeleteAsync_RoomWithDevices_ReturnsHasDevices()
        {
            Assert.That(await service.DeleteAsync(1), Is.EqualTo(DeleteResult.HasDevices));
        }

        [Test]
        public async Task DeleteAsync_MissingRoom_ReturnsNotFound()
        {
            Assert.That(await service.DeleteAsync(999), Is.EqualTo(DeleteResult.NotFound));
        }

        [Test]
        public async Task DeleteAsync_EmptyRoom_DeletesIt()
        {
            int id = await service.CreateAsync(new RoomFormModel { Name = "Таван", Floor = 3 });

            var result = await service.DeleteAsync(id);

            Assert.That(result, Is.EqualTo(DeleteResult.Deleted));
            Assert.That(await DbContext.Rooms.FindAsync(id), Is.Null);
        }
    }
}