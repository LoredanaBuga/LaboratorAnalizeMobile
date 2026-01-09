using LaboratorAnalizeMobile.Models;

namespace LaboratorAnalizeMobile.Services;

public interface ITipAnalizaService
{
    Task<List<TipAnaliza>> GetAllAsync();
    Task<TipAnaliza?> GetByIdAsync(int id);
    Task AddAsync(TipAnaliza item);
    Task UpdateAsync(TipAnaliza item);
    Task DeleteAsync(int id);
}
