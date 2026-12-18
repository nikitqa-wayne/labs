using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ticket> AccessRequests => Set<Ticket>();

    public DbSet<User> Users => Set<User>();

    public DbSet<NetworkContour> NetworkContours => Set<NetworkContour>();

    public DbSet<Role> Roles => Set<Role>();

    public DbSet<AccessStatus> Statuses => Set<AccessStatus>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureRoles(modelBuilder);
        ConfigureStatuses(modelBuilder);
        ConfigureUsers(modelBuilder);
        ConfigureNetworkContours(modelBuilder);
        ConfigureAccessRequests(modelBuilder);
        SeedReferenceData(modelBuilder);
    }

    private static void ConfigureRoles(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Role>();

        entity.ToTable("roles");
        entity.HasKey(x => x.Code).HasName("pk_roles");

        entity.Property(x => x.Code)
            .HasColumnName("code")
            .HasMaxLength(32)
            .IsRequired();

        entity.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(120)
            .IsRequired();
    }

    private static void ConfigureStatuses(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<AccessStatus>();

        entity.ToTable("statuses");
        entity.HasKey(x => x.Code).HasName("pk_statuses");

        entity.Property(x => x.Code)
            .HasColumnName("code")
            .HasMaxLength(16)
            .IsRequired();

        entity.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(120)
            .IsRequired();
    }

    private static void ConfigureUsers(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<User>();

        entity.ToTable("users", table =>
        {
            table.HasCheckConstraint(
                "ck_users_login",
                "login ~ '^[a-z0-9][a-z0-9._-]{2,63}$'");
            table.HasCheckConstraint(
                "ck_users_role",
                "role IN ('Employee', 'SecurityAdmin', 'SecurityHead')");
            table.HasCheckConstraint(
                "ck_users_full_name_length",
                "char_length(btrim(full_name)) BETWEEN 1 AND 120");
        });

        entity.HasKey(x => x.Id).HasName("pk_users");
        entity.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        entity.Property(x => x.Login)
            .HasColumnName("login")
            .HasMaxLength(64)
            .IsRequired();

        entity.Property(x => x.FullName)
            .HasColumnName("full_name")
            .HasMaxLength(120)
            .IsRequired();

        entity.Property(x => x.Role)
            .HasColumnName("role")
            .HasMaxLength(32)
            .IsRequired();

        entity.Property(x => x.PasswordHash)
            .HasColumnName("password_hash")
            .HasMaxLength(255)
            .IsRequired();

        entity.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();

        entity.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()")
            .IsRequired();

        entity.HasIndex(x => x.Login)
            .IsUnique()
            .HasDatabaseName("ux_users_login");

        entity.HasIndex(x => x.Role)
            .HasDatabaseName("ix_users_role");

        entity.HasOne(x => x.RoleReference)
            .WithMany(x => x.Users)
            .HasForeignKey(x => x.Role)
            .HasPrincipalKey(x => x.Code)
            .HasConstraintName("fk_users_role")
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigureNetworkContours(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<NetworkContour>();

        entity.ToTable("network_contours", table =>
        {
            table.HasCheckConstraint(
                "ck_network_contours_code",
                "code ~ '^[A-Z][A-Z0-9_-]{1,31}$'");
            table.HasCheckConstraint(
                "ck_network_contours_name_length",
                "char_length(btrim(name)) BETWEEN 1 AND 120");
        });

        entity.HasKey(x => x.Id).HasName("pk_network_contours");
        entity.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        entity.Property(x => x.Code)
            .HasColumnName("code")
            .HasMaxLength(32)
            .IsRequired();

        entity.Property(x => x.Name)
            .HasColumnName("name")
            .HasMaxLength(120)
            .IsRequired();

        entity.Property(x => x.Description)
            .HasColumnName("description")
            .HasMaxLength(500);

        entity.Property(x => x.IsActive)
            .HasColumnName("is_active")
            .HasDefaultValue(true)
            .IsRequired();

        entity.HasIndex(x => x.Code)
            .IsUnique()
            .HasDatabaseName("ux_network_contours_code");
    }

    private static void ConfigureAccessRequests(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Ticket>();

        entity.ToTable("access_requests", table =>
        {
            table.HasCheckConstraint(
                "ck_access_requests_number_format",
                "request_number ~ '^VPN-[0-9]{4}-[0-9]{3}$'");
            table.HasCheckConstraint(
                "ck_access_requests_purpose_length",
                "char_length(btrim(purpose)) BETWEEN 5 AND 80");
            table.HasCheckConstraint(
                "ck_access_requests_justification_length",
                "char_length(btrim(justification)) BETWEEN 10 AND 500");
            table.HasCheckConstraint(
                "ck_access_requests_status",
                "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
            table.HasCheckConstraint(
                "ck_access_requests_cancel_reason",
                "status <> 'Cancelled' OR (cancel_reason IS NOT NULL AND char_length(btrim(cancel_reason)) BETWEEN 5 AND 300)");
            table.HasCheckConstraint(
                "ck_access_requests_dates",
                "updated_at >= created_at");
        });

        entity.HasKey(x => x.Id).HasName("pk_access_requests");
        entity.Property(x => x.Id)
            .HasColumnName("id")
            .UseIdentityAlwaysColumn();

        entity.Property(x => x.RequestNumber)
            .HasColumnName("request_number")
            .HasMaxLength(20)
            .IsRequired();

        entity.Property(x => x.Purpose)
            .HasColumnName("purpose")
            .HasMaxLength(80)
            .IsRequired();

        entity.Property(x => x.Justification)
            .HasColumnName("justification")
            .HasMaxLength(500)
            .IsRequired();

        entity.Property(x => x.Status)
            .HasColumnName("status")
            .HasMaxLength(16)
            .HasDefaultValue("New")
            .IsRequired();

        entity.Property(x => x.ContourId)
            .HasColumnName("contour_id")
            .IsRequired();

        entity.Property(x => x.CreatedByUserId)
            .HasColumnName("created_by_user_id")
            .IsRequired();

        entity.Property(x => x.AssigneeUserId)
            .HasColumnName("assignee_user_id");

        entity.Property(x => x.CancelReason)
            .HasColumnName("cancel_reason")
            .HasMaxLength(300);

        entity.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()")
            .IsRequired();

        entity.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at")
            .HasDefaultValueSql("now()")
            .IsRequired();

        entity.HasIndex(x => x.RequestNumber)
            .IsUnique()
            .HasDatabaseName("ux_access_requests_number");

        entity.HasIndex(x => x.Status)
            .HasDatabaseName("ix_access_requests_status");

        entity.HasIndex(x => x.ContourId)
            .HasDatabaseName("ix_access_requests_contour");

        entity.HasIndex(x => x.CreatedByUserId)
            .HasDatabaseName("ix_access_requests_created_by");

        entity.HasIndex(x => x.AssigneeUserId)
            .HasDatabaseName("ix_access_requests_assignee");

        entity.HasIndex(x => x.CreatedAt)
            .IsDescending()
            .HasDatabaseName("ix_access_requests_created_at");

        entity.HasOne(x => x.Contour)
            .WithMany(x => x.Requests)
            .HasForeignKey(x => x.ContourId)
            .HasConstraintName("fk_access_requests_contour")
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(x => x.CreatedBy)
            .WithMany(x => x.CreatedRequests)
            .HasForeignKey(x => x.CreatedByUserId)
            .HasConstraintName("fk_access_requests_author")
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(x => x.Assignee)
            .WithMany(x => x.AssignedRequests)
            .HasForeignKey(x => x.AssigneeUserId)
            .HasConstraintName("fk_access_requests_assignee")
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(x => x.StatusReference)
            .WithMany(x => x.Requests)
            .HasForeignKey(x => x.Status)
            .HasPrincipalKey(x => x.Code)
            .HasConstraintName("fk_access_requests_status")
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void SeedReferenceData(ModelBuilder modelBuilder)
    {
        var seededAt = new DateTimeOffset(
            2026, 10, 1, 8, 0, 0, TimeSpan.FromHours(3));

        modelBuilder.Entity<Role>().HasData(
            new Role { Code = "Employee", Name = "Сотрудник" },
            new Role { Code = "SecurityAdmin", Name = "Администратор ИБ" },
            new Role { Code = "SecurityHead", Name = "Начальник отдела ИБ" });

        modelBuilder.Entity<AccessStatus>().HasData(
            new AccessStatus { Code = "New", Name = "Новая" },
            new AccessStatus { Code = "InProgress", Name = "В обработке" },
            new AccessStatus { Code = "Closed", Name = "Выполнено" },
            new AccessStatus { Code = "Cancelled", Name = "Отклонено" });

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Login = "i.petrov",
                FullName = "Петров Иван Сергеевич",
                Role = "Employee",
                PasswordHash = "AQAAAAIAAYagAAAAEDiCTxfEYrCAHRvd/pK6G0ABmRF1fuORfborDFscb3ohof/gp+4CFHstz7Xecd5e7Q==",
                IsActive = true,
                CreatedAt = seededAt,
            },
            new User
            {
                Id = 2,
                Login = "a.smirnova",
                FullName = "Смирнова Анна Павловна",
                Role = "SecurityAdmin",
                PasswordHash = "AQAAAAIAAYagAAAAEJbRcl8w4FMY+xvsBjpsVgp8SamvpXVbfO7iGG3UjQ8AmmT+GFyicKKMQ3dmniNDVw==",
                IsActive = true,
                CreatedAt = seededAt,
            },
            new User
            {
                Id = 3,
                Login = "d.orlov",
                FullName = "Орлов Дмитрий Викторович",
                Role = "SecurityAdmin",
                PasswordHash = "AQAAAAIAAYagAAAAENHdJMkkhp3pJNiHrHQFPKMshvDD9c4Y5FjoFrNTQcniBnFNN74grkzKPdwdALJfGA==",
                IsActive = true,
                CreatedAt = seededAt,
            },
            new User
            {
                Id = 4,
                Login = "e.volkova",
                FullName = "Волкова Елена Михайловна",
                Role = "SecurityHead",
                PasswordHash = "AQAAAAIAAYagAAAAEFcPCMAZlkMkfSS6L7WYtfGF1/5seVaC+LHqpcAx57fVybJnAY75xluo+Nm0adIvdQ==",
                IsActive = true,
                CreatedAt = seededAt,
            },
            new User
            {
                Id = 5,
                Login = "m.kozlov",
                FullName = "Козлов Максим Андреевич",
                Role = "SecurityAdmin",
                PasswordHash = "AQAAAAIAAYagAAAAEJrBDQTOp+Xhw3z+gS9CbUxqF/+J9eQTgN2RZCzWsflT/+kx4Vh/ioxu+8cGEWGDyg==",
                IsActive = true,
                CreatedAt = seededAt,
            },
            new User
            {
                Id = 6,
                Login = "s.ivanova",
                FullName = "Иванова Светлана Олеговна",
                Role = "Employee",
                PasswordHash = "AQAAAAIAAYagAAAAEE91WIhm+vjMC4dH9JdZc+L4NAAYglvpdsG7z+BDgg+QBlN4Lk8Rwr8fAaS7jigPlQ==",
                IsActive = true,
                CreatedAt = seededAt,
            });

        modelBuilder.Entity<NetworkContour>().HasData(
            new NetworkContour
            {
                Id = 1,
                Code = "CORP",
                Name = "Корпоративный контур",
                Description = "Основные информационные системы и файловые ресурсы компании.",
                IsActive = true,
            },
            new NetworkContour
            {
                Id = 2,
                Code = "DMZ",
                Name = "Демилитаризованная зона",
                Description = "Публичные сервисы, доступные из внешней сети.",
                IsActive = true,
            },
            new NetworkContour
            {
                Id = 3,
                Code = "OT",
                Name = "Технологический контур",
                Description = "АСУ ТП и оборудование производственного участка.",
                IsActive = true,
            });
    }
}
