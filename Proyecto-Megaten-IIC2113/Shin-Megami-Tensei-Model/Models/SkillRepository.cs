using System.Text.Json;

namespace Shin_Megami_Tensei_Model.Models;

public sealed class SkillRepository
{
    private readonly Dictionary<string, SkillTemplate> _byName;

    private SkillRepository(IEnumerable<SkillTemplate> items)
    {
        _byName = new Dictionary<string, SkillTemplate>(StringComparer.OrdinalIgnoreCase);
        foreach (var it in items)
        {
            if (!string.IsNullOrWhiteSpace(it.Name))
                _byName[it.Name] = it;
        }
    }

    public static SkillRepository LoadFromJson(string path)
    {
        var json = File.ReadAllText(path);
        var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var list = JsonSerializer.Deserialize<List<SkillTemplate>>(json, opts) ?? new();
        return new SkillRepository(list);
    }

    public SkillTemplate HasTemplate(string name)
        => _byName.GetValueOrDefault(name);
}