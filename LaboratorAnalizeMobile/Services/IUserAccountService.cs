using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorAnalizeMobile.Services;

public interface IUserAccountService
{
    Task<bool> EmailExistsAsync(string email);
    Task<int?> GetPacientIdByEmailAsync(string email);
    Task<bool> ValidateLoginAsync(string email, string password);
    Task CreateAsync(string email, string password, int pacientId);
}
