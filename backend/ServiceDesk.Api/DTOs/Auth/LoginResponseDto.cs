namespace ServiceDesk.Api.DTOs.Auth;
using ServiceDesk.Api.DTOs.Users;

public class LoginResponseDto
{  
    public string Token {get;set;} =string.Empty;

    public UserResponseDto User {get; set;}= null!;


}