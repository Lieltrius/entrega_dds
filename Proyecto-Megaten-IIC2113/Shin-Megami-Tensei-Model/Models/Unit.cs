namespace Shin_Megami_Tensei_Model.Models;
public class Unit
{
    public string Name { get; set; } = "";
    public Stats Stats { get; set; } = new();
    public Affinity Affinity { get; set; } = new();
    
    public List<string> Skills { get; set; } = new();

    // Estado en combate
    public int CurrentHP { get; private set; }
    public int CurrentMP { get; private set; }

    public bool IsAlive => CurrentHP > 0;

    public bool DoesPlayed { get; private set; }
    
    private const double DamageScale = 0.0114;
    private const int MeleeBase = 54;
    private const int GunBase = 80;
    public int LastAttackDamageAmount {get; private set;}
    
    public void MarkPlayed()      => DoesPlayed = true;
    public void ResetForNewRound() { DoesPlayed = false; }

    public Unit() { }

    public Unit(string name, Stats stats, Affinity affinity, IEnumerable<string>? chosenSkills = null)
    {
        Name = name;
        Stats = stats;
        Affinity = affinity;

        CurrentHP = stats.HP;
        CurrentMP = stats.MP;
        DoesPlayed = false;
        LastAttackDamageAmount = 0;

        if (chosenSkills != null) Skills.AddRange(chosenSkills);
    }
    
    public Unit(string name, Stats stats, Affinity affinity)
        : this(name, stats, affinity, null) {}

    public void TakeDamage(int dmg)
    {
        CurrentHP = Math.Max(0, CurrentHP - Math.Max(0, dmg));
    }

    public virtual int ComputeMeleeDamageAgainst(Unit target)
    {
        return Math.Max(1, (int)Math.Floor(Stats.Str * MeleeBase * DamageScale));
    }

    public virtual int ComputeGunDamageAgainst(Unit target)
    {
        return Math.Max(1, (int)Math.Floor(Stats.Skl * GunBase * DamageScale));
    }
    
    public void RecordAttackDamage(int amount)
    {
        LastAttackDamageAmount = amount;
    }
}
