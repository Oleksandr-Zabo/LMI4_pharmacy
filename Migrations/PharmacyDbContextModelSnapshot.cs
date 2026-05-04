using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using pharmacy.Data;

#nullable disable

namespace pharmacy.Migrations
{
    [DbContext(typeof(PharmacyDbContext))]
    partial class PharmacyDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("ProductVersion", "10.0.0");
            modelBuilder.HasAnnotation("Relational:MaxIdentifierLength", 128);

            modelBuilder.Entity("pharmacy.Models.MedicineItem", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int")
                    .HasAnnotation("SqlServer:Identity", "1, 1");

                b.Property<string>("ActiveIngredient")
                    .HasMaxLength(150)
                    .HasColumnType("nvarchar(150)");

                b.Property<string>("Category")
                    .HasMaxLength(120)
                    .HasColumnType("nvarchar(120)");

                b.Property<string>("Description")
                    .HasMaxLength(300)
                    .HasColumnType("nvarchar(300)");

                b.Property<string>("Dosage")
                    .HasMaxLength(100)
                    .HasColumnType("nvarchar(100)");

                b.Property<DateTime?>("ExpiryDate")
                    .HasColumnType("datetime2");

                b.Property<string>("Form")
                    .HasMaxLength(80)
                    .HasColumnType("nvarchar(80)");

                b.Property<Guid>("MedicineGuid")
                    .HasColumnType("uniqueidentifier");

                b.Property<string>("Manufacturer")
                    .HasMaxLength(150)
                    .HasColumnType("nvarchar(150)");

                b.Property<byte[]>("PhotoData")
                    .HasColumnType("varbinary(max)");

                b.Property<string>("PhotoContentType")
                    .HasMaxLength(100)
                    .HasColumnType("nvarchar(100)");

                b.Property<string>("Name")
                    .IsRequired()
                    .HasMaxLength(120)
                    .HasColumnType("nvarchar(120)");

                b.Property<int>("Quantity")
                    .HasColumnType("int");

                b.Property<string>("Storage")
                    .HasMaxLength(200)
                    .HasColumnType("nvarchar(200)");

                b.Property<decimal?>("UnitPrice")
                    .HasColumnType("decimal(18,2)");

                b.HasKey("Id");

                b.HasIndex("MedicineGuid")
                    .IsUnique();

                b.ToTable("Medicines");
            });

            modelBuilder.Entity("pharmacy.Models.MedicineSymptom", b =>
            {
                b.Property<int>("MedicineId")
                    .HasColumnType("int");

                b.Property<int>("SymptomId")
                    .HasColumnType("int");

                b.HasKey("MedicineId", "SymptomId");

                b.HasIndex("SymptomId");

                b.ToTable("MedicineSymptoms");
            });

            modelBuilder.Entity("pharmacy.Models.Symptom", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("int")
                    .HasAnnotation("SqlServer:Identity", "1, 1");

                b.Property<string>("Description")
                    .HasMaxLength(300)
                    .HasColumnType("nvarchar(300)");

                b.Property<string>("Name")
                    .IsRequired()
                    .HasMaxLength(120)
                    .HasColumnType("nvarchar(120)");

                b.Property<string>("SearchTerms")
                    .HasMaxLength(300)
                    .HasColumnType("nvarchar(300)");

                b.HasKey("Id");

                b.HasIndex("Name")
                    .IsUnique();

                b.ToTable("Symptoms");
            });

            modelBuilder.Entity("pharmacy.Models.MedicineSymptom", b =>
            {
                b.HasOne("pharmacy.Models.MedicineItem", "Medicine")
                    .WithMany("MedicineSymptoms")
                    .HasForeignKey("MedicineId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.HasOne("pharmacy.Models.Symptom", "Symptom")
                    .WithMany("MedicineSymptoms")
                    .HasForeignKey("SymptomId")
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                b.Navigation("Medicine");
                b.Navigation("Symptom");
            });

            modelBuilder.Entity("pharmacy.Models.MedicineItem", b =>
            {
                b.Navigation("MedicineSymptoms");
            });

            modelBuilder.Entity("pharmacy.Models.Symptom", b =>
            {
                b.Navigation("MedicineSymptoms");
            });
        }
    }
}
