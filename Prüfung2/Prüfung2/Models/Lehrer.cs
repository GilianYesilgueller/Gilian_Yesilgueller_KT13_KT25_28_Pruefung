using System;
using System.Collections.Generic;

namespace Prüfung2.Models;

public partial class Lehrer
{
    public int LehrerId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Stundenplan> Stundenplans { get; set; } = new List<Stundenplan>();
}
