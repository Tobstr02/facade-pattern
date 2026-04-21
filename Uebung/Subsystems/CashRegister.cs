namespace BestellSystem.Subsystems;

/// <summary>
/// Die Kasse berechnet Preise und verwaltet Transaktionen.
/// Hier wird der zu zahlende Betrag berechnet.
/// </summary>
public class CashRegister
{
    /// <summary>
    /// Berechnet den Preis für ein Gericht.
    /// Gibt den Preis und einen Text aus.
    /// </summary>
    /// <param name="dish">Der Name des Gerichts</param>
    public void CalculatePrice(string dish)
    {
        // Beispiel: "Kasse: Preis für Pizza berechnet"
        Console.WriteLine($"Kasse: Preis für {dish} berechnet");
    }

    /// <summary>
    /// Gibt den Beleg für die Bestellung aus.
    /// </summary>
    /// <param name="dish">Der Name des Gerichts</param>
    public void PrintReceipt(string dish)
    {
        // Beispiel: "Kasse: Beleg für Pizza gedruckt"
        Console.WriteLine($"Kasse: Beleg für {dish} gedruckt");
    }
}