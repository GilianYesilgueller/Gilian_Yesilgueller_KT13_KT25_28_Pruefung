using System;
using System.Collections.Generic;

namespace Prüfung2.Models;

public partial class Schulzimmer
{
    public int SchulzimmerId { get; set; }

    public string Raum { get; set; } = null!;

    public virtual ICollection<Stundenplan> Stundenplans { get; set; } = new List<Stundenplan>();
}
