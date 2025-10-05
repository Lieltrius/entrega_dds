using System.Text.Json;

namespace Shin_Megami_Tensei_Model.Models;

public sealed class UnitRepository
{
    private readonly Dictionary<string, UnitTemplate> _byName;

    private UnitRepository(IEnumerable<UnitTemplate> items)
    {
        _byName = new Dictionary<string, UnitTemplate>(StringComparer.OrdinalIgnoreCase);
        foreach (var it in items) { _byName[it.Name] = it; }
    }

    public static UnitRepository LoadFromJson(string path)
    {
        var json = File.ReadAllText(path);
        var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var list = JsonSerializer.Deserialize<List<UnitTemplate>>(json, opts) ?? new();
        return new UnitRepository(list);
    }

    public UnitTemplate HasTemplate(string name)
        => _byName.GetValueOrDefault(name);

}