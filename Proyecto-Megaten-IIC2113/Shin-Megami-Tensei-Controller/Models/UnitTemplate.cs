namespace Shin_Megami_Tensei.Models;

public class UnitTemplate
{
    public string Name       { get; init; } = "";
    public Stats  Stats      { get; init; } = new();
    public Affinity Affinity { get; init; } = new();
}