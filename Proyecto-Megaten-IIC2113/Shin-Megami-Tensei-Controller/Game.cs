using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei_View.ConsoleLib;
using Shin_Megami_Tensei.Models;
using Shin_Megami_Tensei.TeamConstructor;
using Shin_Megami_Tensei.Actions;
using Shin_Megami_Tensei_Model;

namespace Shin_Megami_Tensei;

public class Game
{
    private View _view;
    private readonly ResponseHelper _responseHelper;

    private readonly string _teamsFolder;
    
    private List<string> _teamFiles = new();
    private int _selectedIndexTeam = -1;
    private string? _selectedFilePathTeam;
    
    private UnitRepository _samRepo = null!;

    public int selectedIndexAction = -1;
    public int selectedIndexObective = -1;
    public int damage = -1;
    public int numberTurnsStartingRound = 0;
    
    public Game(View view, string teamsFolder)
    {
        _view = view;
        _teamsFolder = teamsFolder;
        _responseHelper = new ResponseHelper(view);
    }
    
    private List<Unit?> _team1Vanguard = new();
    private List<Unit?> _team2Vanguard = new();

    private void UpdateTeamFiles()
    {
        _teamFiles = Directory.GetFiles(_teamsFolder, "*.txt")
            .OrderBy(p => Path.GetFileName(p))
            .ToList();
    }
    
    public void ShowTeamFiles()
    {
        _responseHelper.PrintTeamFileOptions(_teamFiles);
    }

    public Response GetResponseFromSelectedTeamFile()
    {
        var response = _responseHelper.ReadTeamFileSelection(_teamFiles);
        return response;
    }

    public bool IsValidTeamFileSelection(Response response)
    {
        if (response.Type == ResponseType.SelectTeamFile) { return true; }
        return false;
    }

    public string GetSelectedFilePathTeam()
    {
        _selectedFilePathTeam = _teamFiles[_selectedIndexTeam];
        return _selectedFilePathTeam;
    }

    public void RunGame(Team team1, Team team2)
    {
        // Si es 0 juega el team 1, y si es 1 juego el team 2
        var turnChooser = 0;
        while (!team1.IsDefeated && !team2.IsDefeated)
        {
            if (turnChooser == 0)
            {
                RunPlayerTurn(team1, team2, turnChooser);
                turnChooser++;
            }
            else
            {
                RunPlayerTurn(team2, team1, turnChooser);
                turnChooser--;
            }
        }
    }

    public void PrintTeamWinner(Team team1, Team team2)
    {
        if (team1.IsDefeated)
        {
            _view.WriteLine("----------------------------------------");
            _view.WriteLine($"Ganador: {team2.SamuraiName} ({team2.TeamTag})");
        }
        else
        {
            _view.WriteLine("----------------------------------------");
            _view.WriteLine($"Ganador: {team1.SamuraiName} ({team1.TeamTag})");
        }
    }
    
    public void Play()
    {
        UpdateTeamFiles();
        ShowTeamFiles();
        var responseSelectedTeamFile = GetResponseFromSelectedTeamFile();
        if (!IsValidTeamFileSelection(responseSelectedTeamFile)) { return; }
        _selectedIndexTeam = responseSelectedTeamFile.Index;

        _selectedFilePathTeam = GetSelectedFilePathTeam();
        
        var (team1Dictonary, team2Dictonary) = TeamBuilder.ParseTeamsToDictionaries(_selectedFilePathTeam);
            
        if (!TeamBuilder.HasValidDictionaries(team1Dictonary, team2Dictonary))
        { _responseHelper.PrintInvalidTeamFile(); return; }
        
        var (team1, team2) = TeamBuilder.BuildTeamsFromRepositories(team1Dictonary, team2Dictonary);
        RunGame(team1, team2);
        PrintTeamWinner(team1, team2);
    }
    
    public void PrintHeaderAttackerRound(Team attackerTeam)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"Ronda de {attackerTeam.Samurai.Name} ({attackerTeam.TeamTag})");
    }

    private (List<Unit?> attackerUnitList, List<Unit?> defenderUnitList) GetTeamsUnitListForRound(Team attackerTeam,
        Team defenderTeam)
    {
        var attackerUnitList = TeamSorter.GetSortedVanguard(attackerTeam.GetUnitsVanguard());
        var defenderUnitList = SetDefenderUnitList(defenderTeam);
        return (attackerUnitList, defenderUnitList);
    }

    public void RemoveInactiveUnitsDefenderUnitList(List<Unit?> defenderUnitList)
    {
        defenderUnitList.RemoveAll(unit => unit is null);
        defenderUnitList.RemoveAll(unit => unit.CurrentHP == 0);
    }

    public List<Unit?> SetDefenderUnitList(Team defenderTeam)
    {
        var defenderUnitList = defenderTeam.GetUnitsVanguard();
        RemoveInactiveUnitsDefenderUnitList(defenderUnitList);
        return defenderUnitList;
    }

    public void GetTurns(Team attackerTeam)
    {
        GetFullTurns(attackerTeam);
        attackerTeam.NumberBlinkingTurns = numberTurnsStartingRound;
    }

    public void PrintTeamsBeforeTurn(Team attackerTeam, Team defenderTeam, int turnChooser)
    {
        _view.WriteLine("----------------------------------------");
        var attackerUnitVanguard = attackerTeam.GetUnitsVanguard();
        var defenderUnitVanguard = defenderTeam.GetUnitsVanguard();
        var slotNames = GetSlotNames();
        if (turnChooser == 0)
        {
            PrintTeam(attackerTeam, attackerUnitVanguard, slotNames);
            PrintTeam(defenderTeam, defenderUnitVanguard, slotNames);
        }
        else
        {
            PrintTeam(defenderTeam, defenderUnitVanguard, slotNames);
            PrintTeam(attackerTeam, attackerUnitVanguard, slotNames);
        }
    }

    private List<String> GetActionsListForUnit(Unit attackingUnit)
    {
        var actionsList = new List<String>();
        actionsList = ["Atacar", "Disparar", "Usar Habilidad", "Invocar", "Pasar Turno", "Rendirse"];
        if (attackingUnit is Monster)
        {
            actionsList.Remove("Disparar");
            actionsList.Remove("Rendirse");
        }
        return actionsList;
    }

    public bool IsValidSelectedIndexObjective(List<Unit?> defenderUnitList)
    {
        if (selectedIndexObective <= defenderUnitList.Count) { return true; }
        return false;
    }

    public void ExecuteMeleeOrShootAction(Team attackerTeam, List<Unit?> defenderUnitList, string selectedAction)
    {
        PrintObjectiveUnit(attackerTeam.AttackingUnit, defenderUnitList);
        var objectiveInput = _view.ReadLine();
        selectedIndexObective = int.Parse(objectiveInput);
        if (IsValidSelectedIndexObjective(defenderUnitList))
        {
            var objectiveUnit = defenderUnitList[selectedIndexObective - 1];
            if (string.Equals(selectedAction, "Atacar"))
            {
                Attack.MeleeAction(attackerTeam.AttackingUnit, objectiveUnit);
                PrintMeleeAction(attackerTeam.AttackingUnit, objectiveUnit);
            }
            else if (string.Equals(selectedAction, "Disparar"))
            {
                Attack.ShootAction(attackerTeam.AttackingUnit, objectiveUnit);
                PrintShootAction(attackerTeam.AttackingUnit, objectiveUnit);
            }
            PrintFullTurns();
            attackerTeam.NumberFullTurns--;
        }
    }

    public void ExecuteHability(Team attackerTeam)
    {
        var skillsDictonary = SkillConstructor.GetSkillRepository();
        PrintSkills(attackerTeam.AttackingUnit, skillsDictonary);
        var actionInput = _view.ReadLine();
    }

    public void ExecuteTeamSurrender(Team attackerTeam)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"{attackerTeam.SamuraiName} ({attackerTeam.TeamTag}) se rinde");
        attackerTeam.IsDefeated = true;
    }

    public void RunUnitTurn(Team attackerTeam, List<Unit?> defenderUnitList)
    {
        while (!attackerTeam.AttackingUnit.DoesPlayed)
        {
            var actionsList = GetActionsListForUnit(attackerTeam.AttackingUnit);

            PrintAccions(attackerTeam.AttackingUnit, actionsList);
            var actionInput = _view.ReadLine();
                
            var selectedIndexAction = int.Parse(actionInput);
            if (string.Equals(actionsList[selectedIndexAction - 1], "Atacar") ||
                string.Equals(actionsList[selectedIndexAction - 1], "Disparar"))
            { ExecuteMeleeOrShootAction(attackerTeam, defenderUnitList, actionsList[selectedIndexAction - 1]); }
            else if (string.Equals(actionsList[selectedIndexAction-1], "Usar Habilidad")) { ExecuteHability(attackerTeam); }
            else if (string.Equals(actionsList[selectedIndexAction-1], "Rendirse")) { ExecuteTeamSurrender(attackerTeam); break; }
        }
    }

    public bool HasTeamTurns(Team team)
    {
        if (team.NumberFullTurns > 0 || team.NumberBlinkingTurns > 0) { return true; }
        return false;
    }

    public bool IsOneTeamDefeated(Team attackerTeam, Team defenderTeam)
    {
        if (defenderTeam.IsDefeated || attackerTeam.IsDefeated) { return true; }
        return false;
    }
    
    public void RunPlayerTurn(Team attackerTeam, Team defenderTeam, int turnChooser)
    {
        PrintHeaderAttackerRound(attackerTeam);
        (var attackerUnitList, var defenderUnitList) =  GetTeamsUnitListForRound(attackerTeam, defenderTeam);
        GetTurns(attackerTeam);
        
        ResetUnitsAlreadyPlayed(attackerUnitList);
        
        while (HasTeamTurns(attackerTeam) && !IsOneTeamDefeated(attackerTeam, defenderTeam))
        {
            PrintTeamsBeforeTurn(attackerTeam, defenderTeam, turnChooser);
            
            PrintNumberTurns(attackerTeam);
            GetAttackingUnit(attackerUnitList, attackerTeam);
            PrintOrderUnits(attackerUnitList);
            RemoveInactiveUnitsDefenderUnitList(defenderUnitList);
            
            RunUnitTurn(attackerTeam, defenderUnitList);

            CheckTeamIsDefeated(defenderTeam);
        }
    }

    public string[] GetSlotNames()
    { return new[] { "A", "B", "C", "D" }; }

    public void PrintUnitStats(Unit unit, string slotNames)
    {
        _view.WriteLine(
            $"{slotNames}-{unit.Name} HP:{unit.CurrentHP}/{unit.Stats.HP} MP:{unit.CurrentMP}/{unit.Stats.MP}"
        );
    }

    public bool IsUnitSamurai(Unit unit)
    {
        if (unit is Samurai) { return true; }
        return false;
    }
    
    public bool IsUnitMonster(Unit unit)
    {
        if (unit is Monster) { return true; }
        return false;
    }

    public Unit? GetUnitForPrint(List<Unit?> unitsVanguard, int counter)
    {
        var unit = unitsVanguard[counter];
        return unit;
    }

    public void PrintTeam(Team team, List<Unit?> unitsVanguard, string[] slotNames)
    {
        _view.WriteLine($"Equipo de {team.SamuraiName} ({team.TeamTag})");

        for (int i = 0; i < slotNames.Length; i++)
        {
            var unit = GetUnitForPrint(unitsVanguard, i);

            if (IsUnitSamurai(unit)) { PrintUnitStats(unit, slotNames[i]); }
            else if (IsUnitMonster(unit))
            {
                if (unit.CurrentHP > 0)
                { { PrintUnitStats(unit, slotNames[i]); } }
                else { _view.WriteLine($"{slotNames[i]}-"); }
            }
            else { _view.WriteLine($"{slotNames[i]}-"); }
        }
    }

    public void GetFullTurns(Team team)
    {
        var unitsVanguard = team.GetUnitsVanguard();
        team.NumberFullTurns = numberTurnsStartingRound;
        foreach (var unit in unitsVanguard)
        {
            if (unit != null) { if (unit.IsAlive) { team.NumberFullTurns++; } }
        }
    }

    public void PrintNumberTurns(Team attackerTeam)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"Full Turns: {attackerTeam.NumberFullTurns}");
        _view.WriteLine($"Blinking Turns: {attackerTeam.NumberBlinkingTurns}");
    }

    public void PrintOrderUnits(List<Unit> attackerUnitList)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine("Orden:");
        var i = 0;
        var unitIndex = 1;
        while (i < attackerUnitList.Count) 
        {
            
            if (attackerUnitList[i].CurrentHP > 0)
            {
                _view.WriteLine($"{unitIndex}-{attackerUnitList[i].Name}");
                unitIndex++;
            }
            i++;
        }
    }

    public void PrintObjectiveUnit(Unit attackingUnit, List<Unit> defenderUnitList)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"Seleccione un objetivo para {attackingUnit.Name}");

        var i = 0;
        while (i < defenderUnitList.Count)
        {
            if (defenderUnitList[i] is Samurai samurai)
            {
                _view.WriteLine(
                    $"{i+1}-{samurai.Name} HP:{samurai.CurrentHP}/{samurai.Stats.HP} MP:{samurai.CurrentMP}/{samurai.Stats.MP}"
                );
            }
            
            else if (defenderUnitList[i] is Monster monster)
            {
                _view.WriteLine(
                    $"{i+1}-{monster.Name} HP:{monster.CurrentHP}/{monster.Stats.HP} MP:{monster.CurrentMP}/{monster.Stats.MP}"
                );
            }

            i++;
        }
        _view.WriteLine($"{i+1}-Cancelar");
    }

    public void PrintAccions(Unit unit, List<String> actionsList)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"Seleccione una acción para {unit.Name}");
        var i = 0;
        while (i < actionsList.Count) { _view.WriteLine($"{i+1}: {actionsList[i]}"); i++; }
    }

    public void PrintShootAction(Unit attackingUnit, Unit defenderUnit)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"{attackingUnit.Name} dispara a {defenderUnit.Name}");
        _view.WriteLine($"{defenderUnit.Name} recibe {attackingUnit.LastAttackDamageAmount} de daño");
        _view.WriteLine($"{defenderUnit.Name} termina con HP:{defenderUnit.CurrentHP}/{defenderUnit.Stats.HP}");
    }
    
    public void PrintMeleeAction(Unit attackingUnit, Unit defenderUnit)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"{attackingUnit.Name} ataca a {defenderUnit.Name}");
        _view.WriteLine($"{defenderUnit.Name} recibe {attackingUnit.LastAttackDamageAmount} de daño");
        _view.WriteLine($"{defenderUnit.Name} termina con HP:{defenderUnit.CurrentHP}/{defenderUnit.Stats.HP}");
    }

    public static void GetAttackingUnit(List<Unit> attackerUnitList, Team attackerTeam)
    {
        while(true)
        {
            var unit = attackerUnitList[0];
            if (unit.IsAlive && !unit.DoesPlayed)
            {
                attackerTeam.AttackingUnit = unit;
                break;
            }

            unit.ResetForNewRound();
            attackerUnitList.RemoveAt(0);
            attackerUnitList.Add(unit);
        }
    }

    public void PrintSkills(Unit unit, SkillRepository skillRepository)
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine($"Seleccione una habilidad para que {unit.Name} use");

        var i = 0;
        var skillIndex = 1;
        while (i < unit.Skills.Count)
        {
            var skill = skillRepository.HasTemplate(unit.Skills[i]);
            if (skill.Cost <= unit.CurrentMP)
            {
                _view.WriteLine($"{skillIndex}-{skill.Name} MP:{skill.Cost}");
                skillIndex++;
            }
            i++;
        }
        _view.WriteLine($"{skillIndex}-Cancelar");
    }

    public static void CheckTeamIsDefeated(Team team)
    {
        if (team.IsDefeated) { return; }
        var attackerUnitList = team.GetUnitsVanguard();
        for (var i = 0; i < attackerUnitList.Count; i++)
        {
            if (attackerUnitList[i] != null)
            {
                if (attackerUnitList[i].CurrentHP > 0) { return; }
            }
        }
        team.IsDefeated = true;
    }

    public void PrintFullTurns()
    {
        _view.WriteLine("----------------------------------------");
        _view.WriteLine("Se han consumido 1 Full Turn(s) y 0 Blinking Turn(s)");
        _view.WriteLine("Se han obtenido 0 Blinking Turn(s)");
    }

    public void ResetUnitsAlreadyPlayed(List<Unit> unitList)
    {
        foreach (var unit in unitList)
        {
            unit.ResetForNewRound();
        }
    }
}

