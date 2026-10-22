using DiabetesChatbot.Domain.Entities;

namespace DiabetesChatbot.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string CreateToken(Patient patient);
}
