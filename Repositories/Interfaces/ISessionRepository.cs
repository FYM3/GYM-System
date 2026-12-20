using GYMSystem.Entites;
using System.Linq.Expressions;

namespace GYMSystem.Repositories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<Session?> GetByIdWithTrainerAsync(int id, CancellationToken ct = default);
    }
}
