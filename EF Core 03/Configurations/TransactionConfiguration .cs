using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EF_Core_03.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_03.Configurations
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.ToTable("Transactions");

            builder.HasKey(t => t.TransactionNumber);

            builder.Property(t => t.TransactionDate).HasColumnType("datetime2");
            builder.Property(t => t.Amount).HasPrecision(18, 2);
            builder.Property(t => t.Note).HasMaxLength(250);

            builder.Property(t => t.TransactionType)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.HasOne(t => t.Account)
                   .WithMany(a => a.Transactions)
                   .HasForeignKey(t => t.AccountNumber)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
