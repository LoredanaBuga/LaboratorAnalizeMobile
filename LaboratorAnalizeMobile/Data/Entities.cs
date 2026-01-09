using SQLite;

namespace LaboratorAnalizeMobile.Data;

[Table("TipAnaliza")]
public class TipAnalizaEntity
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }

    public string Denumire { get; set; } = "";
    public string TipProba { get; set; } = "";
    public bool NecesitaNemancat { get; set; }
}

[Table("Pacient")]
public class PacientEntity
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }

    public string Nume { get; set; } = "";
}

[Table("PachetAnalize")]
public class PachetAnalizeEntity
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }

    public string Denumire { get; set; } = "";
    public decimal Pret { get; set; }

    // Salvăm lista de TipAnalizaIds ca text (CSV)
    public string TipAnalizaIdsCsv { get; set; } = "";
}

[Table("Programare")]
public class ProgramareEntity
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }

    public DateTime DataOra { get; set; }
    public int PacientId { get; set; }
    public int PachetId { get; set; }
}

[Table("Buletin")]
public class BuletinEntity
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }

    public int ProgramareId { get; set; }
    public bool EsteFinalizat { get; set; }
}

[Table("Rezultat")]
public class RezultatEntity
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }

    public int BuletinId { get; set; }
    public int TipAnalizaId { get; set; }

    public string Valoare { get; set; } = "";
    public string Unitate { get; set; } = "";
    public string IntervalRef { get; set; } = "";
}
