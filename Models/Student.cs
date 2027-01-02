using System.ComponentModel.DataAnnotations;

namespace studentManagement.Models;

// Represents one student in SQLite
public class Student
{
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string StudentCode { get; set; } = string.Empty; // e.g. "22016032" (London Met ID)

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress, MaxLength(100)]
    public string? Email { get; set; } // Optional

    [MaxLength(20)]
    public string? Phone { get; set; } // Optional

    // File path to the student's uploaded profile photo (NOT the raw image bytes!)
    public string? PhotoPath { get; set; }

    // Foreign Key linking this student to a ProgrammeClass
    public int ProgrammeClassId { get; set; }

    // Navigation property so C# can write student.ProgrammeClass.Name
    public ProgrammeClass? ProgrammeClass { get; set; }

    // Soft-delete flag: false = deactivated (keeps academic history safe)
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}