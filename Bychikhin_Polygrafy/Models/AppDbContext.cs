using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace Bychikhin_Polygrafy
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("name=Bychikhin_Entities")
        {
            Database.SetInitializer<AppDbContext>(null);
        }

        public DbSet<Device> Devices { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<PrintJob> PrintJobs { get; set; }
        public DbSet<Supply> Supplies { get; set; }
        public DbSet<Maintenance_win> Maintenance { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
            Database.SetInitializer<AppDbContext>(null);
            base.OnModelCreating(modelBuilder);
        }
    }
}