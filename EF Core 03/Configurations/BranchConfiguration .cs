using EF_Core_03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_03.Configurations
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.ToTable("Branches");

            builder.HasKey(b => b.Code);

            builder.Property(b => b.Code).HasMaxLength(10);
            builder.Property(b => b.Name).IsRequired().HasMaxLength(100);
            builder.Property(b => b.Address).IsRequired().HasMaxLength(250);
            builder.Property(b => b.PhoneNumber).IsRequired().HasMaxLength(20);

            builder.HasOne(b => b.Manager)
                   .WithOne(m => m.Branch)
                   .HasForeignKey<Branch>(b => b.ManagerId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new Branch
                {
                    Code = "CAI-01",
                    Name = "Cairo Main Branch",
                    Address = "12 Tahrir Square, Cairo",
                    PhoneNumber = "0227945000",
                    ManagerId = 1
                },
                new Branch
                {
                    Code = "ALX-01",
                    Name = "Alexandria Branch",
                    Address = "5 Corniche Road, Alexandria",
                    PhoneNumber = "034865000",
                    ManagerId = 2
                });
        }
    }
}
