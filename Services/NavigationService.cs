using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FNSystem.Models;
using FNSystem.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace FNSystem.Services;

public partial class NavigationService : ObservableObject, INavigationService
{
    private readonly IServiceProvider _services;

    [ObservableProperty]
    private ObservableObject? _currentPage;

    private HomeViewModel?          _home;
    private SettingsViewModel?      _settings;
    private ConfigViewModel?        _config;
    private CombatViewModel?        _combat;
    private HistoryDetailViewModel? _historyDetail;

    public NavigationService(IServiceProvider services)
    {
        _services = services;
    }

    public void Initialize() => CurrentPage = Home;

    private HomeViewModel          Home          => _home          ??= _services.GetRequiredService<HomeViewModel>();
    private SettingsViewModel      Settings      => _settings      ??= _services.GetRequiredService<SettingsViewModel>();
    private ConfigViewModel        Config        => _config        ??= _services.GetRequiredService<ConfigViewModel>();
    private CombatViewModel        Combat        => _combat        ??= _services.GetRequiredService<CombatViewModel>();
    private HistoryDetailViewModel HistoryDetail => _historyDetail ??= _services.GetRequiredService<HistoryDetailViewModel>();

    [RelayCommand] public void NavigateHome()     => CurrentPage = Home;
    [RelayCommand] public void NavigateSettings() => CurrentPage = Settings;

    [RelayCommand]
    public void NavigateConfig()
    {
        Config.Refresh();
        CurrentPage = Config;
    }

    [RelayCommand]
    public void NavigateCombat()
    {
        Combat.Initialize();
        CurrentPage = Combat;
    }

    public void NavigateCombatResume(CombatRecord record)
    {
        Combat.InitializeResume(record);
        CurrentPage = Combat;
    }

    public void NavigateHistoryDetail(CombatRecord record)
    {
        HistoryDetail.Load(record);
        CurrentPage = HistoryDetail;
    }
}
