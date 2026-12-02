namespace GameRoot.Checks;

/// <summary>The outcome of one check: the value to display.</summary>
/// <param name="Plain">True when the value is shown as plain text with no indicator light.</param>
public sealed record CheckResult(string Value, bool Plain = false)
{
    public static CheckResult OnOff(bool on) => new(on ? "On" : "Off");
}
