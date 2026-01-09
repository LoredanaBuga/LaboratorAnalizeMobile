using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LaboratorAnalizeMobile.Models;

namespace LaboratorAnalizeMobile.Services;

public interface IBuletinService
{
    Task<List<BuletinAnalize>> GetAllAsync();
    Task<BuletinAnalize?> GetByProgramareIdAsync(int programareId);
    Task<BuletinAnalize> GetOrCreateForProgramareAsync(int programareId);
    Task SaveAsync(BuletinAnalize buletin);
}