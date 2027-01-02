using System.ComponentModel.DataAnnotations;

namespace studentManagement.Models;

// Represents a programme, semester, or class group (e.g. "BSc (Hons) Computing - L6")
public class ProgrammeClass
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Code { get; set; } = string.Empty; // e.g. "L6C1"

    public int Semester { get; set; } = 1; // e.g. 1, 2, 3...

    // Navigation property: one class can have many students
    public List<Student> Students { get; set; } = new();
}