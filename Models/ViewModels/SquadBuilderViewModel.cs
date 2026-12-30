using Fo4SquadBuilder.Models;

namespace Fo4SquadBuilder.Models.ViewModels;

public class SquadBuilderViewModel
{
    public Team Team { get; set; } = new();
    public List<SquadSlotItem> Starters { get; set; } = new();
    public List<SquadSlotItem> Substitutes { get; set; } = new();

    public int TotalSalary { get; set; }
    public double AvgOVR { get; set; }
    public double AvgPAC { get; set; }
    public double AvgSHO { get; set; }
    public double AvgPAS { get; set; }
    public double AvgDRI { get; set; }
    public double AvgDEF { get; set; }
    public double AvgPHY { get; set; }

    public bool IsOverSalary => TotalSalary > Team.MaxSalary;

    public static int GetEnhancementBonus(int level) => level switch
    {
        1 => 0,
        2 => 1,
        3 => 2,
        4 => 4,
        5 => 6,
        6 => 8,
        7 => 11,
        8 => 14,
        _ => 0
    };
}

public class SquadSlotItem
{
    public TeamPlayer Link { get; set; } = new();
    public Player Player { get; set; } = new();
    public Position AssignedPosition { get; set; } = new();
    public int Bonus { get; set; }
    public int EffectiveOVR => Player.OVR + Bonus;
    public int EffectivePAC => Player.PAC + Bonus;
    public int EffectiveSHO => Player.SHO + Bonus;
    public int EffectivePAS => Player.PAS + Bonus;
    public int EffectiveDRI => Player.DRI + Bonus;
    public int EffectiveDEF => Player.DEF + Bonus;
    public int EffectivePHY => Player.PHY + Bonus;
}

public class TeamSummaryViewModel
{
    public Team Team { get; set; } = new();
    public int StarterCount { get; set; }
    public int SubCount { get; set; }
    public int TotalSalary { get; set; }
    public double AvgOVR { get; set; }
}
