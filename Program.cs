namespace FacadePattern;

/// <summary>
/// Das Hauptprogramm zeigt das Facade Pattern mit einem Home Theater Beispiel.
///
/// Wir demonstrieren hier:
///
/// 1. Die Subsysteme (einzelne Komponenten):
///    - Projector (Projektor)
///    - SoundSystem (Soundsystem)
///    - StreamingDevice (Streaming-Gerät)
///
/// 2. Die Fassade (HomeTheaterFacade):
///    - Versteckt die Komplexität
///    - Bietet einfache Methoden wie "WatchMovie"
///    - Koordiniert alle Subsysteme
///
/// 3. Der Client:
///    - Nutzt nur die Fassade
///    - Muss die Einzelteile nicht kennen
/// </summary>
class Program
{
    /// <summary>
    /// Die Main Methode - hier startet alles!
    /// </summary>
    static void Main(string[] args)
    {
        // Zeige die Erklärung des Patterns
        PrintPatternExplanation();

        // Starte die Demonstration
        RunDemo();

        // Zeige eine Zusammenfassung
        PrintSummary();
    }

    /// <summary>
    /// Zeigt die Erklärung des Facade Patterns auf der Konsole.
    /// </summary>
    static void PrintPatternExplanation()
    {
        Console.WriteLine();
        Console.WriteLine("Das Facade Pattern bietet eine einfache Schnittstelle zu einem");
        Console.WriteLine("komplexen System. Es versteckt die Komplexität und macht das");
        Console.WriteLine("System leichter nutzbar.");
        Console.WriteLine();
        Console.WriteLine("Beispiel: Home Theater");
        Console.WriteLine("───────────────────────────────────────────────────────────────────");
        Console.WriteLine();
        Console.WriteLine("  Stell dir vor, du willst einen Film im Home Theater schauen.");
        Console.WriteLine();
        Console.WriteLine("  OHNE Fassade (kompliziert):");
        Console.WriteLine("    1. Projektor einschalten");
        Console.WriteLine("    2. Projektor auf HDMI 1 stellen");
        Console.WriteLine("    3. Soundsystem einschalten");
        Console.WriteLine("    4. Soundsystem Lautstärke auf 5 stellen");
        Console.WriteLine("    5. Streaming-Gerät einschalten");
        Console.WriteLine("    6. Streaming-Gerät App starten (z.B. Netflix)");
        Console.WriteLine("    → 6 Schritte! Der Client muss alles wissen!");
        Console.WriteLine();
        Console.WriteLine("  MIT Fassade (einfach):");
        Console.WriteLine("    1. homeTheater.WatchMovie(\"Netflix\")");
        Console.WriteLine("    → 1 Schritt! Die Fassade kümmert sich um alles!");
        Console.WriteLine();
        Console.WriteLine("Struktur:");
        Console.WriteLine("───────────────────────────────────────────────────────────────────");
        Console.WriteLine();
        Console.WriteLine("  ┌─────────────┐         ┌───────────────────┐");
        Console.WriteLine("  │   CLIENT    │────────▶│      FASSADE      │");
        Console.WriteLine("  │             │  nutzt  │ (HomeTheater)     │");
        Console.WriteLine("  └─────────────┘         └─────────┬─────────┘");
        Console.WriteLine("                                    │");
        Console.WriteLine("                    ┌───────────────┼───────────────┐");
        Console.WriteLine("                    ▼               ▼               ▼");
        Console.WriteLine("             ┌───────────┐   ┌─────────────┐   ┌────────────┐");
        Console.WriteLine("             │ Projektor │   │ Soundsystem │   │  Streaming │");
        Console.WriteLine("             └───────────┘   └─────────────┘   └────────────┘");
        Console.WriteLine("                    SUBSYSTEME (einzelne Komponenten)");
        Console.WriteLine();
    }

    /// <summary>
    /// Führt die Demo aus, die das Facade Pattern in Aktion zeigt.
    /// </summary>
    static void RunDemo()
    {
        Console.WriteLine();

        // Schritt 1: Erstelle die einzelnen Subsysteme
        // Diese könnten auch von außen übergeben werden (Dependency Injection)
        Console.WriteLine("1. Erstelle die Subsysteme (einzelne Komponenten):");
        var projector = new Subsystems.Projector();
        var soundSystem = new Subsystems.SoundSystem();
        var streamingDevice = new Subsystems.StreamingDevice();
        Console.WriteLine("   ✓ Projektor erstellt");
        Console.WriteLine("   ✓ Soundsystem erstellt");
        Console.WriteLine("   ✓ Streaming-Gerät erstellt");
        Console.WriteLine();

        // Schritt 2: Erstelle die Fassade und übergib ihr die Subsysteme
        // Die Fassade "wischt" die Komplexität unter den Teppich
        Console.WriteLine("2. Erstelle die Fassade (übergib die Subsysteme):");
        var homeTheater = new Facade.HomeTheaterFacade(
            projector,
            soundSystem,
            streamingDevice);
        Console.WriteLine("   ✓ HomeTheaterFacade erstellt mit allen Komponenten");
        Console.WriteLine();

        // Schritt 3: Jetzt kann der Client super einfach einen Film schauen!
        // Der Client muss sich nicht um Projektor, Soundsystem etc. kümmern.
        // Er ruft einfach nur WatchMovie auf!
        Console.WriteLine("3. Der Client ruft nur EINE Methode auf: WatchMovie(\"Netflix\")");
        Console.WriteLine();
        homeTheater.WatchMovie("Netflix");

        // Bonus: Noch ein Beispiel mit einer anderen App
        Console.WriteLine("═══════════════════════════════════════════════════════════════════");
        Console.WriteLine("BONUS: Noch ein Film mit einer anderen App!");
        Console.WriteLine("═══════════════════════════════════════════════════════════════════");
        Console.WriteLine();
        homeTheater.WatchMovie("Spotify");
        homeTheater.EndMovie();
    }

    /// <summary>
    /// Zeigt eine Zusammenfassung des Facade Patterns.
    /// </summary>
    static void PrintSummary()
    {
        Console.WriteLine();
        Console.WriteLine("╔═══════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                         ZUSAMMENFASSUNG                           ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════════╝");
        Console.WriteLine();
        Console.WriteLine("Das Facade Pattern ist超级useful wenn:");
        Console.WriteLine("  ✓ Du ein komplexes System hast");
        Console.WriteLine("  ✓ Clients nur eine einfache Schnittstelle brauchen");
        Console.WriteLine("  ✓ Du die Komplexität verstecken willst");
        Console.WriteLine();
        Console.WriteLine("In unserem Beispiel:");
        Console.WriteLine("  ✓ Der Client ruft nur WatchMovie() auf");
        Console.WriteLine("  ✓ Die Fassade kümmert sich um alle Einzelteile");
        Console.WriteLine("  ✓ Änderungen an den Subsystemen betreffen nicht den Client");
        Console.WriteLine();
        Console.WriteLine("Wichtige Konzepte:");
        Console.WriteLine("  ✓ Fassade (Facade): Die einfache Schnittstelle");
        Console.WriteLine("  ✓ Subsysteme: Die einzelnen Komponenten");
        Console.WriteLine("  ✓ Client: Nutzt nur die Fassade");
        Console.WriteLine("  ✓ Dependency Injection: Fassade bekommt Subsysteme übergeben");
        Console.WriteLine();
        Console.WriteLine("╔═══════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║              VIELEN DANK FÜRS ZUSCHAUEN!  ✓                      ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════════╝");
    }
}