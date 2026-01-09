using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorAnalizeMobile.Models;

public class RezultatAnaliza
{
    public int TipAnalizaId { get; set; }

    public string Valoare { get; set; } = "";  
    public string Unitate { get; set; } = "";  
    public string IntervalRef { get; set; } = ""; 
}
