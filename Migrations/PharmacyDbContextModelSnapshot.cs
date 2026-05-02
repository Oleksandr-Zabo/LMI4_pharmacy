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

            modelBuilder.Entity("pharmacy.Models.MedicineItem", b =>
            {
                b.Property<int>("Id")
                    .ValueGeneratedOnAdd();

                b.Property<Guid>("MedicineGuid");

                b.Property<string>("Description")
                    .HasMaxLength(300)
                    .HasColumnType("TEXT");

                b.Property<DateTime?>("ExpiryDate")
                    .HasColumnType("TEXT");

                b.Property<byte[]>("PhotoData")
                    .HasColumnType("BLOB");

                b.Property<string>("PhotoContentType")
                    .HasMaxLength(100)
                    .HasColumnType("TEXT");

                b.Property<int>("Quantity")
                    .HasColumnType("INTEGER");

                b.Property<decimal?>("UnitPrice")
                    .HasColumnType("TEXT");

                b.Property<string>("Name")
                    .IsRequired()
                    .HasMaxLength(120)
                    .HasColumnType("TEXT");

                b.HasKey("Id");

                b.HasIndex("MedicineGuid")
                    .IsUnique();

                b.ToTable("Medicines");
            });
        }
    }
}
