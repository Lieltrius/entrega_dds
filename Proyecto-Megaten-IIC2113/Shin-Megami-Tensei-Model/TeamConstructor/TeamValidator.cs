namespace Shin_Megami_Tensei.TeamConstructor;

using Shin_Megami_Tensei_Model.Models;

using System.Linq;

public class TeamValidator
{
    private const int UnitsCounter = 8;
    private const int SamuraiCounter = 1;
    
    public static bool IsValid(Dictionary<string, List<string>> teamDict)
    {
        if (teamDict["samurai"].Count != SamuraiCounter) return false;
        
        if (teamDict["units"].Count > UnitsCounter) return false;
        
        if (teamDict["skills"].Count > UnitsCounter) return false;

        if (teamDict["units"].Count != teamDict["units"].Distinct().Count()) return false;
        
        if (teamDict["skills"].Count != teamDict["skills"].Distinct().Count()) return false;
        
        return true;
    }
}