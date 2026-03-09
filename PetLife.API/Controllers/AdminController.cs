using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetLife.Application.DTOs.Admin;
using PetLife.Application.DTOs.Common;
using PetLife.Infrastructure.Persistence;

namespace PetLife.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _db;
    public AdminController(AppDbContext db) => _db = db;

    [HttpGet("users")]
    public async Task<ActionResult<ApiResponse<IEnumerable<AdminUserDto>>>> GetUsers()
    {
        var users = await _db.Users.Select(u => new AdminUserDto(
            u.Id, $"{u.FirstName} {u.LastName}", u.Email,
            u.Role.ToString(), u.IsActive, u.IsEmailVerified, u.CreatedAt
        )).ToListAsync();
        return Ok(ApiResponse<IEnumerable<AdminUserDto>>.Ok(users));
    }

    [HttpPatch("users/{id:guid}/toggle-active")]
    public async Task<ActionResult<ApiResponse<string>>> ToggleUserActive(Guid id)
    {
        var user = await _db.Users.FindAsync(id);
        if (user == null) return NotFound();
        user.IsActive = !user.IsActive;
        await _db.SaveChangesAsync();
        return Ok(ApiResponse<string>.Ok($"User {(user.IsActive ? "activated" : "deactivated")}."));
    }

    [HttpPost("vets/{id:guid}/verify")]
    public async Task<ActionResult<ApiResponse<string>>> VerifyVet(Guid id, [FromBody] VerifyVetDto dto)
    {
        var vet = await _db.Veterinarians.FindAsync(id);
        if (vet == null) return NotFound();
        vet.IsVerified = dto.IsApproved;
        await _db.SaveChangesAsync();
        return Ok(ApiResponse<string>.Ok(dto.IsApproved ? "Vet verified." : "Vet rejected."));
    }

    [HttpPost("shops/{id:guid}/verify")]
    public async Task<ActionResult<ApiResponse<string>>> VerifyShop(Guid id, [FromBody] VerifyShopDto dto)
    {
        var shop = await _db.ShopOwners.FindAsync(id);
        if (shop == null) return NotFound();
        shop.IsVerified = dto.IsApproved;
        await _db.SaveChangesAsync();
        return Ok(ApiResponse<string>.Ok(dto.IsApproved ? "Shop verified." : "Shop rejected."));
    }

    [HttpGet("analytics")]
    public async Task<ActionResult<ApiResponse<SystemAnalyticsDto>>> Analytics()
    {
        var dto = new SystemAnalyticsDto(
            TotalUsers: await _db.Users.CountAsync(),
            TotalPets: await _db.Pets.CountAsync(),
            TotalOrders: await _db.Orders.CountAsync(),
            TotalConsultations: await _db.Consultations.CountAsync(),
            TotalRevenue: await _db.PaymentTransactions.Where(p => p.Status == Domain.Enums.PaymentStatus.Completed).SumAsync(p => p.Amount),
            PendingVetVerifications: await _db.Veterinarians.CountAsync(v => !v.IsVerified),
            PendingShopVerifications: await _db.ShopOwners.CountAsync(s => !s.IsVerified)
        );
        return Ok(ApiResponse<SystemAnalyticsDto>.Ok(dto));
    }
}
