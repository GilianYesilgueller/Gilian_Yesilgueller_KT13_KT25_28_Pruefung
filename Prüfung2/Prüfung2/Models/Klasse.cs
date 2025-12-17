using System;
using System.Collections.Generic;

namespace Prüfung2.Models;

public partial class Klasse
{
    public int KlasseId { get; set; }

    public string Bezeichnung { get; set; } = null!;

    public virtual ICollection<Stundenplan> Stundenplans { get; set; } = new List<Stundenplan>();
}
