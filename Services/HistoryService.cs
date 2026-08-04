using FNSystem.Models;
using System.IO;
using System.Text.Json;

namespace FNSystem.Services;

public class HistoryService : IHistoryService
{
    private static readonly string _folder =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FNSystem");
    private static readonly string _file = Path.Combine(_folder, "history.json");

    private static readonly JsonSerializerOptions _opts = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private List<CombatRecord> _records = new();

    public HistoryService()
    {
        Directory.CreateDirectory(_folder);
        Load();
    }

    public IReadOnlyList<CombatRecord> GetAll()   => _records.OrderByDescending(r => r.StartedAt).ToList();
    public CombatRecord? GetById(Guid id)         => _records.FirstOrDefault(r => r.Id == id);

    public void Save(CombatRecord record)
    {
        var idx = _records.FindIndex(r => r.Id == record.Id);
        if (idx >= 0) _records[idx] = record;
        else          _records.Add(record);
        Persist();
    }

    public void Delete(Guid id)
    {
        _records.RemoveAll(r => r.Id == id);
        Persist();
    }

    public void Reload() => Load();

    private void Load()
    {
        if (!File.Exists(_file)) { _records = new(); return; }
        try
        {
            var json = File.ReadAllText(_file);
            _records = JsonSerializer.Deserialize<List<CombatRecord>>(json, _opts) ?? new();
        }
        catch { _records = new(); }
    }

    private void Persist()
    {
        var json = JsonSerializer.Serialize(_records, _opts);
        File.WriteAllText(_file, json);
    }
}
