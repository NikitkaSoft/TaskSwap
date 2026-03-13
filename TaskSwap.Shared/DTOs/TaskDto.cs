using System.ComponentModel.DataAnnotations;
using TaskSwap.Shared.Models;

namespace TaskSwap.Shared.DTOs;

public class CreateTaskDto
{
    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public TaskCategory Category { get; set; }

    [Range(5, 180)]
    public int EstimatedMinutes { get; set; } = 30;
}

public class TaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int EstimatedMinutes { get; set; }
    public string Status { get; set; } = string.Empty;

    public int CreatorId { get; set; }
    public string CreatorName { get; set; } = string.Empty;
    public double CreatorRating { get; set; }

    public int? HelperId { get; set; }
    public string? HelperName { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? StartedAt { get; set; }

    public int? SessionId { get; set; }
    public string? RoomId { get; set; }
}

public class TaskDetailDto : TaskDto
{
    public TaskSessionDto? Session { get; set; }
}

public class TaskSessionDto
{
    public int Id { get; set; }
    public string RoomId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? StartedAt { get; set; }
    public int? ActualMinutes { get; set; }
    public bool CreatorConfirmed { get; set; }
    public bool HelperConfirmed { get; set; }
}

public class CompleteSessionDto
{
    public int ActualMinutes { get; set; }
    public string? Notes { get; set; }
}

public class CreateReviewDto
{
    public int SessionId { get; set; }
    public int ToUserId { get; set; }
    [Range(1, 5)]
    public int Rating { get; set; } = 5;
    public string Comment { get; set; } = string.Empty;
}