using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SimpleBankApp.Data.Design
{
    // Helps tools like `dotnet ef` find the DbContext during design-time (migrations)
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<ApplicationDbContext>();
            // Default to a local sqlite DB for design-time
            builder.UseSqlite("Data Source=simplebank.db");
            return new ApplicationDbContext(builder.Options);
        }
    }
}
