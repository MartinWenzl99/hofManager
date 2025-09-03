public class FuhrparkItem
{
    public int Id { get; set; }
     // Oder Lösung 2: Wert direkt initialisieren
    public string Name { get; set; } = string.Empty;
    public string Typ { get; set; } = string.Empty;
    public int? TUEVIntervall { get; set; }
    public DateTime? LetzterTUEV { get; set; }
    public int? WartungsIntervall { get; set; }
    public DateTime? LetzteWartung { get; set; }
}
