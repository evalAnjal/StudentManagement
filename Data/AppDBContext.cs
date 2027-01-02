using Microsoft.EntityFrameworkCore;
using studentManagement.Models;

namespace studentManagement.Data;

// Bridge between your C# classes and the local SQLite file (sgms.db)
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Each DbSet<T> becomes a table in SQLite
    public DbSet<UserAuth> UsersAuth => Set<UserAuth>();
    public DbSet<ProgrammeClass> ProgrammeClasses => Set<ProgrammeClass>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Subject> Subjects => Set<Subject>();
    public DbSet<Assessment> Assessments => Set<Assessment>();

    // Fluent API: extra rules enforced directly by SQLite
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // No duplicate teacher usernames
        modelBuilder.Entity<UserAuth>()
            .HasIndex(u => u.Username)
            .IsUnique();

        // No duplicate student IDs (e.g. "22016032")
        modelBuilder.Entity<Student>()
            .HasIndex(s => s.StudentCode)
            .IsUnique();

        // No duplicate subject codes (e.g. "CS6004NI")
        modelBuilder.Entity<Subject>()
            .HasIndex(s => s.Code)
            .IsUnique();

        // If a Subject is deleted, automatically delete its Assessment components
        modelBuilder.Entity<Assessment>()
            .HasOne(a => a.Subject)
            .WithMany(s => s.Assessments)
            .HasForeignKey(a => a.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}