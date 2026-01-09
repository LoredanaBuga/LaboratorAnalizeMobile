using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LaboratorAnalizeMobile.Data;
using LaboratorAnalizeMobile.Models;
using SQLite;

namespace LaboratorAnalizeMobile.Services;

public class SqliteTipAnalizaService : ITipAnalizaService
{
    private readonly SQLiteAsyncConnection _db;

    public SqliteTipAnalizaService(LocalDb localDb)
    {
        _db = localDb.Connection;
    }

    public async Task<List<TipAnaliza>> GetAllAsync()
    {
        var rows = await _db.Table<TipAnalizaEntity>().ToListAsync();
        return rows.Select(x => new TipAnaliza
        {
            ID = x.ID,
            Denumire = x.Denumire,
            TipProba = x.TipProba,
            NecesitaNemancat = x.NecesitaNemancat
        }).ToList();
    }

    public async Task<TipAnaliza?> GetByIdAsync(int id)
    {
        var x = await _db.Table<TipAnalizaEntity>().FirstOrDefaultAsync(t => t.ID == id);
        if (x == null) return null;

        return new TipAnaliza
        {
            ID = x.ID,
            Denumire = x.Denumire,
            TipProba = x.TipProba,
            NecesitaNemancat = x.NecesitaNemancat
        };
    }

    public async Task AddAsync(TipAnaliza item)
    {
        var e = new TipAnalizaEntity
        {
            Denumire = item.Denumire ?? "",
            TipProba = item.TipProba ?? "",
            NecesitaNemancat = item.NecesitaNemancat
        };
        await _db.InsertAsync(e);
        item.ID = e.ID;
    }

    public async Task UpdateAsync(TipAnaliza item)
    {
        var e = new TipAnalizaEntity
        {
            ID = item.ID,
            Denumire = item.Denumire ?? "",
            TipProba = item.TipProba ?? "",
            NecesitaNemancat = item.NecesitaNemancat
        };
        await _db.UpdateAsync(e);
    }

    public async Task DeleteAsync(int id)
    {
        await _db.DeleteAsync<TipAnalizaEntity>(id);
    }
}

