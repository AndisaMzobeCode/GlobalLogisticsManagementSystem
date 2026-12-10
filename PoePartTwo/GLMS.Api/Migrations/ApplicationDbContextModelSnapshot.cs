using GLMS.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace GLMS.Api.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    partial class ApplicationDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.8")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("GLMS.Api.Models.Client", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                b.Property<string>("Name")
                    .IsRequired()
                    .HasColumnType("nvarchar(max)");

                b.Property<string>("ContactDetails")
                    .IsRequired()
                    .HasColumnType("nvarchar(max)");

                b.Property<string>("Region")
                    .IsRequired()
                    .HasColumnType("nvarchar(max)");

                b.HasKey("Id");
                b.ToTable("Clients");
            });

            modelBuilder.Entity("GLMS.Api.Models.Contract", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                b.Property<int>("ClientId")
                    .HasColumnType("int");

                b.Property<DateTime>("StartDate")
                    .HasColumnType("datetime2");

                b.Property<DateTime>("EndDate")
                    .HasColumnType("datetime2");

                b.Property<int>("Status")
                    .HasColumnType("int");

                b.Property<string>("ServiceLevel")
                    .IsRequired()
                    .HasColumnType("nvarchar(max)");

                b.Property<string>("SignedAgreementPath")
                    .HasColumnType("nvarchar(max)");

                b.HasKey("Id");
                b.HasIndex("ClientId");
                b.ToTable("Contracts");
            });

            modelBuilder.Entity("GLMS.Api.Models.ServiceRequest", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int");

                SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                b.Property<int>("ContractId")
                    .HasColumnType("int");

                b.Property<string>("Description")
                    .IsRequired()
                    .HasColumnType("nvarchar(max)");

                b.Property<decimal>("CostUSD")
                    .HasColumnType("decimal(18,2)");

                b.Property<decimal>("CostZAR")
                    .HasColumnType("decimal(18,2)");

                b.Property<int>("Status")
                    .HasColumnType("int");

                b.HasKey("Id");
                b.HasIndex("ContractId");
                b.ToTable("ServiceRequests");
            });

            modelBuilder.Entity("GLMS.Api.Models.Contract", b =>
            {
                b.HasOne("GLMS.Api.Models.Client", "Client")
                    .WithMany("Contracts")
                    .HasForeignKey("ClientId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.Navigation("Client");
            });

            modelBuilder.Entity("GLMS.Api.Models.ServiceRequest", b =>
            {
                b.HasOne("GLMS.Api.Models.Contract", "Contract")
                    .WithMany("ServiceRequests")
                    .HasForeignKey("ContractId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.Navigation("Contract");
            });

            modelBuilder.Entity("GLMS.Api.Models.Client", b =>
            {
                b.Navigation("Contracts");
            });

            modelBuilder.Entity("GLMS.Api.Models.Contract", b =>
            {
                b.Navigation("ServiceRequests");
            });

#pragma warning restore 612, 618
        }
    }
}