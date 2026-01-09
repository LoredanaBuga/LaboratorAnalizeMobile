using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LaboratorAnalizeMobile.Data;
using LaboratorAnalizeMobile.Models;
using SQLite;

namespace LaboratorAnalizeMobile.Services;

public class SqliteProgramareService : IProgramareService
{
    private readonly SQLiteAsyncConnection _db;

    public SqliteProgramareService(LocalDb localDb)
    {
        _db = localDb.Connection;
    }

    public async Task<List<Programare>> GetAllAsync()
    {
        var rows = await _db.Table<ProgramareEntity>().ToListAsync();
        return rows.Select(x => new Programare
        {
            ID = x.ID,
            DataOra = x.DataOra,
            PacientId = x.PacientId,
            PachetId = x.PachetId
        }).ToList();
    }

    public async Task<Programare?> GetByIdAsync(int id)
    {
        var x = await _db.Table<ProgramareEntity>().FirstOrDefaultAsync(p => p.ID == id);
        if (x == null) return null;

        return new Programare
        {
            ID = x.ID,
            DataOra = x.DataOra,
            PacientId = x.PacientId,
            PachetId = x.PachetId
        };
    }

    public async Task AddAsync(Programare item)
    {
        var e = new ProgramareEntity
        {
            DataOra = item.DataOra,
            PacientId = item.PacientId,
            PachetId = item.PachetId
        };
        await _db.InsertAsync(e);
        item.ID = e.ID;
    }

    public async Task UpdateAsync(Programare item)
    {
        await _db.UpdateAsync(new ProgramareEntity
        {
            ID = item.ID,
            DataOra = item.DataOra,
            PacientId = item.PacientId,
            PachetId = item.PachetId
        });
    }

    public async Task DeleteAsync(int id)
    {
        await _db.DeleteAsync<ProgramareEntity>(id);
    }
}
