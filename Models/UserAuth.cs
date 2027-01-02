using System.ComponentModel.DataAnnotations;

namespace studentManagement.Models;

// Stores the teacher's login details in SQLite
public class UserAuth
{
    public int Id { get; set; } // EF Core automatically treats "Id" as Primary Key

    [Required, MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public string? PinHash { get; set; } // "?" means optional (can be null)

    [Required, MaxLength(150)]
    public string SecurityQuestion { get; set; } = string.Empty;

    [Required]
    public string SecurityAnswerHash { get; set; } = string.Empty;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}