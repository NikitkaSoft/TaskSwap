using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskSwap.Api.Data;
using TaskSwap.Shared.DTOs;
using TaskSwap.Shared.Models;

using TaskStatus = TaskSwap.Shared.Models.TaskStatus;

namespace TaskSwap.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TasksController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetOpenTasks()
    {
        var tasks = await _context.Tasks
            .Include(t => t.Creator)
            .Include(t => t.Session)
            .Where(t => t.Status == TaskStatus.Open)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description.Length > 100 ? t.Description.Substring(0, 100) + "..." : t.Description,
                CategoryName = GetCategoryName(t.Category),
                EstimatedMinutes = t.EstimatedMinutes,
                Status = t.Status.ToString(),
                CreatorId = t.CreatorId,
                CreatorName = t.Creator != null ? t.Creator.FullName : "Unknown",
                CreatorRating = t.Creator != null ? t.Creator.Rating : 0,
                CreatedAt = t.CreatedAt,
                SessionId = t.Session != null ? t.Session.Id : null,
                RoomId = t.Session != null ? t.Session.RoomId : null
            })
            .ToListAsync();

        return Ok(tasks);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<TaskDetailDto>> GetTask(int id)
    {
        var task = await _context.Tasks
            .Include(t => t.Creator)
            .Include(t => t.Helper)
            .Include(t => t.Session)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null)
            return NotFound();

        var dto = new TaskDetailDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            CategoryName = GetCategoryName(task.Category),
            EstimatedMinutes = task.EstimatedMinutes,
            Status = task.Status.ToString(),
            CreatorId = task.CreatorId,
            CreatorName = task.Creator?.FullName ?? "Unknown",
            CreatorRating = task.Creator?.Rating ?? 0,
            HelperId = task.HelperId,
            HelperName = task.Helper?.FullName,
            CreatedAt = task.CreatedAt,
            StartedAt = task.StartedAt,
            Session = task.Session != null ? new TaskSessionDto
            {
                Id = task.Session.Id,
                RoomId = task.Session.RoomId,
                Status = task.Session.Status.ToString(),
                StartedAt = task.Session.StartedAt,
                ActualMinutes = task.Session.ActualMinutes,
                CreatorConfirmed = task.Session.CreatorConfirmed,
                HelperConfirmed = task.Session.HelperConfirmed
            } : null
        };

        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<TaskDto>> CreateTask(CreateTaskDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var user = await _context.Users.FindAsync(userId);

        if (user == null)
            return Unauthorized();

        if (user.BalanceMinutes < dto.EstimatedMinutes)
            return BadRequest("Недостаточно минут на балансе");

        var task = new TaskRequest
        {
            Title = dto.Title,
            Description = dto.Description,
            Category = dto.Category,
            EstimatedMinutes = dto.EstimatedMinutes,
            CreatorId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTask), new { id = task.Id }, new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            CategoryName = GetCategoryName(task.Category),
            EstimatedMinutes = task.EstimatedMinutes,
            Status = task.Status.ToString(),
            CreatorId = task.CreatorId,
            CreatorName = user.FullName,
            CreatorRating = user.Rating,
            CreatedAt = task.CreatedAt
        });
    }

    [HttpPost("{id}/book")]
    public async Task<IActionResult> BookTask(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var user = await _context.Users.FindAsync(userId);

        if (user == null)
            return Unauthorized();

        var task = await _context.Tasks
            .Include(t => t.Creator)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null)
            return NotFound();

        if (task.CreatorId == userId)
            return BadRequest("Нельзя помогать самому себе");

        if (task.Status != TaskStatus.Open)
            return BadRequest("Задача уже занята");

        // Создаем сессию
        var session = new TaskSession
        {
            TaskRequestId = id,
            HelperId = userId,
            Status = SessionStatus.Scheduled,
            RoomId = GenerateRoomId()
        };

        task.Status = TaskStatus.InProgress;
        task.HelperId = userId;
        task.StartedAt = DateTime.UtcNow;

        _context.Sessions.Add(session);
        await _context.SaveChangesAsync();

        return Ok(new { sessionId = session.Id, roomId = session.RoomId });
    }

    [HttpPost("sessions/{id}/start")]
    public async Task<IActionResult> StartSession(int id)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        var session = await _context.Sessions
            .Include(s => s.TaskRequest)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (session == null)
            return NotFound();

        if (session.HelperId != userId && session.TaskRequest?.CreatorId != userId)
            return Forbid();

        if (session.Status == SessionStatus.Scheduled)
        {
            session.Status = SessionStatus.Active;
            session.StartedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        return Ok();
    }

    [HttpPost("sessions/{id}/complete")]
    public async Task<IActionResult> CompleteSession(int id, CompleteSessionDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        var session = await _context.Sessions
            .Include(s => s.TaskRequest)
            .ThenInclude(t => t.Creator)
            .Include(s => s.Helper)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (session == null)
            return NotFound();

        var isCreator = session.TaskRequest?.CreatorId == userId;
        var isHelper = session.HelperId == userId;

        if (!isCreator && !isHelper)
            return Forbid();

        if (isCreator)
        {
            session.CreatorConfirmed = true;
            session.CreatorNotes = dto.Notes;
        }
        else
        {
            session.HelperConfirmed = true;
            session.HelperNotes = dto.Notes;
        }

        session.ActualMinutes = dto.ActualMinutes;

        if (session.CreatorConfirmed && session.HelperConfirmed && session.TaskRequest != null)
        {
            session.Status = SessionStatus.Completed;
            session.EndedAt = DateTime.UtcNow;

            var task = session.TaskRequest;
            task.Status = TaskStatus.Completed;
            task.CompletedAt = DateTime.UtcNow;

            // Обновляем балансы
            if (task.Creator != null && session.Helper != null)
            {
                task.Creator.BalanceMinutes -= dto.ActualMinutes;
                session.Helper.BalanceMinutes += dto.ActualMinutes;
                session.Helper.CompletedTasks++;

                // Обновляем рейтинг помощника
                if (session.Helper.CompletedTasks > 0)
                {
                    session.Helper.Rating = ((session.Helper.Rating * (session.Helper.CompletedTasks - 1)) + 5) / session.Helper.CompletedTasks;
                }
            }
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            completed = session.CreatorConfirmed && session.HelperConfirmed,
            status = session.Status.ToString()
        });
    }

    [HttpGet("my")]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetMyTasks()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        var tasks = await _context.Tasks
            .Include(t => t.Creator)
            .Include(t => t.Helper)
            .Where(t => t.CreatorId == userId || t.HelperId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description.Length > 100 ? t.Description.Substring(0, 100) + "..." : t.Description,
                CategoryName = GetCategoryName(t.Category),
                EstimatedMinutes = t.EstimatedMinutes,
                Status = t.Status.ToString(),
                CreatorId = t.CreatorId,
                CreatorName = t.Creator != null ? t.Creator.FullName : "Unknown",
                HelperId = t.HelperId,
                HelperName = t.Helper != null ? t.Helper.FullName : null,
                CreatedAt = t.CreatedAt,
                StartedAt = t.StartedAt
            })
            .ToListAsync();

        return Ok(tasks);
    }

    private string GetCategoryName(TaskCategory category)
    {
        return category switch
        {
            TaskCategory.Tech => "Техника",
            TaskCategory.Education => "Обучение",
            TaskCategory.Pet => "Животные",
            TaskCategory.Design => "Дизайн",
            TaskCategory.Translation => "Переводы",
            _ => "Другое"
        };
    }

    private string GenerateRoomId()
    {
        return Guid.NewGuid().ToString("N")[..8].ToUpper();
    }
}