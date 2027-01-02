using System.ComponentModel.DataAnnotations;

namespace studentManagement.Models;

// Fixed list of assessment types required by the coursework scenario
public enum AssessmentType
{
    Coursework,
    PracticalExam,
    GroupCoursework,
    UnseenExam
}

// Represents one assessment component belonging to a Subject
public class Assessment
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Title { get; set; } = string.Empty; // e.g. "Individual Coursework 1"

    public AssessmentType Type { get; set; } = AssessmentType.Coursework;

    [Range(1, 1000)]
    public double MaxMarks { get; set; } = 100; // Must be > 0

    [Range(1, 100)]
    public double WeightPercentage { get; set; } // All components for a subject must total 100

    // Foreign Key linking this assessment back to its Subject
    public int SubjectId { get; set; }
    public Subject? Subject { get; set; }
}