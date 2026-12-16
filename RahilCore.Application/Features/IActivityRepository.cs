using RahilCore.Application.Common.DTOs;
using RahilCore.Domain.Entities;

namespace RahilCore.Application.Features
{
    public interface IActivityRepository
    {
        void Add(ActivityLogEn activity);
        Task<IReadOnlyList<BaseActivityDto>> GetByOrderIdAsync(long orderId, CancellationToken ct=default);
    }
}
