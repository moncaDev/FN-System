using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FNSystem.Models;
using FNSystem.Services;
using System.Collections.ObjectModel;

namespace FNSystem.ViewModels;

public partial class ConfigViewModel : ObservableObject
{
    private readonly INavigationService _nav;
    private readonly IHistoryService    _history;

    [ObservableProperty] private bool _useWirelessControls = true;
    [ObservableProperty] private bool _useChestSensors     = false;
    [ObservableProperty] private ObservableCollection<CombatRecord> _records = new();

    public ConfigViewModel(INavigationService nav, IHistoryService history)
    {
        _nav     = nav;
        _history = history;
    }

    public void Refresh()
    {
        _history.Reload();
        Records = new ObservableCollection<CombatRecord>(_history.GetAll());
    }

    [RelayCommand]
    public void OpenDetail(CombatRecord record)
    {
        _nav.NavigateHistoryDetail(record);
    }
}
