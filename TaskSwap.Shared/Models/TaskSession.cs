namespace TaskSwap.Shared.Models;

public class TaskSession
{
    public int Id { get; set; }

    public int TaskRequestId { get; set; }
    public TaskRequest? TaskRequest { get; set; }

    public int HelperId { get; set; }
    public User? Helper { get; set; }

    public string RoomId { get; set; } = Guid.NewGuid().ToString("N")[..8];

    public SessionStatus Status { get; set; } = SessionStatus.Scheduled;

    public DateTime? StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public int? ActualMinutes { get; set; }

    public bool CreatorConfirmed { get; set; }
    public bool HelperConfirmed { get; set; }

    public string? CreatorNotes { get; set; }
    public string? HelperNotes { get; set; }

    public Review? Review { get; set; }
}
