using EFRelationShips.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFRelationShips.Configurations
{
    internal class RecordOfSaleEntityTypeConfiguration : IEntityTypeConfiguration<RecordOfSale>
    {
        public void Configure(EntityTypeBuilder<RecordOfSale> builder)
        {
            builder
                .HasKey(r => r.Id);

            // One-to-many relationship between Car and RecordOfSale through  CarLicensePlate as FK not the id  in the presence of the navigation property of car in fluent API =====> best practice
            // here i use the foreign key CarLicensePlate in the RecordOfSale class that reference the principal key LicensePlate in the Car class

            //builder
            //    .HasOne(r => r.Car)
            //    .WithMany(c => c.SaleHistory)
            //    .HasForeignKey(r => r.CarLicensePlate)
            //    .HasPrincipalKey(c => c.LicensePlate);

            // One-to-many relationship between Car and RecordOfSale in the absence of the navigation property of car in fluent API =====> best practice
            //builder
            //    .HasOne<Car>()
            //    .WithMany(c => c.SaleHistory)
            //    .HasForeignKey(r => r.CarLicensePlate)
            //    .HasPrincipalKey(c => c.LicensePlate);

            // One-to-many relationship between Car and RecordOfSale through composite key the car state and the car license plate  in the presence of the navigation property of car in fluent API =====> best practice
            //builder
            //    .HasOne(r => r.Car)
            //    .WithMany(c => c.SaleHistory)
            //    .HasForeignKey(r => new { r.CarLicensePlate, r.CarState })
            //    .HasPrincipalKey(c => new { c.LicensePlate, c.State });

        }

    }
}
