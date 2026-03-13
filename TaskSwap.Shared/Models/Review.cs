using System.ComponentModel.DataAnnotations;

namespace TaskSwap.Shared.Models;

public class Review
{
    public int Id { get; set; }

    public int SessionId { get; set; }
    public TaskSession? Session { get; set; }

    public int FromUserId { get; set; }
    public User? FromUser { get; set; }

    public int ToUserId { get; set; }
    public User? ToUser { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; } = 5;

    public string Comment { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}