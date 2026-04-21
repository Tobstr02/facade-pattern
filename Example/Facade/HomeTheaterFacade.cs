using FacadePattern.Subsystems;

namespace FacadePattern.Facade;

/// <summary>
/// Die HomeTheaterFacade ist das Herzstück des Facade Patterns.
/// Sie bietet eine einfache Schnittstelle zu einem komplexen System.
///
/// PROBLEM OHNE FASSADE:
/// Der Client müsste otherwise so viel wissen:
/// - Projektor einschalten
/// - Projektor auf HDMI 1 stellen
/// - Soundsystem einschalten
/// - Soundsystem Lautstärke auf 5 stellen
/// - Streaming-Gerät einschalten
/// - Streaming-Gerät App starten
/// - Und alle Fehlerfälle selbst behandeln!
///
/// Mit der Fassade geht das in EINER Zeile!
/// </summary>
public class HomeTheaterFacade
{
    // Die Fassade kennt alle Subsysteme und steuert sie.
    // Der Client kennt nur die Fassade, nicht die Einzelteile.

    /// <summary>
    /// Referenz auf den Projektor.
    /// </summary>
    private readonly Projector _projector;

    /// <summary>
    /// Referenz auf das Soundsystem.
    /// </summary>
    private readonly SoundSystem _soundSystem;

    /// <summary>
    /// Referenz auf das Streaming-Gerät.
    /// </summary>
    private readonly StreamingDevice _streamingDevice;

    /// <summary>
    /// Konstruktor mit Dependency Injection.
    /// Die Fassade bekommt alle Subsysteme übergeben - das nennt man "Dependency Injection".
    /// So kann man die Subsysteme leicht austauschen oder testen.
    /// </summary>
    /// <param name="projector">Der Projektor</param>
    /// <param name="soundSystem">Das Soundsystem</param>
    /// <param name="streamingDevice">Das Streaming-Gerät</param>
    public HomeTheaterFacade(
        Projector projector,
        SoundSystem soundSystem,
        StreamingDevice streamingDevice)
    {
        _projector = projector;
        _soundSystem = soundSystem;
        _streamingDevice = streamingDevice;
    }

    /// <summary>
    /// Spielt einen Film ab - die magische Alles-in-Einem Methode!
    ///
    /// Stellt dir vor, du willst einen Film sehen.
    /// Ohne Fassade müsstest du 6 Schritte selbst machen.
    /// Mit der Fassade sagst du einfach nur "Film ab!"
    /// </summary>
    /// <param name="appName">Der Name der Streaming-App (z.B. "Netflix", "Disney+")</param>
    public void WatchMovie(string appName)
    {
        Console.WriteLine("\n--- Starte Film-Abend ---");
        Console.WriteLine($"  Client: 'Ich will {appName} schauen!'");
        Console.WriteLine();

        // Schritt 1: Projektor einschalten
        _projector.TurnOn();

        // Schritt 2: Projektor auf den richtigen Eingang stellen
        _projector.SetInput("HDMI 1");

        // Schritt 3: Soundsystem einschalten
        _soundSystem.TurnOn();

        // Schritt 4: Richtige Lautstärke einstellen
        _soundSystem.SetVolume(5);

        // Schritt 5: Streaming-Gerät einschalten
        _streamingDevice.TurnOn();

        // Schritt 6: Gewünschte App starten
        _streamingDevice.PlayApp(appName);

        Console.WriteLine();
        Console.WriteLine("  Client: 'Perfekt! Ich muss nur DIESE Methode aufrufen!'");
        Console.WriteLine("--- Film läuft! ---\n");
    }

    /// <summary>
    /// Beendet den Film-Abend und schaltet alles aus.
    ///
    /// Auch hier muss der Client nur EINE Methode aufrufen.
    /// Die Fassade kümmert sich um alle Routineschritte.
    /// </summary>
    public void EndMovie()
    {
        Console.WriteLine("\n--- Beende Film-Abend ---");

        // Alle Geräte ausschalten in umgekehrter Reihenfolge
        _streamingDevice.TurnOff();
        _soundSystem.TurnOff();
        _projector.TurnOff();

        Console.WriteLine("--- Alles aus! ---");
    }
}