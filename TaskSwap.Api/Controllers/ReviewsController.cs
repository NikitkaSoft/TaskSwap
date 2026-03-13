using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskSwap.Api.Data;
using TaskSwap.Shared.DTOs;
using TaskSwap.Shared.Models;

namespace TaskSwap.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReviewsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ReviewsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateReview(CreateReviewDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        var session = await _context.Sessions
            .Include(s => s.TaskRequest)
            .FirstOrDefaultAsync(s => s.Id == dto.SessionId);

        if (session == null)
            return NotFound("Сессия не найдена");

        if (session.TaskRequest?.CreatorId != userId && session.HelperId != userId)
            return Forbid();

        if (session.Review != null)
            return BadRequest("Отзыв уже оставлен");

        var review = new Review
        {
            SessionId = dto.SessionId,
            FromUserId = userId,
            ToUserId = dto.ToUserId,
            Rating = dto.Rating,
            Comment = dto.Comment,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        // Обновляем рейтинг пользователя
        var user = await _context.Users
            .Include(u => u.ReceivedReviews)
            .FirstOrDefaultAsync(u => u.Id == dto.ToUserId);

        if (user != null && user.ReceivedReviews.Any())
        {
            user.Rating = user.ReceivedReviews.Average(r => r.Rating);
            await _context.SaveChangesAsync();
        }

        return Ok();
    }

    [HttpGet("user/{userId}")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<Review>>> GetUserReviews(int userId)
    {
        var reviews = await _context.Reviews
            .Include(r => r.FromUser)
            .Where(r => r.ToUserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return Ok(reviews);
    }
}