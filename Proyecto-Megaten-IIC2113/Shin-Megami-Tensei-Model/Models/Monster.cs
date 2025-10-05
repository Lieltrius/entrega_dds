namespace Shin_Megami_Tensei_Model.Models;

public class Monster : Unit
{
    public Monster() { }

    public Monster(string name, Stats stats, Affinity affinity, IEnumerable<string>? chosenSkills = null)
        : base(name, stats, affinity, chosenSkills) { }

    public Monster(UnitTemplate template, IEnumerable<string>? chosenSkills = null)
        : this(template.Name, template.Stats, template.Affinity, chosenSkills) { }
}