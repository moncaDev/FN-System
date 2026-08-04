namespace FNSystem.Models;

public class MatchSettings
{
    public int RoundDurationSeconds { get; set; } = 30;
    public int RestSeconds { get; set; } = 20;
    public int MedicalTimeSeconds { get; set; } = 30;
    public int JudgeMatchSeconds { get; set; } = 3;
    public bool WinnerByDifference { get; set; } = true;
    public bool PenaltyForGamJeoms { get; set; } = true;
    public bool SingleControl { get; set; } = false;
}
