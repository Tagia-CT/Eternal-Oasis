using UnityEngine;

public enum SkillType { ATK, DEF, BUFF, DEBUFF, UTILITY }
public enum TargetType { Self, Ally, Enemy, Area }
public enum DiceType { None, D4, D6, D8, D10, D12 }
public enum AttackType { Melee, Medium, Ranged }

[System.Serializable]
public class SkillData
{
    public string Name;
    public string Description;
    public Sprite iconSprite;
    public string iconName;
    public bool hasRedirectEffect = false;
    public SkillType skillType;
    public TargetType targetType;
    public AttackType attackType;
    public int idealRange = 1;
    public int maxRange = 1;
    public int repeatHitCount = 1; 
    public bool ignoreBaseAC = false;
    public bool ignoreRangeACBonus = false;
    public bool autoHit = false;
    public DiceType damageDice = DiceType.None;
    public bool causesStun = false;
    public int reduceACAmount = 0;
    public bool reduceACOnce = false;
    public int acDebuffAmount = 0;
    public int movePointDebuffAmount = 0;
    public bool applyMoveDebuff = false;
    public bool causesAtkDebuff = false;
    public int atkDebuffAmount = 0;
    public bool isAOE = false;
    public int aoeRadius = 0;
    public bool fiftyFiftyCrit = false;  
    public bool affectsAlliesInAOE = false;
    public bool isHealingSkill = false;
    public int healAmount = 0;
    public int extraMovePoint = 0;
    public bool extraAction = false;
    public int cooldown = 0;
}
