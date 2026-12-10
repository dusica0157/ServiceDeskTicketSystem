namespace ServiceDesk.Api.Services.Interfaces;

using ServiceDesk.Api.DTOs.Users;
using ServiceDesk.Api.DTOs;

public interface IUserService
{

    Task<List<UserResponseDto>> GetAllUsersAsync();

    Task<List<UserResponseDto>> GetSupportAgentsAsync();

    Task<UserResponseDto?> UpdateUserRoleAsync(int id, UpdateUserRoleDto dto);





}