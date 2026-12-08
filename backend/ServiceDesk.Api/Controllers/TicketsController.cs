using Microsoft.AspNetCore.Mvc;
using ServiceDesk.Api.DTOs.Tickets;
using ServiceDesk.Api.Models;
using ServiceDesk.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
namespace ServiceDesk.Api.Controllers;

using ServiceDesk.Api.Extensions;
using ServiceDesk.Api.Enums;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()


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
        var tickets = await _ticketService.GetAllTicketsAsync(userId.Value, role);

        return Ok(tickets);
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTicketDto dto)
    {
        var userId = User.GetUserId();
        if (userId == null)
        {
            return Unauthorized();
        }
        try
        {
            var ticket = await _ticketService.CreateTicketAsync(dto, userId.Value);
            return StatusCode(201, ticket);
        }

        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }

    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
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

        var access = await _ticketService.CheckTicketAccessAsync(id, userId.Value, role);

        if (access == TicketAccessResult.NotFound)
        {
            return NotFound();
        }

        if (access == TicketAccessResult.Forbidden)
        {
            return Forbid();
        }

        var ticket = await _ticketService.GetTicketByIdAsync(id);

        if (ticket == null)
        {
            return NotFound();
        }

        return Ok(ticket);
    }
    [Authorize(Roles = "Admin,SupportAgent")]
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(
     [FromRoute] int id,
     [FromBody] UpdateTicketStatusDto dto)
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
        var access = await _ticketService.CheckTicketAccessAsync(id, userId.Value, role);

        if (access == TicketAccessResult.NotFound)
        {
            return NotFound();
        }

        if (access == TicketAccessResult.Forbidden)
        {
            return Forbid();
        }


        try
        {
            var updatedTicket = await _ticketService
                .UpdateTicketStatusAsync(id, dto);

            if (updatedTicket == null)
            {
                return NotFound();
            }

            return Ok(updatedTicket);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    [Authorize(Roles = "Admin")]
    [HttpPatch("{id}/assign")]
    public async Task<IActionResult> UpdateAgent(
       [FromRoute] int id,
       [FromBody] UpdateTicketAgentDto dto)

    {
        try
        {
            var updatedTicket = await _ticketService.UpdateTicketAgentAsync(id, dto);

            if (updatedTicket == null)
            {
                return NotFound();
            }

            return Ok(updatedTicket);

        }

        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }

    }
}