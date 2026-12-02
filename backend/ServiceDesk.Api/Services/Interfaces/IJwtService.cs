namespace ServiceDesk.Api.Services.Interfaces;
using ServiceDesk.Api.Models;

public interface IJwtService
{
    public string GenerateToken(User user);
}