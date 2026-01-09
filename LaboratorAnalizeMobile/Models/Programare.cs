namespace LaboratorAnalizeMobile.Models;

public class Programare
{
    public int ID { get; set; }

    public DateTime DataOra { get; set; } = DateTime.Now;

    public int PacientId { get; set; }
    public int PachetId { get; set; }
}
