namespace LaboratorAnalizeMobile.Models;

public class TipAnaliza
{
    public int ID { get; set; }
    public string Denumire { get; set; } = "";
    public string TipProba { get; set; } = "";
    public bool NecesitaNemancat { get; set; }
}
