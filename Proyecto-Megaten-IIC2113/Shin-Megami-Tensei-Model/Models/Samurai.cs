namespace Shin_Megami_Tensei_Model.Models;

public class Samurai : Unit
{
    public Samurai() { }

    public Samurai(string name, Stats stats, Affinity affinity, IEnumerable<string>? chosenSkills = null)
        : base(name, stats, affinity, chosenSkills) { }

    public Samurai(UnitTemplate template, IEnumerable<string>? chosenSkills = null)
        : this(template.Name, template.Stats, template.Affinity, chosenSkills) { }
}

