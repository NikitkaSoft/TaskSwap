using System.ComponentModel.DataAnnotations;

namespace TaskSwap.Shared.Models;

public class TaskRequest
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public TaskCategory Category { get; set; }

    [Range(5, 180)]
    public int EstimatedMinutes { get; set; }

    public TaskStatus Status { get; set; } = TaskStatus.Open;

    public int CreatorId { get; set; }
    public User? Creator { get; set; }

    public int? HelperId { get; set; }
    public User? Helper { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public TaskSession? Session { get; set; }
}