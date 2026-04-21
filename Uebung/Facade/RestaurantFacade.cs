using BestellSystem.Subsystems;

namespace BestellSystem.Facade;

public class RestaurantFacade
{
    private readonly CashRegister _cashRegister;
    private readonly Inventory _inventory;
    private readonly Kitchen _kitchen;

    /// <summary>
    /// Erstellt einen neuen Kellner mit allen nötigen Abteilungen.
    /// </summary>
    /// <param name="kitchen">Die Küche</param>
    /// <param name="inventory">Das Lager</param>
    /// <param name="cashRegister">Die Kasse</param>
    public RestaurantFacade(Kitchen kitchen, Inventory inventory, CashRegister cashRegister)
    {
        _kitchen = kitchen;
        _inventory = inventory;
        _cashRegister = cashRegister;
    }

    /// <summary>
    /// Der Gast bestellt ein Abendessen.
    /// Der Kellner koordiniert alle Schritte im Hintergrund.
    /// </summary>
    /// <param name="dish">Der Name des Gerichts</param>
    public void OrderDinner(string dish)
    {
        Console.WriteLine();
        Console.WriteLine($"=== Gast bestellt: {dish} ===");

        // Schritt 1: Lager prüfen
        // TODO: Hier Inventory CheckStock aufrufen


        // Schritt 2: Küche informieren und kochen lassen
        // TODO: Das Gericht vorbereiten und informieren, dass es fertig ist


        // Schritt 3: Zutaten aus Lager verwenden
        // TODO: Die Zutaten aus dem Lager nutzen für das Gericht


        // Schritt 4: Preis berechnen und Beleg drucken
        // TODO: Den Preis für das Gericht berechnen, sowie den Beleg für das Gericht drucken


        Console.WriteLine($"=== {dish} wurde bestellt! ===");
        Console.WriteLine();
    }
}