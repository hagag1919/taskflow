using TaskFlow.Application.Users.Dtos;

namespace TaskFlow.Application.Abstractions.Services;

public interface IUserService
{
    Task<UserDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<UserDto>> GetAllAsync(CancellationToken cancellationToken = default);
}
