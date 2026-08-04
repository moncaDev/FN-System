using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FNSystem.Models;
using FNSystem.Services;
using System.Windows.Threading;

namespace FNSystem.ViewModels;


public enum CombatState { Idle, Running, Paused, Rest, Medical, GameOver }

public partial class CombatViewModel : ObservableObject
{
    private readonly INavigationService _nav;
    private readonly SettingsViewModel  _settings;
    private readonly IHistoryService    _history;

    private CombatRecord? _activeRecord;

    private readonly DispatcherTimer _roundTimer = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly DispatcherTimer _restTimer  = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly DispatcherTimer _medTimer   = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly DispatcherTimer _flashTimer = new() { Interval = TimeSpan.FromMilliseconds(900) };

    private TimeSpan _roundDuration;
    private TimeSpan _restDuration;
    private TimeSpan _medDuration;

    // Estadísticas acumuladas por ronda
    private readonly List<RoundStats> _redRoundStats  = new();
    private readonly List<RoundStats> _blueRoundStats = new();
    private RoundStats _redCurrent  = new();
    private RoundStats _blueCurrent = new();

    public CombatViewModel(INavigationService nav, SettingsViewModel settings, IHistoryService history)
    {
        _nav      = nav;
        _settings = settings;
        _history  = history;
        _roundTimer.Tick += OnRoundTick;
        _restTimer.Tick  += OnRestTick;
        _medTimer.Tick   += OnMedTick;
        _flashTimer.Tick += (_, _) =>
        {
            _flashTimer.Stop();
            RedFlashText  = string.Empty;
            BlueFlashText = string.Empty;
            RedFlashVisible  = false;
            BlueFlashVisible = false;
        };
    }

    public void Initialize()
    {
        _roundDuration = TimeSpan.FromSeconds(_settings.RoundDuration > 0 ? _settings.RoundDuration : 90);
        _restDuration  = TimeSpan.FromSeconds(_settings.Rest > 0 ? _settings.Rest : 30);
        _medDuration   = TimeSpan.FromSeconds(_settings.MedicalTime > 0 ? _settings.MedicalTime : 30);

        CurrentRound = 1;
        State        = CombatState.Idle;
        TimeRemaining  = _roundDuration;
        RestRemaining  = _restDuration;
        RedScore  = 0; BlueScore  = 0;
        RedGamJeom = 0; BlueGamJeom = 0;
        ShowRestOverlay   = false;
        ShowWinnerOverlay = false;
        RedFlashVisible   = false;
        BlueFlashVisible  = false;
        RedFlashText      = string.Empty;
        BlueFlashText     = string.Empty;
        _redRoundStats.Clear();
        _blueRoundStats.Clear();
        _redCurrent  = new RoundStats { Round = 1 };
        _blueCurrent = new RoundStats { Round = 1 };
        UpdateRoundHistoryDisplay();

        _activeRecord = new CombatRecord { StartedAt = DateTime.Now };
        _history.Save(_activeRecord);
    }

    public void InitializeResume(CombatRecord record)
    {
        _roundDuration = TimeSpan.FromSeconds(_settings.RoundDuration > 0 ? _settings.RoundDuration : 90);
        _restDuration  = TimeSpan.FromSeconds(_settings.Rest > 0 ? _settings.Rest : 30);
        _medDuration   = TimeSpan.FromSeconds(_settings.MedicalTime > 0 ? _settings.MedicalTime : 30);

        CurrentRound = record.ResumeRound;
        State        = CombatState.Idle;
        TimeRemaining  = TimeSpan.FromSeconds(record.ResumeTimeRemainingSeconds > 0
                             ? record.ResumeTimeRemainingSeconds
                             : (int)_roundDuration.TotalSeconds);
        RestRemaining  = _restDuration;
        RedScore  = record.ResumeRedScore;
        BlueScore = record.ResumeBlueScore;
        RedGamJeom  = record.ResumeRedGamJeom;
        BlueGamJeom = record.ResumeBlueGamJeom;
        ShowRestOverlay   = false;
        ShowWinnerOverlay = false;
        RedFlashVisible   = false;
        BlueFlashVisible  = false;
        RedFlashText      = string.Empty;
        BlueFlashText     = string.Empty;

        _redRoundStats.Clear();
        _blueRoundStats.Clear();
        foreach (var r in record.RedRoundStats)  _redRoundStats.Add(r);
        foreach (var b in record.BlueRoundStats) _blueRoundStats.Add(b);
        _redCurrent  = new RoundStats { Round = CurrentRound };
        _blueCurrent = new RoundStats { Round = CurrentRound };
        UpdateRoundHistoryDisplay();

        _activeRecord = record;
    }

    // ── Estado ────────────────────────────────────────────────────────────
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusText), nameof(TimerColor), nameof(IsRunningOrPaused))]
    private CombatState _state = CombatState.Idle;

    public bool   IsRunningOrPaused => State == CombatState.Running || State == CombatState.Paused;
    public string StatusText => State switch
    {
        CombatState.Running  => "EN COMBATE",
        CombatState.Paused   => "EN COMBATE",
        CombatState.Rest     => "DESCANSO",
        CombatState.Medical  => "TIEMPO MÉDICO",
        CombatState.GameOver => "FIN DEL COMBATE",
        _                    => "EN ESPERA"
    };
    public string TimerColor => State == CombatState.Medical ? "#FF00E676" : "#FFFFD740";

    // ── Nombres fijos ─────────────────────────────────────────────────────
    public string RedName  => "HONG";
    public string BlueName => "CHONG";

    // ── Ronda ─────────────────────────────────────────────────────────────
    [ObservableProperty] private int _currentRound = 1;

    // ── Marcadores ────────────────────────────────────────────────────────
    [ObservableProperty] private int _redScore;
    [ObservableProperty] private int _blueScore;
    [ObservableProperty] private int _redGamJeom;
    [ObservableProperty] private int _blueGamJeom;

    // ── Flash de puntos (visible ~1s tras sumar) ──────────────────────────
    [ObservableProperty] private string _redFlashText  = string.Empty;
    [ObservableProperty] private string _blueFlashText = string.Empty;
    [ObservableProperty] private bool   _redFlashVisible;
    [ObservableProperty] private bool   _blueFlashVisible;

    // ── Historial de rondas (texto para mostrar en UI) ────────────────────
    [ObservableProperty] private string _redRoundHistory  = string.Empty;
    [ObservableProperty] private string _blueRoundHistory = string.Empty;

    // ── Timers ────────────────────────────────────────────────────────────
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TimerDisplay))]
    private TimeSpan _timeRemaining;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RestDisplay))]
    private TimeSpan _restRemaining;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MedDisplay))]
    private TimeSpan _medRemaining;

    public string TimerDisplay => TimeRemaining.ToString(@"mm\:ss");
    public string RestDisplay  => RestRemaining.ToString(@"mm\:ss");
    public string MedDisplay   => MedRemaining.ToString(@"mm\:ss");

    // ── Overlays ─────────────────────────────────────────────────────────
    [ObservableProperty] private bool   _showRestOverlay;
    [ObservableProperty] private bool   _showWinnerOverlay;
    [ObservableProperty] private string _winnerText    = string.Empty;
    [ObservableProperty] private string _restRoundText = string.Empty;
    [ObservableProperty] private string _redStatsText  = string.Empty;
    [ObservableProperty] private string _blueStatsText = string.Empty;
    [ObservableProperty] private int    _redRestScore;
    [ObservableProperty] private int    _blueRestScore;

    // ── Comandos de teclado ───────────────────────────────────────────────
    [RelayCommand]
    public void StartTimer()
    {
        if (State == CombatState.Idle)
        {
            State = CombatState.Running;
            _roundTimer.Start();
        }
    }

    [RelayCommand]
    public void TogglePause()
    {
        if (State == CombatState.Idle)         { State = CombatState.Running; _roundTimer.Start(); }
        else if (State == CombatState.Running) { _roundTimer.Stop(); State = CombatState.Paused; }
        else if (State == CombatState.Paused)  { State = CombatState.Running; _roundTimer.Start(); }
    }

    [RelayCommand]
    public void ToggleMedical()
    {
        if (State == CombatState.Medical)
        {
            _medTimer.Stop(); MedRemaining = TimeSpan.Zero; State = CombatState.Paused;
        }
        else if (State == CombatState.Idle || State == CombatState.Running || State == CombatState.Paused)
        {
            _roundTimer.Stop(); MedRemaining = _medDuration; State = CombatState.Medical; _medTimer.Start();
        }
    }

    [RelayCommand] public void AddSecond()    => TimeRemaining = TimeRemaining.Add(TimeSpan.FromSeconds(1));
    [RelayCommand] public void RemoveSecond() => TimeRemaining = TimeRemaining > TimeSpan.FromSeconds(1)
                                                    ? TimeRemaining.Subtract(TimeSpan.FromSeconds(1)) : TimeSpan.Zero;

    // ── GAM-JEOM ──────────────────────────────────────────────────────────
    [RelayCommand] public void AddRedGamJeom()     { RedGamJeom++;  _redCurrent.GamJeoms++;  BlueScore++; FlashBlue("+1 GJ"); }
    [RelayCommand] public void RemoveRedGamJeom()  { if (RedGamJeom > 0) { RedGamJeom--; _redCurrent.GamJeoms--; if (BlueScore > 0) BlueScore--; } }
    [RelayCommand] public void AddBlueGamJeom()    { BlueGamJeom++; _blueCurrent.GamJeoms++; RedScore++;  FlashRed("+1 GJ"); }
    [RelayCommand] public void RemoveBlueGamJeom() { if (BlueGamJeom > 0) { BlueGamJeom--; _blueCurrent.GamJeoms--; if (RedScore > 0) RedScore--; } }

    // ── Puntos ROJO ───────────────────────────────────────────────────────
    [RelayCommand] public void AddRedPoint1()  { RedScore += 1; _redCurrent.FromPunches          += 1; FlashRed("+1"); }
    [RelayCommand] public void AddRedPoint2()  { RedScore += 2; _redCurrent.FromBodyKicks         += 2; FlashRed("+2"); }
    [RelayCommand] public void AddRedPoint3()  { RedScore += 3; _redCurrent.FromSpinningKicks     += 3; FlashRed("+3"); }
    [RelayCommand] public void AddRedPoint4()  { RedScore += 4; _redCurrent.FromHeadKicks         += 4; FlashRed("+4"); }
    [RelayCommand] public void AddRedPoint6()  { RedScore += 6; _redCurrent.FromSpinningHeadKicks += 6; FlashRed("+6"); }
    [RelayCommand] public void SubRedPoint1()  { if (RedScore >= 1) { RedScore -= 1; _redCurrent.Deductions += 1; } }
    [RelayCommand] public void SubRedPoint2()  { if (RedScore >= 2) { RedScore -= 2; _redCurrent.Deductions += 2; } }
    [RelayCommand] public void SubRedPoint3()  { if (RedScore >= 3) { RedScore -= 3; _redCurrent.Deductions += 3; } }
    [RelayCommand] public void SubRedPoint4()  { if (RedScore >= 4) { RedScore -= 4; _redCurrent.Deductions += 4; } }
    [RelayCommand] public void SubRedPoint6()  { if (RedScore >= 6) { RedScore -= 6; _redCurrent.Deductions += 6; } }

    // ── Puntos AZUL ───────────────────────────────────────────────────────
    [RelayCommand] public void AddBluePoint1() { BlueScore += 1; _blueCurrent.FromPunches          += 1; FlashBlue("+1"); }
    [RelayCommand] public void AddBluePoint2() { BlueScore += 2; _blueCurrent.FromBodyKicks         += 2; FlashBlue("+2"); }
    [RelayCommand] public void AddBluePoint3() { BlueScore += 3; _blueCurrent.FromSpinningKicks     += 3; FlashBlue("+3"); }
    [RelayCommand] public void AddBluePoint4() { BlueScore += 4; _blueCurrent.FromHeadKicks         += 4; FlashBlue("+4"); }
    [RelayCommand] public void AddBluePoint6() { BlueScore += 6; _blueCurrent.FromSpinningHeadKicks += 6; FlashBlue("+6"); }
    [RelayCommand] public void SubBluePoint1() { if (BlueScore >= 1) { BlueScore -= 1; _blueCurrent.Deductions += 1; } }
    [RelayCommand] public void SubBluePoint2() { if (BlueScore >= 2) { BlueScore -= 2; _blueCurrent.Deductions += 2; } }
    [RelayCommand] public void SubBluePoint3() { if (BlueScore >= 3) { BlueScore -= 3; _blueCurrent.Deductions += 3; } }
    [RelayCommand] public void SubBluePoint4() { if (BlueScore >= 4) { BlueScore -= 4; _blueCurrent.Deductions += 4; } }
    [RelayCommand] public void SubBluePoint6() { if (BlueScore >= 6) { BlueScore -= 6; _blueCurrent.Deductions += 6; } }

    [RelayCommand]
    public void GoHome()
    {
        _roundTimer.Stop(); _restTimer.Stop(); _medTimer.Stop(); _flashTimer.Stop();
        SaveSnapshot();
        _nav.NavigateHome();
    }

    private void SaveSnapshot()
    {
        if (_activeRecord == null) return;
        _activeRecord.ResumeRound                = CurrentRound;
        _activeRecord.ResumeRedScore             = RedScore;
        _activeRecord.ResumeBlueScore            = BlueScore;
        _activeRecord.ResumeRedGamJeom           = RedGamJeom;
        _activeRecord.ResumeBlueGamJeom          = BlueGamJeom;
        _activeRecord.ResumeTimeRemainingSeconds = (int)TimeRemaining.TotalSeconds;
        _activeRecord.RedFinalScore              = RedScore;
        _activeRecord.BlueFinalScore             = BlueScore;
        _activeRecord.RedGamJeomTotal            = RedGamJeom;
        _activeRecord.BlueGamJeomTotal           = BlueGamJeom;
        _activeRecord.RedRoundStats              = new List<RoundStats>(_redRoundStats);
        _activeRecord.BlueRoundStats             = new List<RoundStats>(_blueRoundStats);
        _history.Save(_activeRecord);
    }

    // ── Flash helpers ─────────────────────────────────────────────────────
    private void FlashRed(string text)
    {
        _flashTimer.Stop();
        RedFlashText     = text;
        RedFlashVisible  = true;
        BlueFlashVisible = false;
        _flashTimer.Start();
    }
    private void FlashBlue(string text)
    {
        _flashTimer.Stop();
        BlueFlashText    = text;
        BlueFlashVisible = true;
        RedFlashVisible  = false;
        _flashTimer.Start();
    }

    // ── Historial de puntos por ronda (para mostrar en panel de ronda) ───
    private void UpdateRoundHistoryDisplay()
    {
        var redLines  = new System.Text.StringBuilder();
        var blueLines = new System.Text.StringBuilder();
        for (int i = 0; i < _redRoundStats.Count; i++)
        {
            var r = _redRoundStats[i];
            var b = _blueRoundStats[i];
            redLines.AppendLine($"Round {r.Round}: {r.Total} pts");
            blueLines.AppendLine($"Round {b.Round}: {b.Total} pts");
        }
        RedRoundHistory  = redLines.ToString().TrimEnd();
        BlueRoundHistory = blueLines.ToString().TrimEnd();
    }

    // ── Timer lógica ─────────────────────────────────────────────────────
    private void OnRoundTick(object? s, EventArgs e)
    {
        if (TimeRemaining > TimeSpan.FromSeconds(1))
        {
            TimeRemaining = TimeRemaining.Subtract(TimeSpan.FromSeconds(1));
        }
        else
        {
            TimeRemaining = TimeSpan.Zero;
            _roundTimer.Stop();
            EndRound();
        }
    }

    private void OnRestTick(object? s, EventArgs e)
    {
        if (RestRemaining > TimeSpan.FromSeconds(1))
        {
            RestRemaining = RestRemaining.Subtract(TimeSpan.FromSeconds(1));
        }
        else
        {
            RestRemaining = TimeSpan.Zero;
            _restTimer.Stop();
            StartNextRound();
        }
    }

    private void OnMedTick(object? s, EventArgs e)
    {
        if (MedRemaining > TimeSpan.FromSeconds(1))
        {
            MedRemaining = MedRemaining.Subtract(TimeSpan.FromSeconds(1));
        }
        else
        {
            MedRemaining = TimeSpan.Zero;
            _medTimer.Stop();
            State = CombatState.Paused;
        }
    }

    private void EndRound()
    {
        _redCurrent.Round  = CurrentRound;
        _blueCurrent.Round = CurrentRound;
        _redRoundStats.Add(_redCurrent);
        _blueRoundStats.Add(_blueCurrent);
        UpdateRoundHistoryDisplay();

        RedRestScore  = RedScore;
        BlueRestScore = BlueScore;

        if (CurrentRound >= 3)
        {
            DetermineWinner();
        }
        else
        {
            RestRoundText = $"ROUND {CurrentRound} TERMINADO";
            RedStatsText  = BuildRoundStats(_redCurrent);
            BlueStatsText = BuildRoundStats(_blueCurrent);
            RestRemaining = _restDuration;
            State = CombatState.Rest;
            ShowRestOverlay = true;
            _restTimer.Start();
        }
    }

    private void StartNextRound()
    {
        ShowRestOverlay = false;
        CurrentRound++;
        TimeRemaining = _roundDuration;
        _redCurrent   = new RoundStats { Round = CurrentRound };
        _blueCurrent  = new RoundStats { Round = CurrentRound };
        State = CombatState.Idle;
    }

    private static string BuildRoundStats(RoundStats s)
    {
        var sb = new System.Text.StringBuilder();
        if (s.FromPunches             > 0) sb.AppendLine($"Puño (+1):            {s.FromPunches} pts");
        if (s.FromBodyKicks           > 0) sb.AppendLine($"Patada cuerpo (+2):   {s.FromBodyKicks} pts");
        if (s.FromSpinningKicks       > 0) sb.AppendLine($"Giro cuerpo (+3):     {s.FromSpinningKicks} pts");
        if (s.FromHeadKicks           > 0) sb.AppendLine($"Patada cabeza (+4):   {s.FromHeadKicks} pts");
        if (s.FromSpinningHeadKicks   > 0) sb.AppendLine($"Giro cabeza (+6):     {s.FromSpinningHeadKicks} pts");
        if (s.GamJeoms                > 0) sb.AppendLine($"Gam-Jeoms:            {s.GamJeoms}");
        if (s.Deductions              > 0) sb.AppendLine($"Deducciones:          -{s.Deductions} pts");
        sb.AppendLine($"──────────────────────");
        sb.Append($"TOTAL:                {s.Total} pts");
        return sb.ToString();
    }

    private void DetermineWinner()
    {
        int redTotal  = _redRoundStats.Sum(r => r.Total);
        int blueTotal = _blueRoundStats.Sum(r => r.Total);

        string winner = redTotal > blueTotal ? RedName
                      : blueTotal > redTotal ? BlueName
                      : "EMPATE";

        var totalRed  = AggregateFull(_redRoundStats,  RedGamJeom);
        var totalBlue = AggregateFull(_blueRoundStats, BlueGamJeom);

        WinnerText    = winner == "EMPATE" ? "⚖  EMPATE  ⚖" : $"🏆  GANADOR:  {winner}";
        RedStatsText  = BuildFullStats(RedName,  totalRed,  redTotal);
        BlueStatsText = BuildFullStats(BlueName, totalBlue, blueTotal);
        State = CombatState.GameOver;
        ShowWinnerOverlay = true;

        if (_activeRecord != null)
        {
            _activeRecord.IsCompleted    = true;
            _activeRecord.EndedAt        = DateTime.Now;
            _activeRecord.WinnerName     = winner;
            _activeRecord.RedFinalScore  = redTotal;
            _activeRecord.BlueFinalScore = blueTotal;
            _activeRecord.RedGamJeomTotal   = RedGamJeom;
            _activeRecord.BlueGamJeomTotal  = BlueGamJeom;
            _activeRecord.RedRoundStats  = new List<RoundStats>(_redRoundStats);
            _activeRecord.BlueRoundStats = new List<RoundStats>(_blueRoundStats);
            _history.Save(_activeRecord);
        }
    }

    private static (int p1, int p2, int p3, int p4, int p6, int gj, int ded) AggregateFull(List<RoundStats> list, int gamjeoms)
        => (list.Sum(r => r.FromPunches),
            list.Sum(r => r.FromBodyKicks),
            list.Sum(r => r.FromSpinningKicks),
            list.Sum(r => r.FromHeadKicks),
            list.Sum(r => r.FromSpinningHeadKicks),
            gamjeoms,
            list.Sum(r => r.Deductions));

    private static string BuildFullStats(string name,
        (int p1, int p2, int p3, int p4, int p6, int gj, int ded) s,
        int total)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"Puño (+1):            {s.p1} pts");
        sb.AppendLine($"Patada cuerpo (+2):   {s.p2} pts");
        sb.AppendLine($"Giro cuerpo (+3):     {s.p3} pts");
        sb.AppendLine($"Patada cabeza (+4):   {s.p4} pts");
        sb.AppendLine($"Giro cabeza (+6):     {s.p6} pts");
        sb.AppendLine($"Gam-Jeoms:            {s.gj}");
        sb.AppendLine($"Deducciones:          -{s.ded} pts");
        sb.AppendLine($"──────────────────────────");
        sb.Append($"TOTAL:                {total} pts");
        return sb.ToString();
    }
}
