namespace FacadePattern.Subsystems;

/// <summary>
/// Das Soundsystem ist ein eigenständiges Subsystem.
/// Es funktioniert unabhängig von den anderen Komponenten.
/// </summary>
public class SoundSystem
{
    /// <summary>
    /// Ist das Soundsystem eingeschaltet?
    /// </summary>
    private bool _isOn;

    /// <summary>
    /// Die aktuelle Lautstärke (0 = stumm, 10 = maximum).
    /// </summary>
    private int _volume;

    /// <summary>
    /// Schaltet das Soundsystem ein.
    /// </summary>
    public void TurnOn()
    {
        _isOn = true;
        _volume = 5; // Standard-Lautstärke
        Console.WriteLine("  [Soundsystem] wurde eingeschaltet");
    }

    /// <summary>
    /// Schaltet das Soundsystem aus.
    /// </summary>
    public void TurnOff()
    {
        _isOn = false;
        Console.WriteLine("  [Soundsystem] wurde ausgeschaltet");
    }

    /// <summary>
    /// Stellt die Lautstärke ein.
    /// Der Client muss wissen, dass die Lautstärke zwischen 0 und 10 sein sollte.
    /// </summary>
    /// <param name="level">Lautstärke von 0 (stumm) bis 10 (maximum)</param>
    public void SetVolume(int level)
    {
        if (!_isOn)
        {
            Console.WriteLine("  [Soundsystem] Warnung: Soundsystem ist aus! Einschalten zuerst.");
            return;
        }

        // Lautstärke begrenzen
        _volume = Math.Clamp(level, 0, 10);
        Console.WriteLine($"  [Soundsystem] Lautstärke gestellt auf: {_volume}");
    }
}