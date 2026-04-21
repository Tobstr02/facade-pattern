namespace FacadePattern;


class Program
{
    /// <summary>
    /// Die Main Methode - hier startet alles!
    /// </summary>
    static void Main(string[] args)
    {
        // Starte die Demonstration
        RunDemo();
    }
    
    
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
}