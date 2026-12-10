namespace ServiceDesk.Api.Services;

using ServiceDesk.Api.Data;
using Microsoft.EntityFrameworkCore;
using ServiceDesk.Api.Services.Interfaces;
using ServiceDesk.Api.DTOs.Users;
using ServiceDesk.Api.Models;
using ServiceDesk.Api.DTOs;

public class UserService : IUserService
{

    private readonly AppDbContext _db;

    public UserService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<UserResponseDto>> GetAllUsersAsync()
    {
        return await _db.Users.Select(user => new UserResponseDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Role = user.Role,




        }).ToListAsync();
    }

    public async Task<List<UserResponseDto>> GetSupportAgentsAsync()
    {
        return await _db.Users.Where(user => user.Role == UserRole.SupportAgent)
        .Select(user => new UserResponseDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Role = user.Role


        }).ToListAsync();
    }


    public async Task <UserResponseDto?> UpdateUserRoleAsync(int id, UpdateUserRoleDto dto)
    {
        var user= await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        

        if(user == null)
        {
            return null;
        }

        user.Role = dto.Role;

        await _db.SaveChangesAsync();

        return new UserResponseDto
        {
              Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Role = user.Role

        };
    
    }




}