namespace ServiceDesk.Api.DTOs.Tickets;

using System.ComponentModel.DataAnnotations;
using ServiceDesk.Api.Enums;

public class UpdateTicketStatusDto
{
    [EnumDataType(typeof(TicketStatus))]
    public TicketStatus Status { get; set; }
}