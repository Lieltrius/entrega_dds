namespace Shin_Megami_Tensei.TeamConstructor;

public static class TeamParser
{
    private const string SamuraiHeader = "[Samurai]";
    
    public static (List<string> _player1Team, List<string> _player2Team) ParseTeamsFile(string path)
    {
        var player1Team = new List<string>();
        var player2Team  = new List<string>();

        const string p1 = "Player 1 Team";
        const string p2 = "Player 2 Team";

        List<string>? current = null;

        foreach (var raw in File.ReadLines(path))
        {
            var line = raw.Trim();
            if (line.Length == 0) continue;

            if (line.Equals(p1)) { current = player1Team; continue; }
            if (line.Equals(p2)) { current = player2Team; continue; }

            current.Add(line);
        }
        return (player1Team, player2Team);
    }

    private static Dictionary<string, List<string>> BuildTeamContentDictionary()
    {
        var dict = new Dictionary<string, List<string>>
        {
            ["samurai"] = new List<string>(),
            ["skills"]  = new List<string>(),
            ["units"]   = new List<string>()
        };
        return dict;
    }

    public static Dictionary<string, List<string>> FillTeamContentDictionaryFromRawLines(IEnumerable<string> teamLines)
    {
        var dict = BuildTeamContentDictionary();

        foreach (var raw in teamLines)
        {
            var line = raw?.Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            if (HasLineSamuraiHeader(line))
            {
                var (name, skillsString) = SeparateSamuraiLine(line);
                if (!string.IsNullOrWhiteSpace(name)) { dict["samurai"].Add(name); }
                if (!string.IsNullOrWhiteSpace(skillsString))
                {
                    var skills = BuildSkillsListFromString(skillsString);
                    foreach (var skill in skills) { if (!string.IsNullOrWhiteSpace(skill)) { dict["skills"].Add(skill); } }
                }
            }
            dict["units"].Add(line);
        }
        return dict;
    }

    private static bool HasLineSamuraiHeader(string? line)
    {
        var body = line.Trim();
        if (!body.StartsWith(SamuraiHeader, StringComparison.OrdinalIgnoreCase)) { return false; }
        return true;
    }

    private static (string name, string? skills) SeparateSamuraiLine(string line)
    {
        var name = string.Empty;
        var skills = string.Empty;
        
        var body = line.Trim();
        body = body.Substring(SamuraiHeader.Length).Trim();
        var open = body.IndexOf('(');
        if (open == -1)
        {
            name = body.Trim();
            return (name, skills);
        }
        var close = body.IndexOf(')', open + 1);
        if (close == -1) { close = body.Length - 1; }
        
        name = body[..open].Trim();
        skills = body[(open + 1)..close];
        return (name, skills);
    }

    private static List<string> BuildSkillsListFromString(string skillsString)
    {
        var skills = new List<string>();
        foreach (var skill in skillsString.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            skills.Add(skill);
        return skills;
    }
}