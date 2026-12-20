using GYMSystem.ViewModels.Analytical;

namespace GYMSystem.Services.Interfaces
{
    public interface IAnalyticalService
    {
        Task<AnalyticsViewModel> GetAnalyticalDataAsync(CancellationToken ct = default);

    }
}
