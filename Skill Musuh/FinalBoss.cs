using System.Collections.Generic;
using UnityEngine;

public class FinalBoss : MonoBehaviour
{
    void Start()
    {
        EnemyTarget enemy = GetComponent<EnemyTarget>();
        if (enemy == null) return;

        enemy.mySkills = new List<SkillData>();

        // 4. Akar Kehidupan
        enemy.mySkills.Add(new SkillData {
            Name = "Akar Kehidupan",
            skillType = SkillType.DEBUFF,
            attackType = AttackType.Medium,
            targetType = TargetType.Area,
            isAOE = true,
            aoeRadius = 2,
            damageDice = DiceType.D12,
            autoHit = true,
            ignoreBaseAC = true,
            causesAtkDebuff = true,
            atkDebuffAmount = 4,
            maxRange = 6,
            cooldown = 4
        });


        // 3. Kulit Kayu
        enemy.mySkills.Add(new SkillData {
            Name = "Kulit Kayu",
            skillType = SkillType.DEF,
            attackType = AttackType.Melee,
            targetType = TargetType.Self,
            isAOE = false,
            cooldown = 2
        });

        // 2. Akar Penjerat
        enemy.mySkills.Add(new SkillData {
            Name = "Akar Penjerat",
            skillType = SkillType.DEBUFF,
            attackType = AttackType.Medium,
            targetType = TargetType.Area,
            isAOE = true,
            aoeRadius = 4,
            causesStun = true,
            maxRange = 6,
            cooldown = 3
        });

        // 1. Pukulan Raksasa
        enemy.mySkills.Add(new SkillData {
            Name = "Pukulan Raksasa",
            skillType = SkillType.ATK,
            attackType = AttackType.Medium,
            targetType = TargetType.Enemy,
            damageDice = DiceType.D12,
            ignoreRangeACBonus = true,
            fiftyFiftyCrit = true,
            maxRange = 3,
            cooldown = 1
        });

        Debug.Log("🌳 Skill Makhluk Kayu berhasil disusun.");
    }
}
