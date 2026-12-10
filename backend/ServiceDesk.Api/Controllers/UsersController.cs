
using Microsoft.AspNetCore.Mvc;
using ServiceDesk.Api.DTOs.Users;
using ServiceDesk.Api.Models;
using ServiceDesk.Api.Services.Interfaces;
using ServiceDesk.Api.Extensions;
using Microsoft.AspNetCore.Authorization;

namespace ServiceDesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;

    }
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userService.GetAllUsersAsync();

        return Ok(users);
    }
    [HttpGet("support-agents")]
    public async Task<IActionResult> GetSupportAgents()
    {
        var supportAgents = await _userService.GetSupportAgentsAsync();
        return Ok(supportAgents);
    }
    [Authorize(Roles = "Admin")]
[HttpPatch("{id}/role")]
public async Task<IActionResult> UpdateUserRole([FromRoute] int id, [FromBody] UpdateUserRoleDto dto)
{
    var currentUserId = User.GetUserId();
    if (currentUserId == null)
    {
        return Unauthorized();
    }

    if (id == currentUserId.Value)
    {
        return BadRequest("You cannot change your own role.");
    }

    var updatedUser = await _userService.UpdateUserRoleAsync(id, dto);

    if (updatedUser == null)
    {
        return NotFound();
    }

    return Ok(updatedUser);
}
}
