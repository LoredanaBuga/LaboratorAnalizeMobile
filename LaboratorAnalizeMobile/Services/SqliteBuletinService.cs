using LaboratorAnalizeMobile.Data;
using LaboratorAnalizeMobile.Models;
using SQLite;

namespace LaboratorAnalizeMobile.Services;

public class SqliteBuletinService : IBuletinService
{
    private readonly SQLiteAsyncConnection _db;

    public SqliteBuletinService(LocalDb localDb)
    {
        _db = localDb.Connection;
    }

    // ✅ cerut de interfață
    public async Task<List<BuletinAnalize>> GetAllAsync()
    {
        var buletine = await _db.Table<BuletinEntity>().ToListAsync();

        var result = new List<BuletinAnalize>();
        foreach (var b in buletine)
        {
            var rez = await _db.Table<RezultatEntity>()
                .Where(r => r.BuletinId == b.ID)
                .ToListAsync();

            result.Add(new BuletinAnalize
            {
                ID = b.ID,
                ProgramareId = b.ProgramareId,
                EsteFinalizat = b.EsteFinalizat,
                Rezultate = rez.Select(r => new RezultatAnaliza
                {
                    TipAnalizaId = r.TipAnalizaId,
                    Valoare = r.Valoare,
                    Unitate = r.Unitate,
                    IntervalRef = r.IntervalRef
                }).ToList()
            });
        }

        return result;
    }

    // ✅ cerut de interfață
    public async Task<BuletinAnalize?> GetByProgramareIdAsync(int programareId)
    {
        var b = await _db.Table<BuletinEntity>()
            .FirstOrDefaultAsync(x => x.ProgramareId == programareId);

        if (b == null) return null;

        var rez = await _db.Table<RezultatEntity>()
            .Where(r => r.BuletinId == b.ID)
            .ToListAsync();

        return new BuletinAnalize
        {
            ID = b.ID,
            ProgramareId = b.ProgramareId,
            EsteFinalizat = b.EsteFinalizat,
            Rezultate = rez.Select(r => new RezultatAnaliza
            {
                TipAnalizaId = r.TipAnalizaId,
                Valoare = r.Valoare,
                Unitate = r.Unitate,
                IntervalRef = r.IntervalRef
            }).ToList()
        };
    }

    // ✅ deja îl folosești în RezultatePage
    public async Task<BuletinAnalize> GetOrCreateForProgramareAsync(int programareId)
    {
        var existing = await GetByProgramareIdAsync(programareId);
        if (existing != null) return existing;

        var b = new BuletinEntity { ProgramareId = programareId, EsteFinalizat = false };
        await _db.InsertAsync(b);

        return new BuletinAnalize
        {
            ID = b.ID,
            ProgramareId = b.ProgramareId,
            EsteFinalizat = b.EsteFinalizat,
            Rezultate = new List<RezultatAnaliza>()
        };
    }

    public async Task SaveAsync(BuletinAnalize buletin)
    {
        // update buletin
        await _db.UpdateAsync(new BuletinEntity
        {
            ID = buletin.ID,
            ProgramareId = buletin.ProgramareId,
            EsteFinalizat = buletin.EsteFinalizat
        });

        // rescriem rezultatele
        var existing = await _db.Table<RezultatEntity>()
            .Where(r => r.BuletinId == buletin.ID)
            .ToListAsync();

        foreach (var e in existing)
            await _db.DeleteAsync(e);

        foreach (var r in buletin.Rezultate ?? new List<RezultatAnaliza>())
        {
            await _db.InsertAsync(new RezultatEntity
            {
                BuletinId = buletin.ID,
                TipAnalizaId = r.TipAnalizaId,
                Valoare = r.Valoare ?? "",
                Unitate = r.Unitate ?? "",
                IntervalRef = r.IntervalRef ?? ""
            });
        }
    }
}
