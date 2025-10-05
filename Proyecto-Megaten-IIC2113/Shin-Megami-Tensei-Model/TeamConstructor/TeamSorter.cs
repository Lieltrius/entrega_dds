using Shin_Megami_Tensei_Model.Models;

namespace Shin_Megami_Tensei.TeamConstructor
{
    public static class TeamSorter
    {
        public static List<Unit> GetSortedVanguard(IEnumerable<Unit?> vanguardUnits)
        {
            return vanguardUnits
                .Where(unit => unit is not null)
                .Select(unit => unit!)
                .OrderByDescending(unit => unit.Stats?.Spd ?? 0)
                .ToList();
        }
    }
}