using PhonePos.Api.Entities;

namespace PhonePos.Api.CustomTokenProvider;

public interface ITokenService
{
    string CreateToken(User user);
}
