using LaboratorAnalizeMobile.Models;

namespace LaboratorAnalizeMobile.Services;

public interface IPacientService
{
    Task<List<Pacient>> GetAllAsync();
    Task<Pacient?> GetByIdAsync(int id);
    Task AddAsync(Pacient item);
    Task UpdateAsync(Pacient item);
    Task DeleteAsync(int id);
}
