using RailwayErp.MvvmDemo.Models;

namespace RailwayErp.MvvmDemo.Services;

public interface IInspectionRepository
{
    Task<List<WagonInspection>> GetAllAsync();
    Task<WagonInspection?> GetByIdAsync(int id);
    Task SaveAsync(WagonInspection inspection);
    Task<int> SyncPendingAsync();
}
