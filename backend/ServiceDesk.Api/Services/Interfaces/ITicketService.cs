using ServiceDesk.Api.DTOs.Tickets;

namespace ServiceDesk.Api.Services.Interfaces;
using ServiceDesk.Api.Enums;

public interface ITicketService
{

    Task<TicketAccessResult> CheckTicketAccessAsync(int ticketId, int userId, string role);
    Task<List<TicketResponseDto>> GetAllTicketsAsync(int userId, string role);

    Task<TicketResponseDto> CreateTicketAsync(
        CreateTicketDto dto,
        int createdByUserId);

    Task<TicketResponseDto?> GetTicketByIdAsync(int id);
    Task<TicketResponseDto?> UpdateTicketStatusAsync(int id, UpdateTicketStatusDto dto);

    Task<TicketResponseDto?> UpdateTicketAgentAsync(int id, UpdateTicketAgentDto dto);
}