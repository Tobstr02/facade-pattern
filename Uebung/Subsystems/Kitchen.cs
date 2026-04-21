namespace BestellSystem.Subsystems;

/// <summary>
/// Die Küche bereitet Gerichte zu.
/// Der Koch weiß, wie man alles kocht.
/// </summary>
public class Kitchen
{
    /// <summary>
    /// Bereitet ein Gericht zu.
    /// Gibt einen Text aus, dass das Gericht gekocht wird.
    /// </summary>
    /// <param name="dish">Der Name des Gerichts</param>
    public void PrepareDish(string dish)
    {
        // Beispiel: "Küche: Koche Pizza"
        Console.WriteLine($"Küche: Koche {dish}");
    }

    /// <summary>
    /// Signalisiert, dass das Gericht fertig ist.
    /// Gibt einen Text aus, dass das Gericht fertig ist.
    /// </summary>
    /// <param name="dish">Der Name des Gerichts</param>
    public void NotifyDishReady(string dish)
    {
        // Beispiel: "Küche: Pizza ist fertig!"
        Console.WriteLine($"Küche: {dish} ist fertig!");
    }
}