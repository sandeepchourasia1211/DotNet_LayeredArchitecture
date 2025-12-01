using BOL;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class OrganizationDbContext : DbContext
    {
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> Employees { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=localhost;Database=OrgEFDb_Layered;Trusted_Connection=True;TrustServerCertificate=True;");
           
        }

        //Fluent APIs
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //   // modelBuilder.Entity<Department>().Ha
        //}
    }

}
