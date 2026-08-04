using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FNSystem.Models;
using FNSystem.Services;

namespace FNSystem.ViewModels;

public partial class HistoryDetailViewModel : ObservableObject
{
    private readonly INavigationService _nav;
    private readonly IHistoryService    _history;

    [ObservableProperty] private CombatRecord? _record;
    [ObservableProperty] private string _redRound1 = "0";
    [ObservableProperty] private string _redRound2 = "0";
    [ObservableProperty] private string _redRound3 = "0";
    [ObservableProperty] private string _blueRound1 = "0";
    [ObservableProperty] private string _blueRound2 = "0";
    [ObservableProperty] private string _blueRound3 = "0";
    [ObservableProperty] private double _redBar1 = 0;
    [ObservableProperty] private double _redBar2 = 0;
    [ObservableProperty] private double _redBar3 = 0;
    [ObservableProperty] private double _blueBar1 = 0;
    [ObservableProperty] private double _blueBar2 = 0;
    [ObservableProperty] private double _blueBar3 = 0;
    [ObservableProperty] private string _dateText   = string.Empty;
    [ObservableProperty] private string _winnerText = string.Empty;
    [ObservableProperty] private bool   _canResume;
    [ObservableProperty] private string _redStatsText  = string.Empty;
    [ObservableProperty] private string _blueStatsText = string.Empty;

    public HistoryDetailViewModel(INavigationService nav, IHistoryService history)
    {
        _nav     = nav;
        _history = history;
    }

    public void Load(CombatRecord record)
    {
        Record     = record;
        DateText   = record.StartedAt.ToString("dd/MM/yyyy  HH:mm");
        WinnerText = record.IsCompleted
            ? $"Ganador: {record.WinnerName}"
            : "Combate incompleto";
        CanResume = !record.IsCompleted;

        // Puntos por round
        int[] red  = new int[3];
        int[] blue = new int[3];
        for (int i = 0; i < record.RedRoundStats.Count && i < 3; i++)
            red[i] = record.RedRoundStats[i].Total;
        for (int i = 0; i < record.BlueRoundStats.Count && i < 3; i++)
            blue[i] = record.BlueRoundStats[i].Total;

        RedRound1 = red[0].ToString();
        RedRound2 = red[1].ToString();
        RedRound3 = red[2].ToString();
        BlueRound1 = blue[0].ToString();
        BlueRound2 = blue[1].ToString();
        BlueRound3 = blue[2].ToString();

        // Alturas de barras (max = 120px)
        int maxVal = Math.Max(1, new[] { red[0], red[1], red[2], blue[0], blue[1], blue[2] }.Max());
        RedBar1  = red[0]  * 120.0 / maxVal;
        RedBar2  = red[1]  * 120.0 / maxVal;
        RedBar3  = red[2]  * 120.0 / maxVal;
        BlueBar1 = blue[0] * 120.0 / maxVal;
        BlueBar2 = blue[1] * 120.0 / maxVal;
        BlueBar3 = blue[2] * 120.0 / maxVal;

        // Estadísticas texto
        RedStatsText  = BuildStats(record.RedRoundStats,  record.RedGamJeomTotal,  record.RedFinalScore);
        BlueStatsText = BuildStats(record.BlueRoundStats, record.BlueGamJeomTotal, record.BlueFinalScore);
    }

    private static string BuildStats(List<RoundStats> rounds, int gamjeoms, int finalScore)
    {
        int p1 = rounds.Sum(r => r.FromPunches);
        int p2 = rounds.Sum(r => r.FromBodyKicks);
        int p3 = rounds.Sum(r => r.FromSpinningKicks);
        int p4 = rounds.Sum(r => r.FromHeadKicks);
        int p6 = rounds.Sum(r => r.FromSpinningHeadKicks);
        int ded = rounds.Sum(r => r.Deductions);
        var sb = new System.Text.StringBuilder();
        if (p1  > 0) sb.AppendLine($"Puño (+1):            {p1} pts");
        if (p2  > 0) sb.AppendLine($"Patada cuerpo (+2):   {p2} pts");
        if (p3  > 0) sb.AppendLine($"Giro cuerpo (+3):     {p3} pts");
        if (p4  > 0) sb.AppendLine($"Patada cabeza (+4):   {p4} pts");
        if (p6  > 0) sb.AppendLine($"Giro cabeza (+6):     {p6} pts");
        if (gamjeoms > 0) sb.AppendLine($"Gam-Jeoms:            {gamjeoms}");
        if (ded > 0) sb.AppendLine($"Deducciones:          -{ded} pts");
        sb.AppendLine("──────────────────────────");
        sb.Append($"TOTAL:                {finalScore} pts");
        return sb.ToString();
    }

    [RelayCommand]
    public void Resume()
    {
        if (Record != null)
            _nav.NavigateCombatResume(Record);
    }

    [RelayCommand]
    public void Delete()
    {
        if (Record != null)
        {
            _history.Delete(Record.Id);
            _nav.NavigateConfig();
        }
    }

    [RelayCommand]
    public void GoBack() => _nav.NavigateConfig();
}
