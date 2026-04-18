using minimal.Domain.Entities;

namespace minimal.Domain.Interfaces;

public interface ITokenService
{
    string Create(User user);
}
