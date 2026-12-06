using EF_Core_03.Enums;
using EF_Core_03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_03.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.FullName).IsRequired().HasMaxLength(150);
            builder.Property(c => c.NationalId).IsRequired().HasMaxLength(20);
            builder.Property(c => c.DateOfBirth).HasColumnType("date");
            builder.Property(c => c.Email).IsRequired().HasMaxLength(200);
            builder.Property(c => c.PhoneNumber).IsRequired().HasMaxLength(20);
            builder.Property(c => c.Address).IsRequired().HasMaxLength(250);

            builder.Property(c => c.CustomerType)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.HasIndex(c => c.NationalId).IsUnique();

            builder.HasData(
                new Customer
                {
                    Id = 1,
                    FullName = "Ahmed Ali",
                    NationalId = "29001011234567",
                    DateOfBirth = new DateTime(1990, 1, 1),
                    Email = "ahmed.ali@example.com",
                    PhoneNumber = "01011112222",
                    Address = "10 Tahrir St, Cairo",
                    CustomerType = CustomerType.Individual
                },
                new Customer
                {
                    Id = 2,
                    FullName = "Nile Trading LLC",
                    NationalId = "28506151234567",
                    DateOfBirth = new DateTime(1985, 6, 15),
                    Email = "info@niletrading.com",
                    PhoneNumber = "01022223333",
                    Address = "7 Corniche Rd, Alexandria",
                    CustomerType = CustomerType.Business
                });
        }
    }
}
