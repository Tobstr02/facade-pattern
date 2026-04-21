# Übung: Das Facade Pattern - Restaurant Bestellsystem

* Von Adrian Scholand und Tobias Hopp

## Die Geschichte

Du gehst in ein Restaurant. Du möchtest einfach nur etwas essen.
Du sagst dem Kellner: **"Ich möchte bestellen!"**

Aber was passiert im Hintergrund?

- Die **Küche** muss wissen, was gekocht werden soll
- Das **Lager** muss prüfen, ob alle Zutaten da sind
- Die **Kasse** muss den Preis berechnen

**Ohne Facade (kompliziert):**
Wenn du keinen Kellner hättest, müsstest du selbst:

1. Lager prüfen (Sind Zutaten da?)
2. Küche informieren (Was soll gekocht werden?)
3. Kochen lassen
4. Preis berechnen lassen
5. Bon ausdrucken lassen

→ **5 Schritte** die du selbst machen müsstest!

**Mit Facade (einfach):**
Du sagst einfach: `restaurantFacade.OrderDinner("Pizza")`
→ **1 Schritt** und der Kellner kümmert sich um alles!


-----

## Deine Aufgabe

Du bekommst den Code, aber einige Methoden sind **leer**.
Deine Aufgabe ist es, die leeren Methoden auszufüllen.

### Was du siehst:

- **Kitchen.cs** - Die Küche (fertig ✓)
- **Inventory.cs** - Das Lager (fertig ✓)
- **CashRegister.cs** - Die Kasse (fertig ✓)
- **RestaurantFacade.cs** - Der Kellner (**leer - HIER ARBEITEST DU**)
- **Program.cs** - Das Demo-Programm (**leer - HIER ARBEITEST DU**)

### Was du tun musst:

1. Öffne **RestaurantFacade.cs** und fülle die TODO-Methodenaufrufe aus
2. Öffne **Program.cs** und erstelle die Abteilungen
3. Führe das Programm mit `dotnet run` aus

## Das Muster verstehen

Das **Facade Pattern** versteckt komplizierte Logik hinter einer einfachen Schnittstelle.

```mermaid
graph LR
    Client[Client / Program]
    Facade[Facade / Kellner]
    Kitchen[Küche]
    Inventory[Lager]
    CashRegister[Kasse]
    Client -->|" OrderDinner() "| Facade
    Facade -->|ruft auf| Kitchen
    Facade -->|ruft auf| Inventory
    Facade -->|ruft auf| CashRegister
    style Facade fill: #e1f5fe
    style Client fill: #f3e5f5
```

Der Client muss nicht wissen, wie die Küche funktioniert.
Der Client muss nur **einen** Befehl geben.

## Erfolgskriterien

Wenn du alles richtig gemacht hast:

- Das Programm kompiliert ohne Fehler
- Bei `dotnet run` siehst du eine schöne Ausgabe
- Du verstehst, warum der Kellner (Facade) wichtig ist

## Tipp

Lies die Kommentare in den TODO-Zeilen genau!
Sie sagen dir genau, was du aufrufen sollst.