using System.Data.Entity;

namespace GroceryApp
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public DbSet<GroceryItem> GroceryItems { get; set; }

        public AppDbContext()
            : base("name=AppDbContext")
        {
            Database.SetInitializer(
                new CreateDatabaseIfNotExists<AppDbContext>());
        }
    }
}