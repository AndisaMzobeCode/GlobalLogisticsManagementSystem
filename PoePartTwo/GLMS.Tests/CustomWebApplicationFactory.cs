using GLMS.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GLMS.Tests
{
    public class CustomWebApplicationFactory : WebApplicationFactory<GLMS.Api.Program>
    {
        private const string TestDbName = "GLMS_SharedTestDb";
        private static bool _seeded = false;
        private static readonly object _lock = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                var descriptorsToRemove = services
                    .Where(d =>
                        d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>) ||
                        (d.ServiceType.IsGenericType &&
                         d.ServiceType.GetGenericTypeDefinition() == typeof(DbContextOptions<>)))
                    .ToList();

                foreach (var d in descriptorsToRemove)
                    services.Remove(d);

                services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseInMemoryDatabase(TestDbName));

                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Database.EnsureCreated();

                lock (_lock)
                {
                    if (!_seeded)
                    {
                        SeedTestData(db);
                        _seeded = true;
                    }
                }
            });
        }

        private static void SeedTestData(ApplicationDbContext db)
        {
            db.Clients.AddRange(
                new GLMS.Api.Models.Client
                {
                    Id = 1,
                    Name = "Test Client A",
                    ContactDetails = "test@clienta.com",
                    Region = "Gauteng"
                },
                new GLMS.Api.Models.Client
                {
                    Id = 2,
                    Name = "Test Client B",
                    ContactDetails = "test@clientb.com",
                    Region = "Western Cape"
                }
            );

            db.Contracts.AddRange(
                new GLMS.Api.Models.Contract
                {
                    Id = 1,
                    ClientId = 1,
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddYears(1),
                    Status = GLMS.Api.Models.ContractStatus.Active,
                    ServiceLevel = "Premium",
                    SignedAgreementPath = "test.pdf"
                },
                new GLMS.Api.Models.Contract
                {
                    Id = 2,
                    ClientId = 2,
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now.AddYears(1),
                    Status = GLMS.Api.Models.ContractStatus.Draft,
                    ServiceLevel = "Standard",
                    SignedAgreementPath = "test2.pdf"
                }
            );

            db.ServiceRequests.Add(
                new GLMS.Api.Models.ServiceRequest
                {
                    Id = 1,
                    ContractId = 1,
                    Description = "Test delivery request",
                    CostUSD = 100,
                    CostZAR = 1850,
                    Status = GLMS.Api.Models.ServiceRequestStatus.Pending
                }
            );

            db.SaveChanges();
        }
    }
}