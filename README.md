# Das Facade Pattern - Unterrichtseinheit

- Von Adrian Scholand und Tobias Hopp

## Was ist das Facade Pattern?

Das **Facade Pattern** (auf Deutsch: "Fassaden-Muster") ist ein Entwurfsmuster in der Softwareentwicklung. Es bietet
eine **einfache Schnittstelle** zu einem komplexen System.

### Die Idee dahinter

Stell dir vor, du stehst vor einem großen Gebäude mit vielen Räumen, Korridoren und Hintereingängen. Als Besucher musst
du nicht jeden Raum einzeln kennen – du gehst einfach durch den **Haupteingang** und findest dich zurecht.

Genau so funktioniert das Facade Pattern: Die "Fassade" ist der **Eingang** zu einem komplexen System. Der Client muss
nur diesen Eingang kennen und nicht alle Einzelteile.

## Projekt-Struktur

```
facade-pattern/
├── README.md
├── .gitignore
│
├── Example/                        # ✅ Gutes Beispiel (Home Theater)
│   ├── FacadePattern.csproj
│   ├── Program.cs
│   ├── Facade/
│   │   └── HomeTheaterFacade.cs
│   └── Subsystems/
│       ├── Projector.cs
│       ├── SoundSystem.cs
│       └── StreamingDevice.cs
│
├── BadExample/                     # ❌ Schlechtes Beispiel (zum Vergleich)
│   ├── BadExample.csproj
│   ├── Program.cs
│   ├── BadHomeTheaterFacade.cs     # God Class mit allen Problemen
│   └── Subsystems.cs
│
└── Uebung/                        # 📝 Übung für Schüler (Restaurant)
    ├── BestellSystem.csproj
    ├── Aufgabenstellung.md
    ├── Program.cs
    ├── Facade/
    │   └── RestaurantFacade.cs       # ⚠️ MIT TODOs - Schüler füllen aus
    └── Subsystems/
        ├── Kitchen.cs
        ├── Inventory.cs
        └── CashRegister.cs

└── Musterloesung/                  # ✅ Fertige Lösung (für Lehrer)
    ├── BestellSystem.csproj
    ├── Program.cs
    ├── Facade/
    │   └── RestaurantFacade.cs     # ✅ TODOs ausgefüllt
    └── Subsystems/
        ├── Kitchen.cs
        ├── Inventory.cs
        └── CashRegister.cs
```

## Das Home Theater Beispiel

### Das Problem (OHNE Facade Pattern)

Wenn du einen Film schauen willst, müsstest du **6 Schritte** selbst machen:

1. Projektor einschalten
2. Projektor auf HDMI 1 stellen
3. Soundsystem einschalten
4. Soundsystem Lautstärke auf 5 stellen
5. Streaming-Gerät einschalten
6. Streaming-Gerät App starten (z.B. Netflix)

> Der Client muss alles wissen und in der richtigen Reihenfolge aufrufen!

### Die Lösung (MIT Facade Pattern)

Der Client ruft nur **eine einzige Methode** auf:

```csharp
homeTheater.WatchMovie("Netflix");
```

Die Fassade kümmert sich um alle 6 Schritte!

### Beispiel ausführen

```bash
cd Example
dotnet run
```

## Die Struktur

```mermaid
graph TB
    Client[Client / Program]
    Facade["Facade<br/>(HomeTheaterFacade)"]
    Projector[Projektor]
    SoundSystem[SoundSystem]
    Streaming[StreamingDevice]
    Client -->|" WatchMovie() "| Facade
    Facade -->|" TurnOn() "| Projector
    Facade -->|" SetInput() "| Projector
    Facade -->|" TurnOn() "| SoundSystem
    Facade -->|" SetVolume() "| SoundSystem
    Facade -->|" TurnOn() "| Streaming
    Facade -->|" PlayApp() "| Streaming
    style Client fill: #f3e5f5
    style Facade fill: #e1f5fe
```

- **Client**: Nutzt nur die Fassade, kennt die Einzelteile nicht
- **Facade**: Bietet einfache Methoden, koordiniert alle Subsysteme
- **Subsysteme**: Die einzelnen Komponenten, die unabhängig funktionieren

## Die Übung

Im Ordner `Uebung/` finden Schüler eine Übung mit dem **Restaurant-Szenario**.

### Das Szenario

Ein Gast kommt ins Restaurant und will einfach nur "Abendessen bestellen". Der Kellner (Facade) koordiniert:

- Die **Küche** muss kochen
- Das **Lager** prüft die Zutaten
- Die **Kasse** berechnet den Preis

### Was zu tun ist

Die Schüler erhalten:

- Die **Subsysteme** (Kitchen, Inventory, CashRegister) sind fertig ausgefüllt
- Die **Facade** (RestaurantFacade) und **Program.cs** haben leere TODOs
- TODO-Kommentare die genau sagen, was aufgerufen werden soll

Sie müssen:

- Die `OrderDinner()` Methode in RestaurantFacade ausfüllen
- Die Abteilungen in Program.cs erstellen und der Fassade übergeben

### Die Übung starten

```bash
cd Uebung
dotnet run
```

Zuerst gibt es **Kompilierungsfehler** – die TODOs müssen erst ausgefüllt werden.

## Vorteile des Facade Patterns

| Vorteil               | Erklärung                                            |
|-----------------------|------------------------------------------------------|
| **Einfachheit**       | Der Client braucht nur eine Methode aufzurufen       |
| **Übersichtlichkeit** | Der Client-Code ist sauber und lesbar                |
| **Wartbarkeit**       | Änderungen an Subsystemen betreffen nicht den Client |
| **Entkopplung**       | Der Client ist nicht von den Subsystemen abhängig    |

## Nachteile

| Nachteil        | Erklärung                                                |
|-----------------|----------------------------------------------------------|
| **Abstraktion** | Es kann eine zusätzliche Schicht bedeuten                |
| **God Class**   | Wenn die Fassade zu viel macht, wird sie unübersichtlich |

## Schlechtes Beispiel zum Vergleich

Im Ordner `BadExample/` findest du ein **schlechtes** Facade Pattern. Es zeigt:

- **God Class**: Die Fassade macht zu viel (Licht, Leinwand, Audio, Video, Streaming, DB, E-Mail)
- **Keine Dependency Injection**: Abhängigkeiten werden selbst erstellt (`new DatabaseConnection()`)
- **Keine echte Vereinfachung**: Für jede Kleinigkeit braucht man eine neue Methode
- **Inkonsistente API**: `StartMovie()` macht 20 verschiedene Dinge
- **Direkter Zugriff**: `GetStreamingService()` gibt interne Subsysteme preis

```bash
cd BadExample
dotnet run
```

Vergleiche es mit dem guten Beispiel in `Example/`!

## Wann verwendet man das Facade Pattern?

1. Wenn du ein **komplexes System** hast, das viele Einzelteile enthält
2. Wenn Clients nur eine **einfache Schnittstelle** brauchen
3. Wenn du die **Komplexität verstecken** willst
4. Wenn du das System **leichter nutzbar** machen willst

## Dependency Injection

Ein wichtiges Konzept im Facade Pattern ist die **Dependency Injection**. Die Fassade bekommt ihre Subsysteme nicht
selbst erstellt, sondern **übergeben**:

```csharp
public HomeTheaterFacade(Projector projector, SoundSystem soundSystem, StreamingDevice streamingDevice)
{
    _projector = projector;
    _soundSystem = soundSystem;
    _streamingDevice = streamingDevice;
}
```

Das hat Vorteile:

- Die Subsysteme können leicht ausgetauscht werden
- Die Fassade kann einfach getestet werden
- Die Abhängigkeiten sind klar sichtbar
