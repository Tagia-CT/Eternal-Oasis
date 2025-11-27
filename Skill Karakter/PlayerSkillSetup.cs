using System.Collections.Generic;
using UnityEngine;

public class MCSkillSetup : MonoBehaviour
{
    public List<SkillData> MCSkills = new List<SkillData>();
    public Sprite[] mcIcons;

    void Awake()
    {
        // 1. Tembakan Batu
        MCSkills.Add(new SkillData {
            Name = "[1]Tembakan Batu",
            Description = "Serangan jarak menengah dengan batu kecil.",
            skillType = SkillType.ATK,
            targetType = TargetType.Enemy,
            attackType = AttackType.Medium,
            idealRange = 8,
            maxRange = 10,
            damageDice = DiceType.D6,
            iconSprite = mcIcons[0]
        });

        // 2. Pilar Jerat
        MCSkills.Add(new SkillData {
            Name = "[2]Pilar Jerat",
            Description = "Menciptakan pilar dari bawah yang men-stun musuh.",
            skillType = SkillType.DEBUFF,
            targetType = TargetType.Enemy,
            attackType = AttackType.Medium,
            idealRange = 8,
            maxRange = 10,
            cooldown = 3,
            causesStun = true,
            iconSprite = mcIcons[1]
        });

        // 3. Tusukan Pilar
        MCSkills.Add(new SkillData {
            Name = "[3]Tusukan Pilar",
            Description = "Tusukan vertikal dari tanah ke target, abaikan bonus AC.",
            skillType = SkillType.ATK,
            targetType = TargetType.Enemy,
            attackType = AttackType.Medium,
            idealRange = 8,
            maxRange = 10,
            ignoreRangeACBonus = true,
            damageDice = DiceType.D8,
            cooldown = 4,
            iconSprite = mcIcons[2]
        });

        // 4. Tembakan Pilar Batu
        MCSkills.Add(new SkillData {
            Name = "[4]Tembakan Pilar Batu",
            Description = "Serangan pilar besar ke jarak jauh, menyerang area sekitarnya.",
            skillType = SkillType.ATK,
            targetType = TargetType.Area,
            attackType = AttackType.Medium,
            idealRange = 8,
            maxRange = 12,
            ignoreRangeACBonus = true,
            ignoreBaseAC = false,
            isAOE = true,
            aoeRadius = 5,
            affectsAlliesInAOE = true,
            damageDice = DiceType.D12,
            cooldown = 6,
            iconSprite = mcIcons[3]
});

        // Assign ke PlayerMover
        GetComponent<PlayerMover>().AssignSkills(MCSkills);
    }
}
