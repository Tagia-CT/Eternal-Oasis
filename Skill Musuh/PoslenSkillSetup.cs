using UnityEngine;

public class PoslenSkillSetup : MonoBehaviour
{
    void Start()
    {
        EnemyTarget enemy = GetComponent<EnemyTarget>();
        if (enemy == null) return;


        // Skill 4: Ledakan Kabut
        enemy.mySkills.Add(new SkillData {
            Name = "Ledakan Kabut",
            skillType = SkillType.DEBUFF,
            targetType = TargetType.Area,
            isAOE = true,
            aoeRadius = 5,
            applyMoveDebuff = true,
            movePointDebuffAmount = 2,
            maxRange = 10,
            cooldown = 4
        });

        // Skill 3: Kabut Pelindung
        enemy.mySkills.Add(new SkillData {
            Name = "Kabut Pelindung",
            skillType = SkillType.DEF,
            targetType = TargetType.Area,
            isAOE = true,
            aoeRadius = 90,
            affectsAlliesInAOE = true,
            cooldown = 3
        });

        // Skill 2: Seruan Lain Dunia
        enemy.mySkills.Add(new SkillData {
            Name = "Seruan Lain Dunia",
            skillType = SkillType.UTILITY,
            targetType = TargetType.Area,
            isAOE = true,
            aoeRadius = 90,
            maxRange = 10,
            affectsAlliesInAOE = true,
            isHealingSkill = true,
            healAmount = 3,
            cooldown = 3
        });

        // Skill 1: Transfer Luka
        enemy.mySkills.Add(new SkillData {
            Name = "Transfer Luka",
            skillType = SkillType.UTILITY,
            targetType = TargetType.Ally,
            attackType = AttackType.Ranged,
            isHealingSkill = true,
            healAmount = 5,
            maxRange = 10,
            cooldown = 1
        });
    }
}
