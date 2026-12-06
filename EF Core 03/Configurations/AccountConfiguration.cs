using EF_Core_03.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EF_Core_03.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_03.Configurations
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.ToTable("Accounts");

            builder.HasKey(a => a.AccountNumber);

            builder.Property(a => a.AccountNumber).HasMaxLength(20);

            builder.Property(a => a.AccountType)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.Property(a => a.CurrentBalance).HasPrecision(18, 2);
            builder.Property(a => a.OpeningDate).HasColumnType("date");

            builder.HasOne(a => a.Branch)
                   .WithMany(b => b.Accounts)
                   .HasForeignKey(a => a.BranchCode)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new Account
                {
                    AccountNumber = "2001-CUR",
                    AccountType = AccountType.Current,
                    CurrentBalance = 15400.00m,
                    OpeningDate = new DateTime(2022, 1, 10),
                    BranchCode = "CAI-01"
                },
                new Account
                {
                    AccountNumber = "3000-BUS",
                    AccountType = AccountType.Business,
                    CurrentBalance = 120000.00m,
                    OpeningDate = new DateTime(2021, 6, 1),
                    BranchCode = "ALX-01"
                });
        }
    }
}
