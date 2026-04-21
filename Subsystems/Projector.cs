namespace FacadePattern.Subsystems;

/// <summary>
/// Der Projektor ist ein eigenständiges Subsystem.
/// Er kann allein existieren und funktionieren, ohne die anderen Teile zu kennen.
/// </summary>
public class Projector
{
    /// <summary>
    /// Der aktuelle Eingang des Projektors (z.B. "HDMI 1", "HDMI 2", "VGA").
    /// </summary>
    private string _currentInput = string.Empty;

    /// <summary>
    /// Ist der Projektor gerade eingeschaltet?
    /// </summary>
    private bool _isOn;

    /// <summary>
    /// Schaltet den Projektor ein.
    /// Das ist eine einfache Operation, aber der Client muss wissen,
    /// dass er den Projektor einschalten muss, bevor er ihn nutzen kann.
    /// </summary>
    public void TurnOn()
    {
        _isOn = true;
        Console.WriteLine("  [Projektor] wurde eingeschaltet");
    }

    /// <summary>
    /// Schaltet den Projektor aus.
    /// </summary>
    public void TurnOff()
    {
        _isOn = false;
        _currentInput = string.Empty;
        Console.WriteLine("  [Projektor] wurde ausgeschaltet");
    }

    /// <summary>
    /// Stellt den Eingang des Projektors ein (z.B. "HDMI 1").
    /// Der Client muss wissen, welcher Eingang verfügbar ist.
    /// </summary>
    /// <param name="input">Der Eingangskanal wie "HDMI 1" oder "VGA"</param>
    public void SetInput(string input)
    {
        if (!_isOn)
        {
            Console.WriteLine("  [Projektor] Warnung: Projektor ist aus! Einschalten zuerst.");
            return;
        }

        _currentInput = input;
        Console.WriteLine($"  [Projektor] Eingang gestellt auf: {input}");
    }
}