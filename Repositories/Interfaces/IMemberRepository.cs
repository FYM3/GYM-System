using GYMSystem.Entites;
using System.Linq.Expressions;

namespace GYMSystem.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default);
    }
}
