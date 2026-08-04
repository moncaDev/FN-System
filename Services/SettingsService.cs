using FNSystem.Models;

namespace FNSystem.Services;

public class SettingsService : ISettingsService
{
    public MatchSettings Load() => new MatchSettings();

    public void Save(MatchSettings settings) { }
}
