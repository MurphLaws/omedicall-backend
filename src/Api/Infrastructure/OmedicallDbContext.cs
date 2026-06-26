using Microsoft.EntityFrameworkCore;
using Omedicall.Api.Domain;

namespace Omedicall.Api.Infrastructure;

public sealed class OmedicallDbContext(DbContextOptions<OmedicallDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<EmailVerificationToken> EmailVerificationTokens => Set<EmailVerificationToken>();
    
    public DbSet<Specialty> Specialties => Set<Specialty>();
    public DbSet<Location> Locations => Set<Location>();
    
    public DbSet<DoctorProfile> Doctors => Set<DoctorProfile>();
    public DbSet<DoctorSpecialty> DoctorSpecialties => Set<DoctorSpecialty>();
    
    public DbSet<PatientProfile> Patients => Set<PatientProfile>();
    
    public DbSet<Article> Articles => Set<Article>();
    
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // Users & Auth
        b.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Email).HasMaxLength(256);
            e.Property(u => u.FullName).HasMaxLength(200);
        });

        b.Entity<Role>(e =>
        {
            e.ToTable("roles");
            e.HasIndex(r => r.Name).IsUnique();
            e.Property(r => r.Name).HasMaxLength(50);
        });

        b.Entity<UserRole>(e =>
        {
            e.ToTable("user_roles");
            e.HasKey(ur => new { ur.UserId, ur.RoleId });
            e.HasOne(ur => ur.User).WithMany(u => u.UserRoles).HasForeignKey(ur => ur.UserId);
            e.HasOne(ur => ur.Role).WithMany(r => r.UserRoles).HasForeignKey(ur => ur.RoleId);
        });

        b.Entity<RefreshToken>(e =>
        {
            e.ToTable("refresh_tokens");
            e.HasIndex(rt => rt.Token);
            e.HasOne(rt => rt.User).WithMany().HasForeignKey(rt => rt.UserId);
        });

        b.Entity<EmailVerificationToken>(e =>
        {
            e.ToTable("email_verification_tokens");
            e.HasIndex(evt => evt.Token).IsUnique();
            e.HasIndex(evt => evt.UserId);
            e.HasOne(evt => evt.User).WithMany().HasForeignKey(evt => evt.UserId);
            e.Property(evt => evt.Token).HasMaxLength(256);
        });

        // Catalog
        b.Entity<Specialty>(e =>
        {
            e.ToTable("specialties");
            e.HasIndex(s => s.Name).IsUnique();
            e.Property(s => s.Name).HasMaxLength(120);
            e.Property(s => s.IconKey).HasMaxLength(40);
        });

        b.Entity<Location>(e =>
        {
            e.ToTable("locations");
            e.Property(l => l.Name).HasMaxLength(120);
        });

        // Providers
        b.Entity<DoctorProfile>(e =>
        {
            e.ToTable("doctor_profiles");
            e.HasIndex(d => d.UserId).IsUnique();
            e.Property(d => d.FullName).HasMaxLength(200);
            e.Property(d => d.PrimarySpecialtyName).HasMaxLength(120);
            e.Property(d => d.ConsultationFee).HasPrecision(10, 2);
        });

        b.Entity<DoctorSpecialty>(e =>
        {
            e.ToTable("doctor_specialties");
            e.HasKey(ds => new { ds.DoctorProfileId, ds.SpecialtyId });
            e.HasOne(ds => ds.DoctorProfile).WithMany(d => d.AdditionalSpecialties).HasForeignKey(ds => ds.DoctorProfileId);
            e.Property(ds => ds.SpecialtyName).HasMaxLength(120);
        });

        // Patients
        b.Entity<PatientProfile>(e =>
        {
            e.ToTable("patient_profiles");
            e.HasIndex(p => p.UserId).IsUnique();
            e.Property(p => p.FullName).HasMaxLength(200);
            e.Property(p => p.Gender).HasMaxLength(20);
        });

        // Content
        b.Entity<Article>(e =>
        {
            e.ToTable("articles");
            e.HasIndex(a => a.Slug).IsUnique();
            e.Property(a => a.Title).HasMaxLength(200);
            e.Property(a => a.Slug).HasMaxLength(200);
            e.Property(a => a.Category).HasMaxLength(80);
            e.Property(a => a.AuthorName).HasMaxLength(120);
        });

        // Notifications
        b.Entity<Notification>(e =>
        {
            e.ToTable("notifications");
            e.HasIndex(n => n.UserId);
            e.Property(n => n.Title).HasMaxLength(160);
        });
    }
}
