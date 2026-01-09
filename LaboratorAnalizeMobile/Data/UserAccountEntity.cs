using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace LaboratorAnalizeMobile.Data;

public class UserAccountEntity
{
    [PrimaryKey, AutoIncrement]
    public int ID { get; set; }

    [Unique]
    public string Email { get; set; } = "";

    public string PasswordHash { get; set; } = "";

    public int PacientId { get; set; }
}

