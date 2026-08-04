namespace FNSystem.Models;

public class RoundStats
{
    public int Round { get; set; }
    public int FromPunches { get; set; }
    public int FromBodyKicks { get; set; }
    public int FromHeadKicks { get; set; }
    public int FromSpinningKicks { get; set; }
    public int FromSpinningHeadKicks { get; set; }
    public int GamJeoms { get; set; }
    public int Deductions { get; set; }
    public int Total => FromPunches + FromBodyKicks + FromHeadKicks + FromSpinningKicks + FromSpinningHeadKicks - Deductions;
}
