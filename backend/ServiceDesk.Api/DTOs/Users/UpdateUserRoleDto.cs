namespace ServiceDesk.Api.DTOs.Users;

using System.ComponentModel.DataAnnotations;
using ServiceDesk.Api.Models;

public class UpdateUserRoleDto
{
    [EnumDataType(typeof(UserRole))]
    public UserRole Role { get; set; }
}