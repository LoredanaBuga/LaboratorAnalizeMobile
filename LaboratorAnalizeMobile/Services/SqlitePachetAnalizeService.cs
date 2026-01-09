using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LaboratorAnalizeMobile.Data;
using LaboratorAnalizeMobile.Models;
using SQLite;

namespace LaboratorAnalizeMobile.Services;

public class SqlitePachetAnalizeService : IPachetAnalizeService
{
    private readonly SQLiteAsyncConnection _db;

    public SqlitePachetAnalizeService(LocalDb localDb)
    {
        _db = localDb.Connection;
    }

    public async Task<List<PachetAnalize>> GetAllAsync()
    {
        var rows = await _db.Table<PachetAnalizeEntity>().ToListAsync();
        return rows.Select(x => new PachetAnalize
        {
            ID = x.ID,
            Denumire = x.Denumire,
            Pret = x.Pret,
            TipAnalizaIds = Csv.ParseIds(x.TipAnalizaIdsCsv)
        }).ToList();
    }

    public async Task<PachetAnalize?> GetByIdAsync(int id)
    {
        var x = await _db.Table<PachetAnalizeEntity>().FirstOrDefaultAsync(p => p.ID == id);
        if (x == null) return null;

        return new PachetAnalize
        {
            ID = x.ID,
            Denumire = x.Denumire,
            Pret = x.Pret,
            TipAnalizaIds = Csv.ParseIds(x.TipAnalizaIdsCsv)
        };
    }

    public async Task AddAsync(PachetAnalize item)
    {
        var e = new PachetAnalizeEntity
        {
            Denumire = item.Denumire ?? "",
            Pret = item.Pret,
            TipAnalizaIdsCsv = Csv.ToCsv(item.TipAnalizaIds ?? new List<int>())
        };
        await _db.InsertAsync(e);
        item.ID = e.ID;
    }

    public async Task UpdateAsync(PachetAnalize item)
    {
        var e = new PachetAnalizeEntity
        {
            ID = item.ID,
            Denumire = item.Denumire ?? "",
            Pret = item.Pret,
            TipAnalizaIdsCsv = Csv.ToCsv(item.TipAnalizaIds ?? new List<int>())
        };
        await _db.UpdateAsync(e);
    }

    public async Task DeleteAsync(int id)
    {
        await _db.DeleteAsync<PachetAnalizeEntity>(id);
    }
}
