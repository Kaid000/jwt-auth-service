using Domain.Models;

namespace Infrastructure.Persistence.Repositries.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmail(string email);
        Task<User?> GetById(Guid id);
        Task Add(User user);
    }
}
