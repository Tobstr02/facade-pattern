namespace FacadePattern.Subsystems;

/// <summary>
/// Das Streaming-Gerät ist ein eigenständiges Subsystem.
/// Es ermöglicht das Abspielen von Apps wie Netflix, Disney+ oder Spotify.
/// </summary>
public class StreamingDevice
{
    /// <summary>
    /// Der Name der aktuell ausgewählten App (z.B. "Netflix", "Spotify").
    /// </summary>
    private string _currentApp = string.Empty;

    /// <summary>
    /// Ist das Gerät eingeschaltet?
    /// </summary>
    private bool _isOn;

    /// <summary>
    /// Schaltet das Streaming-Gerät ein.
    /// </summary>
    public void TurnOn()
    {
        _isOn = true;
        Console.WriteLine("  [Streaming-Gerät] wurde eingeschaltet");
    }

    /// <summary>
    /// Schaltet das Streaming-Gerät aus.
    /// </summary>
    public void TurnOff()
    {
        _isOn = false;
        _currentApp = string.Empty;
        Console.WriteLine("  [Streaming-Gerät] wurde ausgeschaltet");
    }

    /// <summary>
    /// Startet eine bestimmte App auf dem Streaming-Gerät.
    /// Der Client muss den korrekten App-Namen kennen.
    /// </summary>
    /// <param name="appName">Der Name der App wie "Netflix", "Spotify", "YouTube"</param>
    public void PlayApp(string appName)
    {
        if (!_isOn)
        {
            Console.WriteLine("  [Streaming-Gerät] Warnung: Gerät ist aus! Einschalten zuerst.");
            return;
        }

        _currentApp = appName;
        Console.WriteLine($"  [Streaming-Gerät] Starte App: {appName}");
    }
}