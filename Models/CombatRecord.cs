namespace FNSystem.Models;

public class CombatRecord
{
    public Guid     Id           { get; set; } = Guid.NewGuid();
    public DateTime StartedAt    { get; set; } = DateTime.Now;
    public DateTime? EndedAt     { get; set; }
    public string   RedName      { get; set; } = "HONG";
    public string   BlueName     { get; set; } = "CHONG";
    public string   WinnerName   { get; set; } = string.Empty;
    public bool     IsCompleted  { get; set; }

    public int RedFinalScore     { get; set; }
    public int BlueFinalScore    { get; set; }
    public int RedGamJeomTotal   { get; set; }
    public int BlueGamJeomTotal  { get; set; }

    // Snapshot para reanudar (solo relevante cuando IsCompleted = false)
    public int ResumeRound               { get; set; } = 1;
    public int ResumeRedScore            { get; set; }
    public int ResumeBlueScore           { get; set; }
    public int ResumeRedGamJeom          { get; set; }
    public int ResumeBlueGamJeom         { get; set; }
    public int ResumeTimeRemainingSeconds { get; set; }

    public List<RoundStats> RedRoundStats  { get; set; } = new();
    public List<RoundStats> BlueRoundStats { get; set; } = new();
}
