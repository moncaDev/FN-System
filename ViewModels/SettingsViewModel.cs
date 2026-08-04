using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FNSystem.Services;

namespace FNSystem.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly INavigationService _nav;

    public SettingsViewModel(INavigationService nav)
    {
        _nav = nav;
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RoundDurationDisplay))]
    private double _roundDuration = 0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RestDisplay))]
    private double _rest = 0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MedicalTimeDisplay))]
    private double _medicalTime = 0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(JudgeMatchDisplay))]
    private double _judgeMatch = 0;

    [ObservableProperty] private bool _winnerByDifference = false;
    [ObservableProperty] private bool _penaltyForGamJeoms = false;
    [ObservableProperty] private bool _singleControl      = false;

    [ObservableProperty] private string _blueCompetitorName = string.Empty;
    [ObservableProperty] private string _redCompetitorName  = string.Empty;

    public string RoundDurationDisplay => FormatSeconds(RoundDuration);
    public string RestDisplay          => FormatSeconds(Rest);
    public string MedicalTimeDisplay   => FormatSeconds(MedicalTime);
    public string JudgeMatchDisplay    => FormatSeconds(JudgeMatch);

    private static string FormatSeconds(double seconds)
        => TimeSpan.FromSeconds(seconds).ToString(@"m\:ss");

    [RelayCommand]
    private void Continue() => _nav.NavigateCombat();
}
