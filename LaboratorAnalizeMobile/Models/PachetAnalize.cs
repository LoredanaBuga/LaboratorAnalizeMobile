using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorAnalizeMobile.Models;

public class PachetAnalize
{
    public int ID { get; set; }
    public string Denumire { get; set; } = "";
    public decimal Pret { get; set; }

    // lista de ID-uri de TipAnaliza incluse în pachet
    public List<int> TipAnalizaIds { get; set; } = new();
}
