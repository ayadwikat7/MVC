using KShope.Models;
using Microsoft.EntityFrameworkCore;

namespace KShope.Data
{
    public class ApplicationDb:DbContext
    {
        public DbSet<Products> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=SQL5111.site4now.net;Initial Catalog=db_abfa28_kshope;User Id=db_abfa28_kshope_admin;Password=ndp@1122");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
                new Category  {Id = 1, Name = "Mobiles" },
                new Category { Id = 2, Name = "Tablets" },
                new Category { Id = 3, Name = "Laptops" }
                );
        }
    }
}
