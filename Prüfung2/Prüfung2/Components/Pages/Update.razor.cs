// Fügen Sie diese Property in Ihre Code-Behind-Datei oder @code-Block ein
private string UhrzeitStr
{
    get => Stundenplan?.Uhrzeit.ToString("HH\\:mm") ?? "";
    set
    {
        if (TimeOnly.TryParse(value, out var time))
        {
            if (Stundenplan != null)
                Stundenplan.Uhrzeit = time;
        }
    }
}