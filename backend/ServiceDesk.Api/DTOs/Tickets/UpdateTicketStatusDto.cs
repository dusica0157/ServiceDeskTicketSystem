namespace ServiceDesk.Api.DTOs.Tickets;

using ServiceDesk.Api.Enums;

public class UpdateTicketStatusDto
{
    public TicketStatus Status { get; set; }
}
