using GLMS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GLMS.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Client to Contracts Relationship Mapping
            modelBuilder.Entity<Client>()
                .HasMany(c => c.Contracts)
                .WithOne(c => c.Client)
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.Cascade); // Safe cascading deletes

            // 2. Contract to ServiceRequests Relationship Mapping
            modelBuilder.Entity<Contract>()
                .HasMany(c => c.ServiceRequests)
                .WithOne(sr => sr.Contract)
                .HasForeignKey(sr => sr.ContractId)
                .OnDelete(DeleteBehavior.Cascade);

            // 3. Explicit Database Column Precision Configuration
            // This forces SQL Server to accept the decimal fields without throwing parsing faults
            modelBuilder.Entity<ServiceRequest>()
                .Property(s => s.CostUSD)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<ServiceRequest>()
                .Property(s => s.CostZAR)
                .HasColumnType("decimal(18,2)");
                
            // 4. Map Enums to Strings in Database (Optional but highly recommended for Docker stability)
            modelBuilder.Entity<Contract>()
                .Property(c => c.Status)
                .HasConversion<string>();
        }
    }
}