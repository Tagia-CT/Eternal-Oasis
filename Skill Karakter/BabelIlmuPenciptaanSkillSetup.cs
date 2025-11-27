using System.Collections.Generic;
using UnityEngine;

public class BabelIlmuPenciptaanSkillSetup : MonoBehaviour
{
    public List<SkillData> babelSkills = new List<SkillData>();
    public Sprite[] babelIcons;

    void Awake()
    {
        // 1. Tembakan Panah Ciptaan
        babelSkills.Add(new SkillData
        {
            Name = "[1] Tembakan Panah Ciptaan",
            Description = "Serangan panah energi yang mengabaikan bonus AC dari jarak.",
            skillType = SkillType.ATK,
            targetType = TargetType.Enemy,
            attackType = AttackType.Ranged,
            idealRange = 6,
            maxRange = 10,
            damageDice = DiceType.D6,
            ignoreRangeACBonus = true,
            iconSprite = babelIcons[0]
        });

        // 2. Anak Panah Penetratif
        babelSkills.Add(new SkillData
        {
            Name = "[2]Anak Panah Penetratif",
            Description = "Serangan kuat dengan panah yang menembus pertahanan musuh.",
            skillType = SkillType.ATK,
            targetType = TargetType.Enemy,
            attackType = AttackType.Ranged,
            idealRange = 6,
            maxRange = 12,
            damageDice = DiceType.D8,
            ignoreRangeACBonus = true,
            cooldown = 3,
            iconSprite = babelIcons[1]
        });

        // 3. Tembakan Beruntun
        babelSkills.Add(new SkillData
        {
            Name = "Tembakan Beruntun",
            Description = "Menembakkan 3 panah beruntun ke target dan mengurangi AC target.",
            skillType = SkillType.ATK,
            targetType = TargetType.Enemy,
            attackType = AttackType.Ranged,
            idealRange = 10,
            maxRange = 15,
            damageDice = DiceType.D6,
            repeatHitCount = 3,
            reduceACOnce = true,
            acDebuffAmount = 2,
            cooldown = 4,
            iconSprite = babelIcons[2]
        });

        // 4. Hujan Panah Abadi
        babelSkills.Add(new SkillData
        {
            Name = "Hujan Panah Abadi",
            Description = "Serangan AoE ke musuh sekitar. Semua musuh terkena damage dan -1 Move Point.",
            skillType = SkillType.ATK,
            targetType = TargetType.Area,
            attackType = AttackType.Ranged,
            isAOE = true,
            idealRange = 10,
            maxRange = 15,
            aoeRadius = 5,
            affectsAlliesInAOE = true,
            damageDice = DiceType.D8,
            applyMoveDebuff = true,
            movePointDebuffAmount = 3,
            cooldown = 5,
            iconSprite = babelIcons[3]
        });

        GetComponent<PlayerMover>().AssignSkills(babelSkills);
    }
}
