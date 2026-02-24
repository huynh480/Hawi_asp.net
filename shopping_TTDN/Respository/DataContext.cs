using Microsoft.EntityFrameworkCore;
using shopping_TTDN.Models;

namespace shopping_TTDN.Respository
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }
        public DbSet<PublisherModel> Publishers { get; set; }
        public DbSet<ProductModel> Products { get; set; }
        public DbSet<CategoryModel> Categories { get; set; }
    }
}

