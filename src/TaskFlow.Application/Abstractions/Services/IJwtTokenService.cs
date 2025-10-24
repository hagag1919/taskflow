using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Abstractions.Services;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(User user);
}
