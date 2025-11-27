using System.Collections.Generic;
using UnityEngine;

public class JehtSkillSetup : MonoBehaviour
{
    public List<SkillData> jehtSkills = new List<SkillData>();
    public Sprite[] jehtIcons;

    void Awake()
    {
        // 1. Tebasan Belati
        jehtSkills.Add(new SkillData {
            Name = "[1]Tebasan Belati",
            Description = "Serangan normal melee",
            iconSprite = jehtIcons[0],
            skillType = SkillType.ATK,
            targetType = TargetType.Enemy,
            attackType = AttackType.Melee,
            idealRange = 3,
            maxRange = 3,
            damageDice = DiceType.D4
        });

        // 2. Taktik Dua Serangan
        jehtSkills.Add(new SkillData
        {
            Name = "[2]Taktik Dua Serangan",
            Description = "2x serangan D6",
            iconSprite = jehtIcons[1],
            skillType = SkillType.ATK,
            targetType = TargetType.Enemy,
            attackType = AttackType.Melee,
            idealRange = 3,
            maxRange = 3,
            repeatHitCount = 2,
            damageDice = DiceType.D6,
            cooldown = 2
        });

        // 3. Tebasan Penembus
        jehtSkills.Add(new SkillData
        {
            Name = "[3]Tebasan Penembus",
            Description = "Mengabaikan semua AC",
            iconSprite = jehtIcons[2],
            iconName = "Jeht1_0",
            skillType = SkillType.ATK,
            targetType = TargetType.Enemy,
            attackType = AttackType.Melee,
            idealRange = 3,
            maxRange = 3,
            ignoreBaseAC = true,
            ignoreRangeACBonus = true,
            damageDice = DiceType.D6,
            cooldown = 3
        });

        // 4. Gerakan Cepat
        jehtSkills.Add(new SkillData
        {
            Name = "[4]Gerakan Cepat",
            Description = "+4 Move Point & +1 Aksi",
            iconSprite = jehtIcons[3],
            iconName = "Jeht3_0",
            skillType = SkillType.BUFF,
            targetType = TargetType.Self,
            idealRange = 0,
            maxRange = 0,
            extraMovePoint = 4,
            extraAction = true,
            cooldown = 4
        });

        // Kirim ke PlayerMover (script karakter utama)
        GetComponent<PlayerMover>().AssignSkills(jehtSkills);
    }
}
