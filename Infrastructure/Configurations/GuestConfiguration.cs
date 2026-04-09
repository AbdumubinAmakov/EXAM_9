using System;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class GuestConfiguration : IEntityTypeConfiguration<Guest>
{
    public void Configure(EntityTypeBuilder<Guest> builder)
    {
        builder.HasKey(g => g.Id);

        builder.Property(g => g.FullName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(g => g.Phone)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(g => g.Phone)
            .IsUnique();

        builder.Property(g => g.Nationality)
            .HasMaxLength(100);
    }
}