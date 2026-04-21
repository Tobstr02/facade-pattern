namespace BestellSystem.Subsystems;

/// <summary>
/// Das Lager verwaltet die Zutaten.
/// Hier wird geprüft, ob genug Zutaten da sind.
/// </summary>
public class Inventory
{
    /// <summary>
    /// Prüft, ob ein Gericht zubereitet werden kann.
    /// Gibt einen Text aus, ob die Zutaten vorhanden sind.
    /// </summary>
    /// <param name="dish">Der Name des Gerichts</param>
    public void CheckStock(string dish)
    {
        // Beispiel: "Lager: Prüfe Zutaten für Pizza"
        Console.WriteLine($"Lager: Prüfe Zutaten für {dish}");

        // In einem echten System würde hier geprüft werden,
        // ob alle Zutaten vorhanden sind.
    }

    /// <summary>
    /// Entfernt die verwendeten Zutaten aus dem Lager.
    /// Gibt einen Text aus, dass Zutaten verbraucht wurden.
    /// </summary>
    /// <param name="dish">Der Name des Gerichts</param>
    public void UseIngredients(string dish)
    {
        // Beispiel: "Lager: Zutaten für Pizza verbraucht"
        Console.WriteLine($"Lager: Zutaten für {dish} verbraucht");
    }
}