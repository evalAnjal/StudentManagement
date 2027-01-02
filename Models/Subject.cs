using System.ComponentModel.DataAnnotations;

namespace studentManagement.Models;

// Represents a module/subject taught in a semester (e.g. "CS6004NI - Application Development")
public class Subject
{
    public int Id { get; set; }

    [Required, MaxLength(20)]
    public string Code { get; set; } = string.Empty; // e.g. "CS6004NI"

    [Required, MaxLength(120)]
    public string Title { get; set; } = string.Empty; // e.g. "Application Development"

    public int Semester { get; set; } = 1;

    // Optional link to a ProgrammeClass
    public int? ProgrammeClassId { get; set; }
    public ProgrammeClass? ProgrammeClass { get; set; }

    // One subject can have multiple assessment components (weights must sum to 100%)
    public List<Assessment> Assessments { get; set; } = new();
}