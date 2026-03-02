using Microsoft.EntityFrameworkCore;
using TimesheetHRAPI.Models;

namespace TimesheetHRAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Timesheet> Timesheets { get; set; }
        public DbSet<TimesheetEntry> TimesheetEntries { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<OvertimeRule> OvertimeRules { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<Attendance> Attendances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ─── User ─────────────────────────────────────────────────
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.HasIndex(u => u.Username).IsUnique();
                entity.HasIndex(u => u.Email).IsUnique();
                entity.HasIndex(u => u.EmployeeId).IsUnique().HasFilter("[EmployeeId] IS NOT NULL");
                entity.Property(u => u.Username).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(200);
                entity.Property(u => u.Role).HasConversion<string>();

                // Self-referential supervisor
                entity.HasOne(u => u.Supervisor)
                    .WithMany(u => u.Subordinates)
                    .HasForeignKey(u => u.SupervisorId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ─── Project ──────────────────────────────────────────────
            modelBuilder.Entity<Project>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.HasIndex(p => p.Code).IsUnique();
                entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
                entity.Property(p => p.Code).IsRequired().HasMaxLength(50);
                entity.Property(p => p.BudgetHours).HasColumnType("decimal(10,2)");
                entity.Property(p => p.Status).HasConversion<string>();
            });

            // ─── Timesheet ────────────────────────────────────────────
            modelBuilder.Entity<Timesheet>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.TotalHours).HasColumnType("decimal(8,2)");
                entity.Property(t => t.OvertimeHours).HasColumnType("decimal(8,2)");
                entity.Property(t => t.Period).HasConversion<string>();
                entity.Property(t => t.Status).HasConversion<string>();

                entity.HasOne(t => t.Employee)
                    .WithMany(u => u.Timesheets)
                    .HasForeignKey(t => t.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.ReviewedBy)
                    .WithMany()
                    .HasForeignKey(t => t.ReviewedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ─── TimesheetEntry ───────────────────────────────────────
            modelBuilder.Entity<TimesheetEntry>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.HoursWorked).HasColumnType("decimal(6,2)");
                entity.Property(e => e.OvertimeHours).HasColumnType("decimal(6,2)");

                entity.HasOne(e => e.Timesheet)
                    .WithMany(t => t.Entries)
                    .HasForeignKey(e => e.TimesheetId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Employee)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Project)
                    .WithMany(p => p.TimesheetEntries)
                    .HasForeignKey(e => e.ProjectId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ─── OvertimeRule ─────────────────────────────────────────
            modelBuilder.Entity<OvertimeRule>(entity =>
            {
                entity.HasKey(o => o.Id);
                entity.Property(o => o.Name).IsRequired().HasMaxLength(100);
                entity.Property(o => o.StandardHoursPerDay).HasColumnType("decimal(5,2)");
                entity.Property(o => o.StandardHoursPerWeek).HasColumnType("decimal(5,2)");
                entity.Property(o => o.OvertimeMultiplier).HasColumnType("decimal(4,2)");
                entity.Property(o => o.DoubleTimeMultiplier).HasColumnType("decimal(4,2)");
                entity.Property(o => o.DoubleTimeThresholdHours).HasColumnType("decimal(5,2)");
                entity.Property(o => o.CalculationType).HasConversion<string>();
            });

            // ─── LeaveRequest ─────────────────────────────────────────
            modelBuilder.Entity<LeaveRequest>(entity =>
            {
                entity.HasKey(l => l.Id);
                entity.Property(l => l.TotalDays).HasColumnType("decimal(5,1)");
                entity.Property(l => l.LeaveType).HasConversion<string>();
                entity.Property(l => l.Status).HasConversion<string>();

                entity.HasOne(l => l.Employee)
                    .WithMany(u => u.LeaveRequests)
                    .HasForeignKey(l => l.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(l => l.ReviewedBy)
                    .WithMany()
                    .HasForeignKey(l => l.ReviewedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ─── Attendance ───────────────────────────────────────────
            modelBuilder.Entity<Attendance>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.HasIndex(a => new { a.UserId, a.Date }).IsUnique();
                entity.Property(a => a.HoursWorked).HasColumnType("decimal(6,2)");
                entity.Property(a => a.Status).HasConversion<string>();

                entity.HasOne(a => a.Employee)
                    .WithMany(u => u.Attendances)
                    .HasForeignKey(a => a.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.CreatedByHR)
                    .WithMany()
                    .HasForeignKey(a => a.CreatedByHRId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ─── Seed Data ────────────────────────────────────────────
            // Default overtime rule
            modelBuilder.Entity<OvertimeRule>().HasData(new OvertimeRule
            {
                Id = 1,
                Name = "Standard Company Policy",
                Description = "Default overtime policy: 1.5x after 8hrs/day or 40hrs/week, 2x after 12hrs/day",
                CalculationType = OvertimeCalculationType.Weekly,
                StandardHoursPerDay = 8m,
                StandardHoursPerWeek = 40m,
                OvertimeMultiplier = 1.5m,
                DoubleTimeMultiplier = 2.0m,
                DoubleTimeThresholdHours = 12m,
                IsActive = true,
                EffectiveFrom = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });

            // Default projects
            modelBuilder.Entity<Project>().HasData(
                new Project { Id = 1, Name = "Internal Operations", Code = "INT-OPS", Description = "Internal company operations", Status = ProjectStatus.Active, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
                new Project { Id = 2, Name = "General Admin", Code = "GEN-ADM", Description = "Administrative tasks", Status = ProjectStatus.Active, IsActive = true, CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
            );
        }
    }
}
