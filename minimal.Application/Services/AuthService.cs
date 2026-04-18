using minimal.Domain.Entities;
using minimal.Domain.Exceptions;
using minimal.Domain.Interfaces;

namespace minimal.Application.Services;

public class AuthService(ITokenService tokenService)
{
    private readonly ITokenService _tokenService = tokenService;

    public string Login(string email, string password)
    {
        // fake user (portfólio)
        if (email != "admin@test.com" || password != "123")
            throw new ServiceException("Invalid credentials");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email
        };

        return _tokenService.Create(user);
    }
}
