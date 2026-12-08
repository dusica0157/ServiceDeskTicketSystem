namespace ServiceDesk.Api.Controllers;

using Microsoft.AspNetCore.Mvc;
using ServiceDesk.Api.Services.Interfaces;
using ServiceDesk.Api.DTOs.Comments;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ServiceDesk.Api.Enums;
using ServiceDesk.Api.Extensions;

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
        var userId = User.GetUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var role = User.GetRole();
        if (string.IsNullOrWhiteSpace(role))
        {
            return Unauthorized();
        }

        var access = await _ticketService.CheckTicketAccessAsync(ticketId, userId.Value, role);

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

        var userId = User.GetUserId();
        if (userId == null)
        {
            return Unauthorized();
        }

        var role = User.GetRole();
        if (string.IsNullOrWhiteSpace(role))
        {
            return Unauthorized();
        }

        var access = await _ticketService.CheckTicketAccessAsync(ticketId, userId.Value, role);

        if (access == TicketAccessResult.NotFound)
        {
            return NotFound("Ticket not found");
        }

        if (access == TicketAccessResult.Forbidden)
        {
            return Forbid();
        }

        var comment = await _commentService.CreateCommentAsync(ticketId, userId.Value, dto);


        if (comment == null)
        {
            return NotFound("Ticket not found");
        }

        return Ok(comment);

    }

}