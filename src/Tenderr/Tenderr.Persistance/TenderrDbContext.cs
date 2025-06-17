using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Tenderr.Domain.Entities;

namespace Tenderr.Persistance;

    public class TenderrDbContext(DbContextOptions<TenderrDbContext> options) : IdentityDbContext<User>(options)
    {
    protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // This is crucial - sets up Identity tables

            // Configure your ApplicationUser entity
            builder.Entity<User>(entity =>
            {
                entity.Property(e => e.FirstName).HasMaxLength(50).IsRequired();
                entity.Property(e => e.LastName).HasMaxLength(50).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
            });

            // Add any other entity configurations here
        }
    }
