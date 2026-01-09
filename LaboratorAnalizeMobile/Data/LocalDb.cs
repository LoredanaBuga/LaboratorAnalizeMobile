using SQLite;

namespace LaboratorAnalizeMobile.Data;

public class LocalDb
{
    private readonly SQLiteAsyncConnection _db;

    public LocalDb(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);
    }

    public SQLiteAsyncConnection Connection => _db;

    public async Task InitAsync()
    {
        await _db.CreateTableAsync<TipAnalizaEntity>();
        await _db.CreateTableAsync<PacientEntity>();
        await _db.CreateTableAsync<PachetAnalizeEntity>();
        await _db.CreateTableAsync<ProgramareEntity>();
        await _db.CreateTableAsync<BuletinEntity>();
        await _db.CreateTableAsync<RezultatEntity>();

        await _db.CreateTableAsync<UserAccountEntity>();
    }
}
