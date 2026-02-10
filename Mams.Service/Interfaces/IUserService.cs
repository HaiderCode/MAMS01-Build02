using Mams.Core.Dtos;

namespace Mams.Service.Interfaces;

public interface IUserService
{
    Task<UserReadDto> GetUserByIdAsync(int id, CancellationToken cancellationToken = default);
}
