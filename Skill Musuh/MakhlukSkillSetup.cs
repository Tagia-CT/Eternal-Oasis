using System.Collections.Generic;
using UnityEngine;

public class MakhlukSkillSetup : MonoBehaviour
{
    private void Awake()
    {
        EnemyTarget enemy = GetComponent<EnemyTarget>();
        if (enemy == null)
        {
            Debug.LogError("EnemyTarget tidak ditemukan di Makhluk!");
            return;
        }

        enemy.mySkills = new List<SkillData>();

        // Skill 2: Goresan Putus Asa
        enemy.mySkills.Add(new SkillData
        {
            Name = "Goresan Putus Asa",
            skillType = SkillType.DEBUFF,
            attackType = AttackType.Melee,
            targetType = TargetType.Enemy,
            damageDice = DiceType.D6,
            applyMoveDebuff = true,
            movePointDebuffAmount = 3,
            maxRange = 3,
            cooldown = 3
        });

        // Skill 1: Cakar Cepat
        enemy.mySkills.Add(new SkillData
        {
            Name = "Cakar Cepat",
            skillType = SkillType.ATK,
            attackType = AttackType.Melee,
            targetType = TargetType.Enemy,
            damageDice = DiceType.D6,
            maxRange = 3,
            cooldown = 1
        });

        Debug.Log("Skill Makhluk berhasil dipasang.");
    }
}
