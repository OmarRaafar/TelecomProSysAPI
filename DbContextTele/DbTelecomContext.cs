using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ModelTele;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbContextTele
{
    public class DbTelecomContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {
        public DbTelecomContext(DbContextOptions<DbTelecomContext> options) : base(options)
        {

        }



        public virtual DbSet<UsageRecord> UsageRecord { get; set; }
        public virtual DbSet<Subscriber> Subscriber { get; set; }
        public virtual DbSet<Bill> Bill { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Subscriber>()
                .HasMany(s => s.UsageRecords)
                .WithOne(u => u.Subscriber)
                .HasForeignKey(u => u.SubscriberId);

            modelBuilder.Entity<Subscriber>()
                .HasMany(s => s.Bills)
                .WithOne(b => b.Subscriber)
                .HasForeignKey(b => b.SubscriberId);
        }
    }
}