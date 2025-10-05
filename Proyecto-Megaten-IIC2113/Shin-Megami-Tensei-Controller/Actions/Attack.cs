using Shin_Megami_Tensei_Model.Models;

namespace Shin_Megami_Tensei.Actions;

public static class Attack
{
    public static void ApplyAttack(Unit attacker, Unit target, Func<Unit, int> computeDamage)
    {
        int damage = computeDamage(attacker);
        attacker.RecordAttackDamage(damage);
        target.TakeDamage(damage);
        attacker.MarkPlayed();
    }
    
    public static void ShootAction(Unit attacker, Unit target)
    {
        ApplyAttack(attacker, target, attacker.ComputeGunDamageAgainst);
    }

    public static void MeleeAction(Unit attacker, Unit target)
    {
        ApplyAttack(attacker, target, attacker.ComputeMeleeDamageAgainst);
    }
}