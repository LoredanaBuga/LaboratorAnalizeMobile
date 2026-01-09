using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LaboratorAnalizeMobile.Data;

public static class Csv
{
    public static List<int> ParseIds(string csv)
        => string.IsNullOrWhiteSpace(csv)
            ? new List<int>()
            : csv.Split(',', StringSplitOptions.RemoveEmptyEntries)
                 .Select(s => int.TryParse(s.Trim(), out var v) ? v : 0)
                 .Where(v => v > 0)
                 .ToList();

    public static string ToCsv(IEnumerable<int> ids)
        => string.Join(",", ids.Distinct());
}
