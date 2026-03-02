using Mams.Core.Dtos;
using Mams.Data.IRepositories;
using Mams.Service.Interfaces;

namespace Mams.Service.Services;

public class UserService(IUserRepository repository) : IUserService
{
    public Task<List<UserReadDto>> GetAllUsersAsync(CancellationToken cancellationToken = default)
    {
        var items = repository.GetAllAsync(cancellationToken);
        return items;
    }

    public async Task<UserReadDto> GetUserByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            throw new ArgumentException("The user ID provided is invalid.", nameof(id));

        var item = await repository.GetByIdAsync(id, cancellationToken);

        return item is null ? throw new InvalidOperationException("The specified user could not be found.") : item;
    }
}
