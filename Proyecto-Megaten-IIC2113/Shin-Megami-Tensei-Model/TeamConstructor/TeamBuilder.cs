namespace Shin_Megami_Tensei.TeamConstructor;

using Shin_Megami_Tensei_Model.Models;

public class TeamBuilder
{
    private const string DataFolder = "data";
    private const string SamuraiFile = "samurai.json";
    private const string MonsterFile = "monsters.json";
    private const string Team1Tag = "J1";
    private const string Team2Tag = "J2";

    public static (Dictionary<string, List<string>> team1Dictonary, Dictionary<string, List<string>> team2Dictonary) 
        ParseTeamsToDictionaries(string path)
    {
        var (_team1RawLines, _team2RawLines) = TeamParser.ParseTeamsFile(path);
        
        var team1Dictonary = TeamParser.FillTeamContentDictionaryFromRawLines(_team1RawLines);
        var team2Dictonary = TeamParser.FillTeamContentDictionaryFromRawLines(_team2RawLines);
        
        return (team1Dictonary, team2Dictonary);
    }
    
    public static bool HasValidDictionaries(Dictionary<string, List<string>> team1Dictonary,
        Dictionary<string, List<string>> team2Dictonary)
    {
        var validatedTeam1Dictonary = TeamValidator.IsValid(team1Dictonary);
        var validatedTeam2Dictonary = TeamValidator.IsValid(team2Dictonary);
        if (!validatedTeam1Dictonary || !validatedTeam2Dictonary) { return false; }
        return true;
    }

    public static UnitRepository BuildUnitRepositoryFromPath(string dataFolder, string nameFile)
    {
        var jsonPath = Path.Combine(dataFolder, nameFile);
        return UnitRepository.LoadFromJson(jsonPath);
    }

    public static (Team? team1, Team? team2) BuildTeamsFromRepositories(Dictionary<string, List<string>> team1Dictonary,
        Dictionary<string, List<string>> team2Dictonary)
    {
        var samuraiRepository = BuildUnitRepositoryFromPath(DataFolder, SamuraiFile);
        var monsterRepository = BuildUnitRepositoryFromPath(DataFolder, MonsterFile);
        
        var team1 = FillTeam(team1Dictonary, samuraiRepository, monsterRepository);
        var team2 = FillTeam(team2Dictonary, samuraiRepository, monsterRepository);
        
        team1.TeamTag = Team1Tag;
        team2.TeamTag = Team2Tag;
        
        return (team1, team2);
    }

    private static Team? FillTeam(Dictionary<string, List<string>> dict, UnitRepository samuraiRepository, UnitRepository monsterRepository)
    {
        var team = FillTeamWithDictonary(dict);
        FillTeamSamurai(team, samuraiRepository);
        FillTeamMonsters(team, dict, monsterRepository);
        return team;
    }
    
    private static Team FillTeamWithDictonary(Dictionary<string, List<string>> dict)
    {
        var samuraiName = dict["samurai"].First();

        var team = new Team { SamuraiName = samuraiName, SamuraiCounter = dict["samurai"].Count, IsDefeated = false};

        team.SamuraiSkills.AddRange(dict["skills"]);
        return team;
    }
    
    private static void FillTeamSamurai(Team team, UnitRepository samuraiRepository)
    {
        var samTemplate = samuraiRepository.HasTemplate(team.SamuraiName);
        var samurai = new Samurai(samTemplate, team.SamuraiSkills);
        team.SetSamurai(samurai);
    }
    
    private static void FillTeamMonsters(Team team, Dictionary<string, List<string>> dict, UnitRepository monsterRepository)
    {
        foreach (var unit in dict["units"])
        {
            if (string.IsNullOrWhiteSpace(unit)) continue;

            if (unit.Equals(team.SamuraiName, StringComparison.OrdinalIgnoreCase)) continue;

            var template = monsterRepository.HasTemplate(unit);
            if (template != null)
            {
                team.Units.Add(new Monster(template));
            }
        }
    }
}