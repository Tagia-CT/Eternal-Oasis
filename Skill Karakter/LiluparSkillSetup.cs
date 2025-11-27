using System.Collections.Generic;
using UnityEngine;

public class LiluparSkillSetup : MonoBehaviour
{
    public List<SkillData> liluparSkills = new List<SkillData>();
    public Sprite[] liluparIcons;
    void Awake()
    {
        // 1. Tembakan Kristal
        liluparSkills.Add(new SkillData {
            Name = "[1]Tembakan Kristal",
            Description = "Serangan kristal jarak menengah.",
            skillType = SkillType.ATK,
            targetType = TargetType.Enemy,
            attackType = AttackType.Medium,
            idealRange = 8,
            maxRange = 10,
            damageDice = DiceType.D4,
            iconSprite = liluparIcons[0]
        });

        // 2. Perisai Kristal
        liluparSkills.Add(new SkillData {
            Name = "[2]Perisai Kristal",
            Description = "Memberikan pelindung +4 AC ke 1 sekutu.",
            skillType = SkillType.DEF,
            targetType = TargetType.Ally,
            attackType = AttackType.Medium,
            idealRange = 8,
            maxRange = 10,
            cooldown = 3,
            iconSprite = liluparIcons[1]
        });

        // 3. Fragmen Pemecah
        liluparSkills.Add(new SkillData
        {
            Name = "[3]Fragmen Pemecah",
            Description = "Menurunkan AC musuh 3 poin selama 2 turn.",
            skillType = SkillType.DEBUFF,
            targetType = TargetType.Enemy,
            attackType = AttackType.Medium,
            idealRange = 8,
            maxRange = 10,
            cooldown = 3,
            reduceACOnce = true,
            acDebuffAmount = 3,
            iconSprite = liluparIcons[2]
        });

        // Kirim ke PlayerMover
        GetComponent<PlayerMover>().AssignSkills(liluparSkills);
    }
}
