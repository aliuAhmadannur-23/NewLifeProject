using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Data.Context
{
    public class NewLifeDbContextFactory : IDesignTimeDbContextFactory<NewLifeDbContext>
    {
        public NewLifeDbContext CreateDbContext(string[] args)
        {
            // Define the connection string directly here for design-time
            var connectionString = "Server=localhost;Database=NewLifeDb;User=root;Password=Aliuahmadannuroshoma76@;TreatTinyAsBoolean=true;";

            var optionsBuilder = new DbContextOptionsBuilder<NewLifeDbContext>();
            optionsBuilder.UseMySql(
                connectionString,
                new MySqlServerVersion(new Version(8, 0, 36)) // Match your MySQL version
            );

            return new NewLifeDbContext(optionsBuilder.Options);
        }
    }
}
  