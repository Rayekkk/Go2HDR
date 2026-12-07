namespace Go2HDR.Services;

// Follows the built-in display's HDR state and screen brightness, and applies the SDR white level from the curve.
// The tray agent calls everything from its window thread, so there is no locking here.
public sealed class HdrService
{
    private readonly DisplayConfigService _display;
    private readonly SettingsService _settings;
    private bool _stateUnavailableLogged;

    public bool IsHdrActive { get; private set; }
    public bool IsStateAvailable { get; private set; }
    // Screen brightness in percent, once Windows has reported it.
    public byte? Brightness { get; private set; }

    // HDR state, its availability or the brightness changed.
    public event Action? Changed;

    public HdrService(DisplayConfigService display, SettingsService settings)
    {
        _display = display;
        _settings = settings;
    }

    public AgentStatus Status => new(IsStateAvailable, IsHdrActive, Brightness);

    public void Poll(bool forceRefresh = false)
    {
        BuiltInHdrState state = _display.GetBuiltInHdrState();
        if (state == BuiltInHdrState.Unavailable)
        {
            if (!_stateUnavailableLogged)
                AppLog.Write("HDR state is temporarily unavailable; preserving the previous state.");
            _stateUnavailableLogged = true;
            if (IsStateAvailable)
            {
                IsStateAvailable = false;
                Changed?.Invoke();
            }
            return;
        }
        _stateUnavailableLogged = false;

        bool hdrNow = state == BuiltInHdrState.Active;
        bool changed = !IsStateAvailable || hdrNow != IsHdrActive;
        IsStateAvailable = true;
        IsHdrActive = hdrNow;
        if (changed) Changed?.Invoke();
        if (changed || forceRefresh) Refresh();
    }

    public void SetBrightness(byte brightness)
    {
        if (Brightness == brightness) return;
        Brightness = brightness;
        Changed?.Invoke();
        Refresh();
    }

    // Applies the SDR level for the current brightness, e.g. after the curve was saved.
    public void Refresh()
    {
        if (!IsHdrActive || !_settings.Current.IsEnabled || Brightness is not { } brightness) return;
        _display.SetSdrWhiteLevel(_settings.GetSdrValue(brightness));
    }
}
