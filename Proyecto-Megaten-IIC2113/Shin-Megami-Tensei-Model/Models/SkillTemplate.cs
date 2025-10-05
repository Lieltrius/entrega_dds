namespace Shin_Megami_Tensei_Model.Models;

public sealed class SkillTemplate
{
    public string Name   { get; init; } = "";
    public string Type   { get; init; } = ""; 
    public int    Cost   { get; init; }
    public int    Power  { get; init; }
    public string Target { get; init; } = "";
    public string Hits   { get; init; } = "";
    public string Effect { get; init; } = "";
}