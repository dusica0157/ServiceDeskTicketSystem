namespace ServiceDesk.Api.Controllers;

using Microsoft.AspNetCore.Mvc;
using ServiceDesk.Api.Services.Interfaces;
using ServiceDesk.Api.DTOs.Comments;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ServiceDesk.Api.Enums;

[ApiController]
[Route("api/tickets/{ticketId}/comments")]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;
    private readonly ITicketService _ticketService;

    public CommentsController(ICommentService commentService, ITicketService ticketService)
    {
        _commentService = commentService;
        _ticketService = ticketService;
    }

    [HttpGet]
    public async Task<IActionResult> GetTicketComments(int ticketId)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if(!int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var role = User.FindFirstValue(ClaimTypes.Role);
        if (string.IsNullOrWhiteSpace(role))
        {
            return Unauthorized();
        }

       var access = await _ticketService.CheckTicketAccessAsync(ticketId, userId, role);

        if (access == TicketAccessResult.NotFound)
        {
            return NotFound("Ticket not found");
        }

        if (access == TicketAccessResult.Forbidden)
        {
            return Forbid();
        }


        var comments = await _commentService.GetCommentsByTicketIdAsync(ticketId);

        return Ok(comments);
    }
    [HttpPost]
    public async Task<IActionResult> AddTicketComments(int ticketId, CreateCommentDto dto)
    {

        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var role = User.FindFirstValue(ClaimTypes.Role);
        if (string.IsNullOrWhiteSpace(role))
        {
            return Unauthorized();
        }

        var access = await _ticketService.CheckTicketAccessAsync(ticketId, userId, role);

        if (access == TicketAccessResult.NotFound)
        {
            return NotFound("Ticket not found");
        }

        if (access == TicketAccessResult.Forbidden)
        {
            return Forbid();
        }

        var comment = await _commentService.CreateCommentAsync(ticketId, userId, dto);


        if (comment == null)
        {
            return NotFound("Ticket not found");
        }

        return Ok(comment);

    }

}