using ALMS.Web.Models.Identity;
using ALMS.Web.Models.Audit;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ALMS.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<MemberProfile> MemberProfiles { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<MemberProfile>()
                .HasIndex(m => m.MembershipNumber)
                .IsUnique();

            builder.Entity<MemberProfile>()
                .HasIndex(m => m.UserId)
                .IsUnique();

            builder.Entity<MemberProfile>()
                .HasOne(m => m.User)
                .WithOne()
                .HasForeignKey<MemberProfile>(m => m.UserId);
        }
    }
}