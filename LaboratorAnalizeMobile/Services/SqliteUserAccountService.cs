using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LaboratorAnalizeMobile.Data;
using SQLite;
using System.Security.Cryptography;
using System.Text;

namespace LaboratorAnalizeMobile.Services;

public class SqliteUserAccountService : IUserAccountService
{
    private readonly SQLiteAsyncConnection _db;

    public SqliteUserAccountService(LocalDb localDb)
    {
        _db = localDb.Connection;
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        email = email.Trim().ToLower();
        var acc = await _db.Table<UserAccountEntity>()
            .FirstOrDefaultAsync(x => x.Email.ToLower() == email);
        return acc != null;
    }

    public async Task<int?> GetPacientIdByEmailAsync(string email)
    {
        email = email.Trim().ToLower();
        var acc = await _db.Table<UserAccountEntity>()
            .FirstOrDefaultAsync(x => x.Email.ToLower() == email);
        return acc?.PacientId;
    }

    public async Task<bool> ValidateLoginAsync(string email, string password)
    {
        email = email.Trim().ToLower();
        var acc = await _db.Table<UserAccountEntity>()
            .FirstOrDefaultAsync(x => x.Email.ToLower() == email);

        if (acc == null) return false;

        var hash = Hash(password);
        return acc.PasswordHash == hash;
    }

    public async Task CreateAsync(string email, string password, int pacientId)
    {
        email = email.Trim();

        if (string.IsNullOrWhiteSpace(email)) throw new Exception("Email invalid.");
        if (string.IsNullOrWhiteSpace(password) || password.Length < 4) throw new Exception("Parola trebuie să aibă minim 4 caractere.");

        if (await EmailExistsAsync(email))
            throw new Exception("Există deja un cont cu acest email.");

        var entity = new UserAccountEntity
        {
            Email = email,
            PasswordHash = Hash(password),
            PacientId = pacientId
        };

        await _db.InsertAsync(entity);
    }

    private static string Hash(string input)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }
}
