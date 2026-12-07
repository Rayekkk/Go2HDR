using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Go2HDR.Models;
using Go2HDR.Services;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Threading;

namespace Go2HDR.ViewModels;

public partial class SdrCurveViewModel : ObservableObject
{
    private const long MaximumImportBytes = 1_048_576;
    private static readonly JsonSerializerOptions ExportJsonOptions = new() { WriteIndented = true };
    private readonly SettingsService _settings;
    private readonly DispatcherTimer _saveDebounce;
    private const int MaximumUndoSteps = 100;
    private Stack<CurveState> _undo = new();
    private readonly Stack<CurveState> _redo = new();
    // The curve as last saved: what an undo step returns to.
    private CurveState? _committed;

    // One saved curve: the minimum brightness and the SDR level of every level from it to 100.
    private sealed record CurveState(int Minimum, double[] Values)
    {
        public static CurveState Of(int minimum, IEnumerable<CurvePoint> points) =>
            new(minimum, [.. points.OrderBy(p => p.Brightness).Select(p => p.SdrValue)]);

        public bool SameAs(CurveState other) => Minimum == other.Minimum && Values.SequenceEqual(other.Values);
    }

    public ObservableCollection<CurvePoint> CurvePoints { get; } = [];

    [ObservableProperty] private CurvePoint? _selectedPoint;
    [ObservableProperty] private int _minimumBrightness;
    [ObservableProperty] private int _pendingMinBrightness;
    [ObservableProperty] private bool _isHdrActive;
    [ObservableProperty] private byte _currentBrightness;

    public CurvePoint? ActivePoint => IsHdrActive
        ? CurvePoints.FirstOrDefault(p => (int)Math.Round(p.Brightness) == CurrentBrightness)
        : null;

    public SdrCurveViewModel(SettingsService settings, HdrService hdr, BrightnessService brightness)
    {
        _settings = settings;
        _saveDebounce = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
        _saveDebounce.Tick += (_, _) => { _saveDebounce.Stop(); SaveCurve(); };

        hdr.HdrStateChanged += active => Application.Current.Dispatcher.InvokeAsync(() => IsHdrActive = active);
        hdr.BrightnessChanged += b => Application.Current.Dispatcher.InvokeAsync(() => CurrentBrightness = b);

#pragma warning disable MVVMTK0034
        _minimumBrightness = _settings.Current.MinimumBrightness;
        _pendingMinBrightness = _settings.Current.MinimumBrightness;
        _isHdrActive = hdr.IsHdrActive;
        if (_isHdrActive && brightness.TryGetCurrentBrightness(out byte currentBrightness))
            _currentBrightness = currentBrightness;
#pragma warning restore MVVMTK0034
        LoadFromSettings();
        _committed = CurveState.Of(MinimumBrightness, CurvePoints);
    }

    partial void OnIsHdrActiveChanged(bool value) => OnActivePointChanged();
    partial void OnCurrentBrightnessChanged(byte value) => OnActivePointChanged();

    private void OnActivePointChanged()
    {
        OnPropertyChanged(nameof(ActivePoint));
        GoToActivePointCommand.NotifyCanExecuteChanged();
    }

    private void LoadFromSettings() =>
        ReplacePoints(Enumerable.Range(MinimumBrightness, 101 - MinimumBrightness)
            .Select(b => new CurvePoint(b, _settings.GetSdrValue((byte)b))));

    private void ReplacePoints(IEnumerable<CurvePoint> points)
    {
        foreach (var old in CurvePoints) old.PropertyChanged -= OnPointPropertyChanged;
        CurvePoints.Clear();
        foreach (var pt in points)
        {
            pt.PropertyChanged += OnPointPropertyChanged;
            CurvePoints.Add(pt);
        }
    }

    private void OnPointPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        _saveDebounce.Stop();
        _saveDebounce.Start();
        UndoCommand.NotifyCanExecuteChanged();
    }

    partial void OnMinimumBrightnessChanged(int value)
    {
        int clamped = Math.Clamp(value, AppSettings.MinimumAllowedBrightness,
            AppSettings.MaximumMinimumBrightness);
        if (value != clamped)
        {
            MinimumBrightness = clamped;
            return;
        }

        var below = CurvePoints.Where(p => p.Brightness < value).ToList();
        foreach (var p in below) { p.PropertyChanged -= OnPointPropertyChanged; CurvePoints.Remove(p); }

        var taken = CurvePoints.Select(p => (int)Math.Round(p.Brightness)).ToHashSet();
        for (int b = value; b <= 100; b++)
        {
            if (!taken.Contains(b))
            {
                var pt = new CurvePoint(b, _settings.GetSdrValue((byte)b));
                pt.PropertyChanged += OnPointPropertyChanged;
                CurvePoints.Add(pt);
            }
        }

        SelectedPoint = null;
        PendingMinBrightness = value;
        _settings.Current.MinimumBrightness = value;
        SaveCurve();
    }

    [RelayCommand]
    public void ApplyMinBrightness() => MinimumBrightness = PendingMinBrightness;

    // Saves the curve; the state saved before becomes one undo step, so a burst of edits (a drag, held arrow keys,
    // clicks within the save delay) undoes as one.
    public void SaveCurve()
    {
        _saveDebounce.Stop();
        var state = CurveState.Of(MinimumBrightness, CurvePoints);
        if (_committed is { } previous && !previous.SameAs(state))
        {
            _undo.Push(previous);
            if (_undo.Count > MaximumUndoSteps) _undo = new Stack<CurveState>(_undo.Take(MaximumUndoSteps).Reverse());
            _redo.Clear();
        }
        _committed = state;
        Persist();
    }

    private void Persist()
    {
        _settings.Current.CurvePoints = CurvePoints.OrderBy(p => p.Brightness)
            .Select(p => new CurvePoint(p.Brightness, p.SdrValue)).ToList();
        _settings.Save();
        UndoCommand.NotifyCanExecuteChanged();
        RedoCommand.NotifyCanExecuteChanged();
    }

    private bool CanUndo() => _undo.Count > 0 || _saveDebounce.IsEnabled;
    private bool CanRedo() => _redo.Count > 0;

    [RelayCommand(CanExecute = nameof(CanUndo))]
    private void Undo()
    {
        // Edits still waiting for the save delay are committed first, so undo takes them back.
        if (_saveDebounce.IsEnabled) SaveCurve();
        if (_undo.Count == 0) return;
        _redo.Push(_committed!);
        Restore(_undo.Pop());
    }

    [RelayCommand(CanExecute = nameof(CanRedo))]
    private void Redo()
    {
        if (_saveDebounce.IsEnabled) SaveCurve();
        if (_redo.Count == 0) return;
        _undo.Push(_committed!);
        Restore(_redo.Pop());
    }

    private void Restore(CurveState state)
    {
        if (state.Minimum == MinimumBrightness && state.Values.Length == CurvePoints.Count)
        {
            // Same levels: change the values in place, so the selection and the table's scroll stay.
            var sorted = CurvePoints.OrderBy(p => p.Brightness).ToList();
            for (int i = 0; i < sorted.Count; i++) sorted[i].SdrValue = state.Values[i];
        }
        else
        {
#pragma warning disable MVVMTK0034
            _minimumBrightness = state.Minimum;
            _pendingMinBrightness = state.Minimum;
#pragma warning restore MVVMTK0034
            OnPropertyChanged(nameof(MinimumBrightness));
            OnPropertyChanged(nameof(PendingMinBrightness));
            _settings.Current.MinimumBrightness = state.Minimum;
            ReplacePoints(state.Values.Select((s, i) => new CurvePoint(state.Minimum + i, s)));
            SelectedPoint = null;
        }
        _saveDebounce.Stop();
        _committed = state;
        Persist();
        OnActivePointChanged();
    }

    [RelayCommand(CanExecute = nameof(CanGoToActivePoint))]
    private void GoToActivePoint() => SelectedPoint = ActivePoint;

    private bool CanGoToActivePoint() => ActivePoint is not null;

    [RelayCommand]
    public void ResetToDefault()
    {
        // Set backing fields directly to skip OnMinimumBrightnessChanged side-effects;
        // LoadFromSettings() will rebuild CurvePoints from scratch anyway.
#pragma warning disable MVVMTK0034
        _minimumBrightness = AppSettings.DefaultMinimumBrightness;
        _pendingMinBrightness = AppSettings.DefaultMinimumBrightness;
#pragma warning restore MVVMTK0034
        OnPropertyChanged(nameof(MinimumBrightness));
        OnPropertyChanged(nameof(PendingMinBrightness));
        _settings.Current.MinimumBrightness = AppSettings.DefaultMinimumBrightness;
        _settings.Current.CurvePoints = AppSettings.DefaultCurve();
        LoadFromSettings();
        SaveCurve();
        SelectedPoint = null;
    }

    [RelayCommand]
    public void SetAllTo100()
    {
        foreach (var pt in CurvePoints)
            pt.SdrValue = 100;
        SaveCurve();
    }

    [RelayCommand]
    public void ExportCurve()
    {
        var dialog = new SaveFileDialog
        {
            Title = "Export SDR Curve",
            Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
            DefaultExt = ".json",
            FileName = "sdr_curve.json"
        };
        if (dialog.ShowDialog() != true) return;

        try
        {
            var pts = CurvePoints.OrderBy(p => p.Brightness)
                .Select(p => new { brightness = (int)Math.Round(p.Brightness), sdrValue = p.SdrValue });
            var json = JsonSerializer.Serialize(pts, ExportJsonOptions);
            string temporaryPath = dialog.FileName + ".tmp";
            try
            {
                File.WriteAllText(temporaryPath, json);
                File.Move(temporaryPath, dialog.FileName, overwrite: true);
            }
            finally
            {
                try { File.Delete(temporaryPath); }
                catch { }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to export curve:\n{ex.Message}", "Export Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    [RelayCommand]
    public void ImportCurve()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Import SDR Curve",
            Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
            DefaultExt = ".json"
        };
        if (dialog.ShowDialog() != true) return;

        try
        {
            if (new FileInfo(dialog.FileName).Length > MaximumImportBytes)
                throw new FormatException("File is too large. Curve presets must be 1 MB or smaller.");

            var json = File.ReadAllText(dialog.FileName);
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() is < 2 or > 100)
                throw new FormatException("File must contain a JSON array with 2 to 100 points.");

            var imported = new List<(int brightness, double sdrValue)>();
            foreach (var el in root.EnumerateArray())
            {
                if (el.ValueKind != JsonValueKind.Object ||
                    !el.TryGetProperty("brightness", out JsonElement brightnessElement) ||
                    !el.TryGetProperty("sdrValue", out JsonElement sdrElement))
                    throw new FormatException("Each point must contain brightness and sdrValue numbers.");

                double rawBrightness = brightnessElement.GetDouble();
                double s = sdrElement.GetDouble();
                if (!double.IsFinite(rawBrightness) || !double.IsFinite(s))
                    throw new FormatException("Curve values must be finite numbers.");

                int b = (int)Math.Round(rawBrightness);
                if (b is < AppSettings.MinimumAllowedBrightness or > 100 || s is < 0 or > 100)
                    throw new FormatException("Brightness must be 1–100 and SDR level must be 0–100.");
                imported.Add((b, s));
            }

            if (imported.Select(p => p.brightness).Distinct().Count() != imported.Count)
                throw new FormatException("Curve points must use unique brightness values.");

            int minB = imported.Min(p => p.brightness);
            if (minB > AppSettings.MaximumMinimumBrightness)
                throw new FormatException($"Minimum brightness cannot exceed {AppSettings.MaximumMinimumBrightness}%.");

            imported.Sort((left, right) => left.brightness.CompareTo(right.brightness));
            if (imported[^1].brightness < 100)
                imported.Add((100, imported[^1].sdrValue));

            _settings.Current.MinimumBrightness = minB;
            _settings.Current.CurvePoints = imported
                .Select(point => new CurvePoint(point.brightness, point.sdrValue)).ToList();
            if (!_settings.Save())
                throw new IOException("The imported curve could not be saved.");

#pragma warning disable MVVMTK0034
            _minimumBrightness = minB;
            _pendingMinBrightness = minB;
#pragma warning restore MVVMTK0034
            OnPropertyChanged(nameof(MinimumBrightness));
            OnPropertyChanged(nameof(PendingMinBrightness));
            LoadFromSettings();
            SelectedPoint = null;
            SaveCurve(); // makes the import one undo step
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to import curve:\n{ex.Message}", "Import Error",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
