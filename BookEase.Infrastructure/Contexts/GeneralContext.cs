using BookEase.BookEase.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookEase.Infrastructure.Contexts;

public partial class GeneralContext : DbContext
{
    public GeneralContext(DbContextOptions<GeneralContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<AppointmentsCalendar> AppointmentsCalendars { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Entity> Entities { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<ServicesEntity> ServicesEntities { get; set; }

    public virtual DbSet<Specialist> Specialists { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.AppointmentId).HasName("PK__APPOINTM__49B308C6AFD22E67");

            entity.Property(e => e.AppointmentId).ValueGeneratedNever();

            entity.HasOne(d => d.Specialist).WithMany(p => p.Appointments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__APPOINTME__SPECI__0E6E26BF");

            entity.HasOne(d => d.User).WithMany(p => p.Appointments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__APPOINTME__USER___0D7A0286");
        });

        modelBuilder.Entity<AppointmentsCalendar>(entity =>
        {
            entity.HasKey(e => new { e.DayOfMonth, e.Month, e.Year, e.SpecialistId }).HasName("PK__APPOINTM__C71C045AE2DAE727");

            entity.HasOne(d => d.Specialist).WithMany(p => p.AppointmentsCalendars)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__APPOINTME__SPECI__08B54D69");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__CATEGORI__E7DA297C31AA3DF8");

            entity.Property(e => e.CategoryId).ValueGeneratedNever();
        });

        modelBuilder.Entity<Entity>(entity =>
        {
            entity.HasKey(e => e.EntityId).HasName("PK__ENTITIES__2E73818B17A8A20F");

            entity.Property(e => e.EntityId).ValueGeneratedNever();

            entity.HasOne(d => d.Category).WithMany(p => p.Entities)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ENTITIES__CATEGO__7A672E12");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__PAYMENTS__D2C4FF462D014026");

            entity.Property(e => e.PaymentId).ValueGeneratedNever();

            entity.HasOne(d => d.Appointment).WithMany(p => p.Payments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PAYMENTS__APPOIN__123EB7A3");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__ROLES__5AC4D2221D4A10F8");

            entity.Property(e => e.RoleId).ValueGeneratedNever();
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.ServiceId).HasName("PK__SERVICES__30358F5A93233EF0");

            entity.Property(e => e.ServiceId).ValueGeneratedNever();
        });

        modelBuilder.Entity<ServicesEntity>(entity =>
        {
            entity.HasNoKey();

            entity.HasOne(d => d.Entity).WithMany()
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SERVICES___ENTIT__14270015");

            entity.HasOne(d => d.Service).WithMany()
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SERVICES___SERVI__151B244E");
        });

        modelBuilder.Entity<Specialist>(entity =>
        {
            entity.HasKey(e => e.SpecialistId).HasName("PK__SPECIALI__F0A919A3EAC9E95F");

            entity.Property(e => e.SpecialistId).ValueGeneratedNever();

            entity.HasOne(d => d.Service).WithMany(p => p.Specialists)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SPECIALIS__SERVI__00200768");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__USERS__F3BEEBFFAB902198");

            entity.Property(e => e.UserId).ValueGeneratedNever();

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__USERS__ROLE_ID__6383C8BA");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
