using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SecurityMasterclass.EntityLayer.Concrete;

namespace SecurityMasterclass.DataAccessLayer.Concrete
{
    public class Context : IdentityDbContext<AppUser, AppRole, string>
    {
        public Context(DbContextOptions<Context> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<AppUser>()
                .HasOne(x => x.Company)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.Entity<CompanyRole>()
    .HasOne(x => x.Company)
    .WithMany(x => x.CompanyRoles)
    .HasForeignKey(x => x.CompanyId)
    .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CompanyRole>()
    .HasIndex(x => new { x.CompanyId, x.Name })
    .IsUnique();

            builder.Entity<AppUser>()
    .HasOne(x => x.CompanyRole)
    .WithMany()
    .HasForeignKey(x => x.CompanyRoleId)
    .OnDelete(DeleteBehavior.Restrict);
        }

        public DbSet<Message> Messages { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<SecurityEvent> SecurityEvents { get; set; }
        public DbSet<Company> Companies { get; set; }

        public DbSet<CompanyRole> CompanyRoles { get; set; }
    }
}