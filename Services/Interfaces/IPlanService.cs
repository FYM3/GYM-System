using GYMSystem.ViewModels.Plan;

namespace GYMSystem.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);

        Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);

        Task<bool?> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default);

        Task<bool> TogglePlanStatusAsync(int id, CancellationToken ct = default);

    }
}
