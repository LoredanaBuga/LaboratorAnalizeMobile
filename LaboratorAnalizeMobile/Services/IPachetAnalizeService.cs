using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LaboratorAnalizeMobile.Models;

namespace LaboratorAnalizeMobile.Services;

public interface IPachetAnalizeService
{
    Task<List<PachetAnalize>> GetAllAsync();
    Task<PachetAnalize?> GetByIdAsync(int id);
    Task AddAsync(PachetAnalize item);
    Task UpdateAsync(PachetAnalize item);
    Task DeleteAsync(int id);
}
