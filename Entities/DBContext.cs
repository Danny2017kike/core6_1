using Microsoft.EntityFrameworkCore;

namespace ejemploApi6.Entities
{
    public class DBContext : DbContext
    {



        public DBContext(DbContextOptions<DBContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();




    }
}


//dotnet ef migrations add InitialCreate
// dotnet ef database upda