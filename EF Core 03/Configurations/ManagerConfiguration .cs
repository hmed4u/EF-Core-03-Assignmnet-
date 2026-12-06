using EF_Core_03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_03.Configurations
{
    public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
    {
        public void Configure(EntityTypeBuilder<Manager> builder)
        {
            builder.ToTable("Managers");

            builder.HasKey(m => m.Id);

            builder.Property(m => m.FullName).IsRequired().HasMaxLength(150);
            builder.Property(m => m.Email).IsRequired().HasMaxLength(200);
            builder.Property(m => m.PhoneNumber).IsRequired().HasMaxLength(20);
            builder.Property(m => m.HireDate).HasColumnType("date");

            builder.HasIndex(m => m.Email).IsUnique();

 
            builder.HasData(
                new Manager
                {
                    Id = 1,
                    FullName = "Hassan Mahmoud",
                    Email = "hassan.mahmoud@nationalbank.com",
                    PhoneNumber = "01012345678",
                    HireDate = new DateTime(2018, 3, 1)
                },
                new Manager
                {
                    Id = 2,
                    FullName = "Laila Samir",
                    Email = "laila.samir@nationalbank.com",
                    PhoneNumber = "01098765432",
                    HireDate = new DateTime(2020, 7, 15)
                });
        }
    }
}
