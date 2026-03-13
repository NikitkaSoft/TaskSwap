using System.ComponentModel.DataAnnotations;

namespace TaskSwap.Shared.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    public string UserName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string FullName { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public int BalanceMinutes { get; set; } = 60; // Стартовый бонус

    public double Rating { get; set; } = 5.0;

    public int CompletedTasks { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Навигационные свойства
    public ICollection<TaskRequest> CreatedTasks { get; set; } = new List<TaskRequest>();
    public ICollection<TaskSession> HelperSessions { get; set; } = new List<TaskSession>();
    public ICollection<Review> ReceivedReviews { get; set; } = new List<Review>();
}