using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskSwap.Api.Data;
using TaskSwap.Shared.DTOs;

namespace TaskSwap.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ProfileController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<object>> GetProfile()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        var user = await _context.Users
            .Include(u => u.ReceivedReviews)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            return NotFound();

        var stats = new
        {
            user.Id,
            user.UserName,
            user.Email,
            user.FullName,
            user.BalanceMinutes,
            user.Rating,
            user.CompletedTasks,
            user.CreatedAt,
            ReviewsCount = user.ReceivedReviews?.Count ?? 0
        };

        return Ok(stats);
    }

    [HttpGet("balance")]
    public async Task<ActionResult<int>> GetBalance()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

        var user = await _context.Users.FindAsync(userId);
        if (user == null)
            return NotFound();

        return Ok(user.BalanceMinutes);
    }
}