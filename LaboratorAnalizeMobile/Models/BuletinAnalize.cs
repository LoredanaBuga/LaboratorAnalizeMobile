using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorAnalizeMobile.Models;
public class BuletinAnalize
{
    public int ID { get; set; }
    public int ProgramareId { get; set; }

    public DateTime DataGenerare { get; set; } = DateTime.Now;
    public bool EsteFinalizat { get; set; }

    public List<RezultatAnaliza> Rezultate { get; set; } = new();
}
