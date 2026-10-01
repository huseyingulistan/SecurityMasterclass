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

            // =========================================
            // APP USER -> COMPANY
            // =========================================

            builder.Entity<AppUser>()
                .HasOne(x => x.Company)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);


            // =========================================
            // COMPANY ROLE -> COMPANY
            // =========================================

            builder.Entity<CompanyRole>()
                .HasOne(x => x.Company)
                .WithMany(x => x.CompanyRoles)
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);


            // =========================================
            // COMPANY ROLE UNIQUE INDEX
            // Aynı firmada aynı isimde iki rol olmasın.
            // =========================================

            builder.Entity<CompanyRole>()
                .HasIndex(x => new
                {
                    x.CompanyId,
                    x.Name
                })
                .IsUnique();


            // =========================================
            // APP USER -> COMPANY ROLE
            // =========================================

            builder.Entity<AppUser>()
                .HasOne(x => x.CompanyRole)
                .WithMany()
                .HasForeignKey(x => x.CompanyRoleId)
                .OnDelete(DeleteBehavior.Restrict);


            // =========================================
            // MESSAGE -> COMPANY
            // Mesaj hangi tenant'a ait kalıcı olarak tutulur.
            // =========================================

            builder.Entity<Message>()
                .HasOne(x => x.Company)
                .WithMany()
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Restrict);
        }


        // =========================================
        // DB SETS
        // =========================================

        public DbSet<Message> Messages { get; set; } = null!;

        public DbSet<AuditLog> AuditLogs { get; set; } = null!;

        public DbSet<SecurityEvent> SecurityEvents { get; set; } = null!;

        public DbSet<Company> Companies { get; set; } = null!;

        public DbSet<CompanyRole> CompanyRoles { get; set; } = null!;

        public DbSet<SystemSetting> SystemSettings { get; set; } = null!;

        public DbSet<SecuritySetting> SecuritySettings { get; set; } = null!;

        public DbSet<EmailSetting> EmailSettings { get; set; }

        public DbSet<NotificationSetting> NotificationSettings { get; set; }

        public DbSet<Notification> Notifications { get; set; }

    }
}