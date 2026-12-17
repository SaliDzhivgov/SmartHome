using Microsoft.AspNetCore.Identity;
using Moq;
using SmartHome.Tests.TestHelpers;
using SmartHome.Web.Common;
using SmartHome.Web.Data.Entities;
using SmartHome.Web.Services;

namespace SmartHome.Tests.Services
{
    [TestFixture]
    public class UserServiceTests : ServiceTestBase
    {
        private Mock<UserManager<ApplicationUser>> userManagerMock = null!;
        private UserService service = null!;
        private ApplicationUser user = null!;

        [SetUp]
        public void SetUp()
        {
            var store = new Mock<IUserStore<ApplicationUser>>();
            userManagerMock = new Mock<UserManager<ApplicationUser>>(
                store.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            user = new ApplicationUser { Id = "user-id", UserName = "user@test.bg", Email = "user@test.bg" };
            service = new UserService(DbContext, userManagerMock.Object);
        }

        private void SetupUser(bool isAdministrator, bool isUser = true)
        {
            userManagerMock.Setup(m => m.FindByIdAsync(user.Id)).ReturnsAsync(user);
            userManagerMock.Setup(m => m.IsInRoleAsync(user, RoleNames.Administrator)).ReturnsAsync(isAdministrator);
            userManagerMock.Setup(m => m.IsInRoleAsync(user, RoleNames.User)).ReturnsAsync(isUser);
        }

        [Test]
        public async Task GetAllAsync_MarksAdministratorsAndOrdersByEmail()
        {
            DbContext.Roles.Add(new IdentityRole { Id = "role-admin", Name = RoleNames.Administrator, NormalizedName = "ADMINISTRATOR" });
            DbContext.Users.AddRange(
                new ApplicationUser { Id = "u1", UserName = "b@test.bg", Email = "b@test.bg" },
                new ApplicationUser { Id = "u2", UserName = "a@test.bg", Email = "a@test.bg", DisplayName = "Админ" });
            DbContext.UserRoles.Add(new IdentityUserRole<string> { UserId = "u2", RoleId = "role-admin" });
            await DbContext.SaveChangesAsync();

            var result = (await service.GetAllAsync()).ToList();

            Assert.That(result, Has.Count.EqualTo(2));
            Assert.Multiple(() =>
            {
                Assert.That(result[0].Email, Is.EqualTo("a@test.bg"));
                Assert.That(result[0].IsAdministrator, Is.True);
                Assert.That(result[1].IsAdministrator, Is.False);
            });
        }

        [Test]
        public async Task PromoteAsync_MissingUser_ReturnsNotFound()
        {
            userManagerMock.Setup(m => m.FindByIdAsync("missing")).ReturnsAsync((ApplicationUser?)null);

            Assert.That(await service.PromoteToAdministratorAsync("missing"), Is.EqualTo(RoleChangeResult.NotFound));
        }

        [Test]
        public async Task PromoteAsync_AlreadyAdministrator_ReturnsNoChange()
        {
            SetupUser(isAdministrator: true);

            var result = await service.PromoteToAdministratorAsync(user.Id);

            Assert.That(result, Is.EqualTo(RoleChangeResult.NoChange));
            userManagerMock.Verify(m => m.AddToRoleAsync(It.IsAny<ApplicationUser>(), It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task PromoteAsync_RegularUser_AddsAdministratorRole()
        {
            SetupUser(isAdministrator: false);
            userManagerMock.Setup(m => m.AddToRoleAsync(user, RoleNames.Administrator)).ReturnsAsync(IdentityResult.Success);

            var result = await service.PromoteToAdministratorAsync(user.Id);

            Assert.That(result, Is.EqualTo(RoleChangeResult.Success));
        }

        [Test]
        public async Task PromoteAsync_IdentityFailure_ReturnsNoChange()
        {
            SetupUser(isAdministrator: false);
            userManagerMock.Setup(m => m.AddToRoleAsync(user, RoleNames.Administrator)).ReturnsAsync(IdentityResult.Failed());

            Assert.That(await service.PromoteToAdministratorAsync(user.Id), Is.EqualTo(RoleChangeResult.NoChange));
        }

        [Test]
        public async Task DemoteAsync_OwnAccount_ReturnsCannotChangeOwnRole()
        {
            var result = await service.DemoteFromAdministratorAsync(user.Id, user.Id);

            Assert.That(result, Is.EqualTo(RoleChangeResult.CannotChangeOwnRole));
            userManagerMock.Verify(m => m.FindByIdAsync(It.IsAny<string>()), Times.Never);
        }

        [Test]
        public async Task DemoteAsync_MissingUser_ReturnsNotFound()
        {
            userManagerMock.Setup(m => m.FindByIdAsync("missing")).ReturnsAsync((ApplicationUser?)null);

            Assert.That(await service.DemoteFromAdministratorAsync("missing", "admin-id"), Is.EqualTo(RoleChangeResult.NotFound));
        }

        [Test]
        public async Task DemoteAsync_NotAdministrator_ReturnsNoChange()
        {
            SetupUser(isAdministrator: false);

            Assert.That(await service.DemoteFromAdministratorAsync(user.Id, "admin-id"), Is.EqualTo(RoleChangeResult.NoChange));
        }

        [Test]
        public async Task DemoteAsync_RemoveFails_ReturnsNoChange()
        {
            SetupUser(isAdministrator: true);
            userManagerMock.Setup(m => m.RemoveFromRoleAsync(user, RoleNames.Administrator)).ReturnsAsync(IdentityResult.Failed());

            Assert.That(await service.DemoteFromAdministratorAsync(user.Id, "admin-id"), Is.EqualTo(RoleChangeResult.NoChange));
        }

        [Test]
        public async Task DemoteAsync_AdministratorWithoutUserRole_RemovesAdminAndAddsUserRole()
        {
            SetupUser(isAdministrator: true, isUser: false);
            userManagerMock.Setup(m => m.RemoveFromRoleAsync(user, RoleNames.Administrator)).ReturnsAsync(IdentityResult.Success);
            userManagerMock.Setup(m => m.AddToRoleAsync(user, RoleNames.User)).ReturnsAsync(IdentityResult.Success);

            var result = await service.DemoteFromAdministratorAsync(user.Id, "admin-id");

            Assert.That(result, Is.EqualTo(RoleChangeResult.Success));
            userManagerMock.Verify(m => m.AddToRoleAsync(user, RoleNames.User), Times.Once);
        }
    }
}