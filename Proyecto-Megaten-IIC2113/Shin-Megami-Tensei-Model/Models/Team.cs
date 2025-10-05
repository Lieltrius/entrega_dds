namespace Shin_Megami_Tensei_Model.Models;

public class Team
{
    public bool IsDefeated { get; set; }
    public string SamuraiName { get; set; } = "";

    public int SamuraiCounter = 0;

    public string TeamTag { get; set; } = "";
    public List<string> SamuraiSkills { get; } = new();
    public List<Unit> Units { get; } = new();
    public Samurai? Samurai { get; private set; }
    public Unit? AttackingUnit { get; set; }
    
    public int NumberFullTurns { get; set; }
    public int NumberBlinkingTurns { get; set; }
    

    public void SetSamurai(Samurai samurai) => this.Samurai = samurai;
    
    private const int VanguardSize = 4;
    public List<Unit?> GetUnitsVanguard()
    {
        var arrayUnitsVanguard = new List<Unit?>(new Unit?[VanguardSize]);

        arrayUnitsVanguard[0] = Samurai;

        for (int i = 0; i < Units.Count && i < 3; i++) { arrayUnitsVanguard[i + 1] = Units[i]; }

        return arrayUnitsVanguard;
    }
}