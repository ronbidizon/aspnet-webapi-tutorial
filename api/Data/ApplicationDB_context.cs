using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace api.Data
{
    public class ApplicationDB_context : IdentityDbContext<api.Models.AppUser>
    {
        public ApplicationDB_context(DbContextOptions<ApplicationDB_context> options) : base(options)
        {
        }

        public DbSet<api.Models.Stock> Stocks { get; set; }
        public DbSet<api.Models.Comment> Comments { get; set; }
        public DbSet<api.Models.Portfolio> Portfolios { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<api.Models.Portfolio>(x => x.HasKey(p => new { p.AppUserId, p.StockId }));

            builder.Entity<api.Models.Portfolio>()
                .HasOne(u => u.AppUser)
                .WithMany(u => u.Portfolios)
                .HasForeignKey(p => p.AppUserId);
            
            builder.Entity<api.Models.Portfolio>()
                .HasOne(s => s.Stock)
                .WithMany(s => s.Portfolios)
                .HasForeignKey(p => p.StockId);

            List<IdentityRole> roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Id = "1",
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = "Admin"
                },
                new IdentityRole
                {
                    Id = "2",
                    Name = "User",
                    NormalizedName = "USER",
                    ConcurrencyStamp = "User"
                }
            };

            builder.Entity<IdentityRole>().HasData(roles);
        }
    }
}