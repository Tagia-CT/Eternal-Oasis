using System.Collections.Generic;
using UnityEngine;

public class BabelAwalSkillSetup : MonoBehaviour
{
    public List<SkillData> babelAwalSkills = new List<SkillData>();
    public Sprite[] babelAwalIcons;

    void Awake()
    {
        // 1. Tembakan Panah
        babelAwalSkills.Add(new SkillData
        {
            Name = "[1]Tembakan Panah",
            Description = "Serangan panah biasa.",
            skillType = SkillType.ATK,
            targetType = TargetType.Enemy,
            attackType = AttackType.Ranged,
            idealRange = 10,
            maxRange = 15,
            damageDice = DiceType.D6,
            iconSprite = babelAwalIcons[0]
        });

        // 2. Penetrasi Kabut
        babelAwalSkills.Add(new SkillData
        {
            Name = "[2]Penetrasi Kabut",
            Description = "Serangan menembus semua AC.",
            skillType = SkillType.ATK,
            targetType = TargetType.Enemy,
            attackType = AttackType.Ranged,
            idealRange = 6,
            maxRange = 10,
            ignoreBaseAC = true,
            ignoreRangeACBonus = true,
            damageDice = DiceType.D6,
            cooldown = 3,
            iconSprite = babelAwalIcons[1]
        });

        // 3. Bidikan Keji
        babelAwalSkills.Add(new SkillData
        {
            Name = "[3]Bidikan Keji",
            Description = "Serangan kuat ke target dengan damage besar.",
            skillType = SkillType.ATK,
            targetType = TargetType.Enemy,
            attackType = AttackType.Ranged,
            idealRange = 10,
            maxRange = 15,
            damageDice = DiceType.D10,
            cooldown = 4,
            iconSprite = babelAwalIcons[2]
        });

        GetComponent<PlayerMover>().AssignSkills(babelAwalSkills);
    }
}
