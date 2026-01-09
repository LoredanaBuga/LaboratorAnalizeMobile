using LaboratorAnalizeMobile.Models;

namespace LaboratorAnalizeMobile.Services;

public interface IProgramareService
{
    Task<List<Programare>> GetAllAsync();
    Task<Programare?> GetByIdAsync(int id);
    Task AddAsync(Programare item);
    Task UpdateAsync(Programare item);
    Task DeleteAsync(int id);
}
