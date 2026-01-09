using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LaboratorAnalizeMobile.Data;
using LaboratorAnalizeMobile.Models;
using SQLite;

namespace LaboratorAnalizeMobile.Services;

public class SqlitePacientService : IPacientService
{
    private readonly SQLiteAsyncConnection _db;

    public SqlitePacientService(LocalDb localDb)
    {
        _db = localDb.Connection;
    }

    public async Task<List<Pacient>> GetAllAsync()
    {
        var rows = await _db.Table<PacientEntity>().ToListAsync();
        return rows.Select(x => new Pacient { ID = x.ID, Nume = x.Nume }).ToList();
    }

    public async Task<Pacient?> GetByIdAsync(int id)
    {
        var x = await _db.Table<PacientEntity>().FirstOrDefaultAsync(p => p.ID == id);
        return x == null ? null : new Pacient { ID = x.ID, Nume = x.Nume };
    }

    public async Task AddAsync(Pacient item)
    {
        var e = new PacientEntity { Nume = item.Nume ?? "" };
        await _db.InsertAsync(e);
        item.ID = e.ID;
    }

    public async Task UpdateAsync(Pacient item)
    {
        await _db.UpdateAsync(new PacientEntity { ID = item.ID, Nume = item.Nume ?? "" });
    }

    public async Task DeleteAsync(int id)
    {
        await _db.DeleteAsync<PacientEntity>(id);
    }
}
