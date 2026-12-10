
namespace ServiceDesk.Api.DTOs.Tickets;
using System.ComponentModel.DataAnnotations;
public class UpdateTicketAgentDto
{
    [Range(1, int.MaxValue)]
    public int AgentId { get; set; }
}