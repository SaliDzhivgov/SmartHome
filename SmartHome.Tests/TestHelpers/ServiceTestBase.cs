using Microsoft.EntityFrameworkCore;
using SmartHome.Web.Data;

namespace SmartHome.Tests.TestHelpers
{
    public abstract class ServiceTestBase
    {
        protected SmartHomeDbContext DbContext { get; private set; } = null!;

        [SetUp]
        public void SetUpDatabase()
        {
            var options = new DbContextOptionsBuilder<SmartHomeDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            DbContext = new SmartHomeDbContext(options);
            DbContext.Database.EnsureCreated();
        }

        [TearDown]
        public void TearDownDatabase()
        {
            DbContext.Database.EnsureDeleted();
            DbContext.Dispose();
        }
    }
}