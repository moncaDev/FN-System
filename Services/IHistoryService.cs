using FNSystem.Models;

namespace FNSystem.Services;

public interface IHistoryService
{
    IReadOnlyList<CombatRecord> GetAll();
    CombatRecord? GetById(Guid id);
    void Save(CombatRecord record);
    void Delete(Guid id);
    void Reload();
}
