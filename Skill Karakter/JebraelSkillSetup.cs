using System.Collections.Generic;
using UnityEngine;

public class JebraelSkillSetup : MonoBehaviour
{
    public List<SkillData> jebraelSkills = new List<SkillData>();
    public Sprite[] jebraelIcons;

    void Awake()
    {
        // 1. Tebasan Berat
        jebraelSkills.Add(new SkillData {
            Name = "[1]Tebasan Berat",
            Description = "Serangan melee normal.",
            skillType = SkillType.ATK,
            targetType = TargetType.Enemy,
            attackType = AttackType.Melee,
            idealRange = 3,
            maxRange = 3,
            damageDice = DiceType.D4,
            iconSprite = jebraelIcons[0]
        });

        // 2. Tebasan AoE
        jebraelSkills.Add(new SkillData {
            Name = "[2]Tebasan AoE",
            Description = "Serangan area ke semua target sekitar.",
            skillType = SkillType.ATK,
            targetType = TargetType.Area,
            attackType = AttackType.Melee,
            idealRange = 3,
            maxRange = 3,
            isAOE = true,
            aoeRadius = 2,
            affectsAlliesInAOE = true,
            damageDice = DiceType.D6,
            cooldown = 3,
            iconSprite = jebraelIcons[1]
        });

        // 3. Bertahan!
        jebraelSkills.Add(new SkillData {
            Name = "[3]Bertahan!",
            Description = "+4 AC untuk diri sendiri selama giliran berikutnya.",
            skillType = SkillType.DEF,
            targetType = TargetType.Self,
            attackType = AttackType.Melee,
            idealRange = 0,
            maxRange = 0,
            extraMovePoint = 0,
            cooldown = 2,
            iconSprite = jebraelIcons[2]
        });

        // 4. Lindungi Mereka!
        jebraelSkills.Add(new SkillData {
            Name = "[4]Lindungi Mereka!",
            Description = "Transfer semua damage dari 1 teman ke Jebrael selama 1 giliran.",
            skillType = SkillType.UTILITY,
            targetType = TargetType.Self,
            attackType = AttackType.Melee,
            hasRedirectEffect = true,
            cooldown = 5,
            iconSprite = jebraelIcons[3]
        });

        GetComponent<PlayerMover>().AssignSkills(jebraelSkills);
    }
}
