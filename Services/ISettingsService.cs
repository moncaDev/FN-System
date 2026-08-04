using FNSystem.Models;

namespace FNSystem.Services;

public interface ISettingsService
{
    MatchSettings Load();
    void Save(MatchSettings settings);
}
