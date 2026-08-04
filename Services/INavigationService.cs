using CommunityToolkit.Mvvm.ComponentModel;
using FNSystem.Models;

namespace FNSystem.Services;

public interface INavigationService
{
    ObservableObject? CurrentPage { get; }
    void Initialize();
    void NavigateHome();
    void NavigateSettings();
    void NavigateConfig();
    void NavigateCombat();
    void NavigateCombatResume(CombatRecord record);
    void NavigateHistoryDetail(CombatRecord record);
}
