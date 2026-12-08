using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.EntityFrameworkCore;
using ServiceDesk.Api.Data;
using ServiceDesk.Api.DTOs.Tickets;
using ServiceDesk.Api.Models;
using ServiceDesk.Api.Services.Interfaces;

namespace ServiceDesk.Api.Services;

using ServiceDesk.Api.Enums;


public class TicketService : ITicketService
{

    private readonly AppDbContext _db;

    public TicketService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<TicketAccessResult> CheckTicketAccessAsync(int ticketId, int userId, string role)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(ticket => ticket.Id == ticketId);
        if (ticket == null)
        {
            return TicketAccessResult.NotFound;
        }
        if (role == "Admin")
        {
            return TicketAccessResult.Allowed;

        }
        if (role == "Employee")
        {
            if (ticket.CreatedByUserId == userId)
            {
                return TicketAccessResult.Allowed;
            }

            return TicketAccessResult.Forbidden;
        }
        if (role == "SupportAgent")
        {
            if (ticket.AssignedAgentId == userId)
            {
                return TicketAccessResult.Allowed;
            }
            return TicketAccessResult.Forbidden;
        }

        return TicketAccessResult.Forbidden;


    }
    public async Task<List<TicketResponseDto>> GetAllTicketsAsync(int userId, string role)
    {
        var query = _db.Tickets.AsQueryable();

        if (role == "Employee")
        {
            query = query.Where(ticket => ticket.CreatedByUserId == userId);
        }
        else if (role == "SupportAgent")
        {
            query = query.Where(ticket => ticket.AssignedAgentId == userId);
        }
        else if (role != "Admin")
        {
            return new List<TicketResponseDto>();
        }

        return await query
            .Select(ticket => new TicketResponseDto
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                Priority = ticket.Priority,
                CreatedAt = ticket.CreatedAt,
                CreatedByUserId = ticket.CreatedByUserId,
                CategoryId = ticket.CategoryId,
                AssignedAgentId = ticket.AssignedAgentId
            })
            .ToListAsync();
    }

    public async Task<TicketResponseDto> CreateTicketAsync(CreateTicketDto dto, int createdByUserId)

    {

        bool categoryExists = await _db.Categories
    .AnyAsync(category => category.Id == dto.CategoryId);

        if (!categoryExists)
        {
            throw new ArgumentException("Category does not exist.");
        }

        bool userExists = await _db.Users
    .AnyAsync(user => user.Id == createdByUserId);

        if (!userExists)
        {
            throw new ArgumentException("User does not exist.");
        }
        var ticket = new Ticket
        {
            Title = dto.Title,
            Description = dto.Description,
            CategoryId = dto.CategoryId,
            CreatedByUserId = createdByUserId

        };

        _db.Tickets.Add(ticket);

        await _db.SaveChangesAsync();
        return new TicketResponseDto
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Description = ticket.Description,
            Status = ticket.Status,
            Priority = ticket.Priority,
            CreatedAt = ticket.CreatedAt,
            CreatedByUserId = ticket.CreatedByUserId,
            CategoryId = ticket.CategoryId,
            AssignedAgentId = ticket.AssignedAgentId
        };
    }

    public async Task<TicketResponseDto?> GetTicketByIdAsync(int id)
    {
        return await _db.Tickets
            .Where(ticket => ticket.Id == id)
            .Select(ticket => new TicketResponseDto
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                Priority = ticket.Priority,
                CreatedAt = ticket.CreatedAt,
                CreatedByUserId = ticket.CreatedByUserId,
                CategoryId = ticket.CategoryId,
                AssignedAgentId = ticket.AssignedAgentId
            })
            .FirstOrDefaultAsync();
    }

    public async Task<TicketResponseDto?> UpdateTicketStatusAsync(
     int id,
     UpdateTicketStatusDto dto)
    {
        var ticket = await _db.Tickets.
        FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
        {
            return null;
        }

        if (!Enum.IsDefined(dto.Status))
        {
            throw new ArgumentException("Invalid ticket status");

        }

        ticket.Status = dto.Status;

        await _db.SaveChangesAsync();
        return new TicketResponseDto
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Description = ticket.Description,
            Status = ticket.Status,
            Priority = ticket.Priority,
            CreatedAt = ticket.CreatedAt,
            CreatedByUserId = ticket.CreatedByUserId,
            CategoryId = ticket.CategoryId,
            AssignedAgentId = ticket.AssignedAgentId
        };
    }

    public async Task<TicketResponseDto?> UpdateTicketAgentAsync(
      int id,
      UpdateTicketAgentDto dto)
    {
        var ticket = await _db.Tickets
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null)
        {
            return null;
        }

        var agent = await _db.Users
            .FirstOrDefaultAsync(u => u.Id == dto.AgentId);

        if (agent == null)
        {
            throw new ArgumentException("Agent does not exist.");
        }

        if (agent.Role != UserRole.SupportAgent)
        {
            throw new ArgumentException("Only support agents can be assigned tickets.");
        }

        ticket.AssignedAgentId = dto.AgentId;

        await _db.SaveChangesAsync();

        return new TicketResponseDto
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Description = ticket.Description,
            Status = ticket.Status,
            Priority = ticket.Priority,
            CreatedAt = ticket.CreatedAt,
            CreatedByUserId = ticket.CreatedByUserId,
            CategoryId = ticket.CategoryId,
            AssignedAgentId = ticket.AssignedAgentId
        };
    }
}