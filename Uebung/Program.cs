using BestellSystem.Facade;
using BestellSystem.Subsystems;

// Willkommen im Restaurant!
Console.WriteLine("========================================");
Console.WriteLine("   WILLKOMMEN IM RESTAURANT 'FASSADE'   ");
Console.WriteLine("========================================");

// Wir erstellen alle Abteilungen des Restaurants
// TODO: Erstelle alle Abteilungen des Restaurants (Tipp: Schau in Subsystems)


// Der Kellner (Facade) bekommt alle Abteilungen
var restaurantFacade =
    new RestaurantFacade( /* TODO Verwende die Abteilungen, um das Restaurant zu erstellen und füge sie hier an */);

Console.WriteLine();
Console.WriteLine("--- Einfache Bestellung mit dem Kellner ---");
Console.WriteLine("   (Der Gast muss nur EINMAL bestellen!)");
Console.WriteLine();

// Der Gast bestellt einfach nur:
//restaurantFacade.OrderDinner("Pizza");

// Wenn die TODO-Tasks fertig sind, kannst du hier bestellen:
// Entferne die Kommentare und führe das Programm aus!

restaurantFacade.OrderDinner("Pizza");
restaurantFacade.OrderDinner("Pasta");
restaurantFacade.OrderDinner("Salat");

Console.WriteLine();
Console.WriteLine("=== Alle Bestellungen erledigt! ===");
Console.WriteLine("   Danke, dass Sie bei uns gegessen haben!");