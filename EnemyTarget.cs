using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyTarget : MonoBehaviour
{
    public string enemyName = "";
    public int maxHP = 10;
    public int currentHP;
    public int armorClass = 10;
    [SerializeField] private int debugTotalAC;
    private EnemyTarget acBuffSource = null;
    private List<int> skillCooldowns = new List<int>();
    public int bonusRangeAC = 0;
    public bool isStunned = false;
    private int acDebuffAmount = 0;
    public int movePointDebuff = 0;
    public int maxMovePoint = 3;
    private int currentMovePoint;
    private bool hasMoveDebuff = false;
    private bool hasTempACDebuff = false;
    private int totalMoveDebuffThisTurn = 0;
    public bool CounterPasive = false;
    public bool RegenerationPasive = false;
    private FloatingTextManager floatingText;
    public Transform floatingTextAnchor;
    public List<SkillData> mySkills = new List<SkillData>();
    private GridManager grid;
    private static BattleEndUIManager battleUI;
    private TurnManager turnManager;
    private Animator animator;

    void Start()
    {
        animator = transform.Find("karakter")?.GetComponent<Animator>();
        if (animator == null)
            Debug.LogWarning($"Animator tidak ditemukan di anak bernama 'karakter' pada {name}");
        currentHP = maxHP;
        floatingText = FindFirstObjectByType<FloatingTextManager>();
        if (battleUI == null)
            battleUI = FindFirstObjectByType<BattleEndUIManager>();
    }

    public void TakeDamage(int dmg, bool wasCritical = false, PlayerMover attacker = null)
    {
        currentHP -= dmg;
        Color textColor = wasCritical ? Color.red : Color.white;
        ShowFloatingText("-" + dmg.ToString(), textColor);
        Debug.Log($"{enemyName} terkena {dmg} damage. HP tersisa: {currentHP}");

        if (wasCritical && CounterPasive && attacker != null)
        {
            int counterDmg = Mathf.FloorToInt(dmg * 0.5f);
            attacker.TakeDamage(counterDmg);
            Debug.Log($"🛡️ {enemyName} memantulkan {counterDmg} damage ke {attacker.name} karena CRITICAL HIT!");
            attacker.ShowFloatingText("-" + counterDmg.ToString(), Color.red);
        }

        if (currentHP <= 0)
        {
            Debug.Log($"{enemyName} KO!");
            ShowFloatingText("KO!", Color.red);
            StartCoroutine(CekKemenanganSetelahDelay());
            Destroy(gameObject);
        }

        // Cek apakah masih ada musuh lain yang aktif
        bool masihAdaMusuh = false;
        foreach (EnemyTarget e in FindObjectsByType<EnemyTarget>(FindObjectsSortMode.None))
        {
            if (e != null && e.currentHP > 0 && e.gameObject.activeInHierarchy)
            {
                masihAdaMusuh = true;
                break;
            }
        }

        if (!masihAdaMusuh && battleUI != null)
        {
            Debug.Log("🔵 Semua musuh dikalahkan! MENANG!");
            battleUI.TampilkanMenang();  // Panggil panel biru transparan
        }
    }

    IEnumerator CekKemenanganSetelahDelay()
    {
        yield return null; // Tunggu 1 frame agar Destroy benar-benar berlaku

        bool masihAdaMusuh = false;
        foreach (EnemyTarget e in FindObjectsByType<EnemyTarget>(FindObjectsSortMode.None))
        {
            if (e != null && e.currentHP > 0 && e.gameObject.activeInHierarchy)
            {
                masihAdaMusuh = true;
                break;
            }
        }

        if (!masihAdaMusuh && battleUI != null)
        {
            Debug.Log("🔵 Semua musuh dikalahkan! MENANG!");
            battleUI.TampilkanMenang();
        }
    }

    public void ApplyStun()
    {
        isStunned = true;
        Debug.Log($"{enemyName} terkena efek STUN dan akan skip 1 giliran berikutnya!");
        ShowFloatingText("STUN!", Color.cyan);
    }

    public void ApplyTemporaryACDebuff(int amount)
    {
        acDebuffAmount = amount;
        hasTempACDebuff = true;
        debugTotalAC = GetTotalAC();
        Debug.Log($"{enemyName} terkena DEBUFF: -{amount} AC (sementara). AC sekarang: {debugTotalAC}");
        ShowFloatingText("-" + amount + " AC", Color.yellow);
    }

    public void ClearTemporaryACDebuff()
    {
        if (hasTempACDebuff)
        {
            acDebuffAmount = 0;
            hasTempACDebuff = false;
            debugTotalAC = GetTotalAC();
            Debug.Log($"{enemyName}: DEBUFF -AC telah hilang.");
        }
    }

    public void ApplyMoveDebuff(int amount)
    {
        movePointDebuff += amount;
        totalMoveDebuffThisTurn += amount;
        hasMoveDebuff = true;
        Debug.Log($"{enemyName} terkena DEBUFF: -{amount} MP (Total turn ini: {totalMoveDebuffThisTurn})");
        ShowFloatingText("-" + amount + " MP", Color.blue);
    }

    public void ClearMoveDebuff()
    {
        if (hasMoveDebuff)
        {
            Debug.Log($"{enemyName}: Total -MP turn ini ({totalMoveDebuffThisTurn}) telah dihapus.");
            movePointDebuff = 0;
            totalMoveDebuffThisTurn = 0;
            hasMoveDebuff = false;
        }
    }

    public int GetTotalAC()
    {
        return armorClass + bonusRangeAC - acDebuffAmount;
    }

    public void StartTurn()
    {
        if (acBuffSource == this)
        {
            Debug.Log($"{enemyName}: Menghapus buff AC yang ia berikan di turn sebelumnya.");

            EnemyTarget[] allEnemies = FindObjectsByType<EnemyTarget>(FindObjectsSortMode.None);
            foreach (EnemyTarget ally in allEnemies)
            {
                if (ally.acBuffSource == this)
                {
                    ally.bonusRangeAC = 0;
                    ally.acBuffSource = null;
                    ally.debugTotalAC = ally.GetTotalAC();
                    Debug.Log($"❎ Bonus AC ke {ally.enemyName} dihapus (sumber: {enemyName})");
                }
            }
        }

        if (skillCooldowns.Count != mySkills.Count)
        {
            skillCooldowns = new List<int>();

            for (int i = 0; i < mySkills.Count; i++)
                skillCooldowns.Add(0);

            PlayerMover[] semuaPemain = FindObjectsByType<PlayerMover>(FindObjectsSortMode.None);
            foreach (PlayerMover pemain in semuaPemain)
            {
                if (pemain.atkDebuffSource == this)
                {
                    pemain.tempAtkDebuffAmount = 0;
                    pemain.atkDebuffSource = null;
                    Debug.Log($"💨 Debuff -ATK pada {pemain.name} dari {enemyName} telah hilang.");
                }
            }
        }

        for (int i = 0; i < skillCooldowns.Count; i++)
        {
            if (skillCooldowns[i] > 0)
                skillCooldowns[i]--;
        }

        if (isStunned)
        {
            Debug.Log($"{enemyName} sedang STUN! Skip 1 giliran.");
            isStunned = false;
            FindFirstObjectByType<TurnManager>().EndTurn();
            return;
        }

        if (grid == null) grid = FindFirstObjectByType<GridManager>();
        if (turnManager == null) turnManager = FindFirstObjectByType<TurnManager>();

        currentMovePoint = maxMovePoint - movePointDebuff;
        currentMovePoint = Mathf.Max(currentMovePoint, 0);

        if (movePointDebuff > 0)
            Debug.Log($"{enemyName}: MP berkurang akibat DEBUFF menjadi {currentMovePoint}");

        debugTotalAC = GetTotalAC();
        Debug.Log($"🔰 {enemyName} memulai giliran. AC: {debugTotalAC}, MP: {currentMovePoint}");


        if (AreAllSkillsInCooldown())
        {
            Debug.Log($"⛔ {enemyName} tidak punya skill yang bisa digunakan. Melewati giliran.");
            ClearMoveDebuff();
            turnManager.EndTurn();
            return;
        }

        StartCoroutine(ExecuteEnemyTurn());
    }

    IEnumerator ExecuteEnemyTurn()
    {
        yield return new WaitForSeconds(0.5f);

        PlayerMover target = FindNearestPlayer();

        if (target == null)
        {
            Debug.Log($"{enemyName} tidak menemukan target.");
            turnManager.EndTurn();
            yield break;
        }

        SkillData skill = ChooseBestSkill(target);

        if (GetGridDistanceTo(
            target) <= skill.maxRange &&
            skill.skillType == SkillType.DEBUFF &&
            skill.isAOE &&
            skill.targetType == TargetType.Area)
        {
            ExecuteSkill(skill, target);
            yield return new WaitForSeconds(0.5f);
            ClearMoveDebuff();
            turnManager.EndTurn();
            yield break;
        }

        if (skill.isHealingSkill || (skill.skillType == SkillType.DEF && skill.isAOE && skill.affectsAlliesInAOE))
        {
            ExecuteSkill(skill, target);
            yield return new WaitForSeconds(0.5f);
            ClearMoveDebuff();
            turnManager.EndTurn();
            yield break;
        }

        Vector3Int myGrid = grid.WorldToGridPosition(transform.position);
        Vector3Int targetGrid = grid.WorldToGridPosition(target.transform.position);
        Vector3Int moveGoal = FindAttackPositionAroundTarget(targetGrid, skill.maxRange);
        List<Vector3Int> path = FindPath(myGrid, moveGoal);

        if (path == null || path.Count == 0)
        {
            Debug.Log($"{enemyName} tidak bisa menemukan jalur ke {target.name}. Mengakhiri giliran.");
            turnManager.EndTurn();
            yield break;
        }

        int stepsToTake = Mathf.Min(currentMovePoint, path.Count);

        for (int i = 0; i < stepsToTake; i++)
        {
            if (currentMovePoint <= 0)
            {
                Debug.Log($"{enemyName} kehabisan MP. Berhenti bergerak.");
                break;
            }

            yield return StartCoroutine(MoveToStep(path[i]));
            currentMovePoint--;
        }

        if (skill.isHealingSkill)
        {
            ExecuteSkill(skill, target);
        }
        else if (skill.skillType == SkillType.DEF && skill.targetType == TargetType.Self)
        {
            ExecuteSkill(skill, target);
        }
        else if (GetGridDistanceTo(target) <= skill.maxRange)
        {
            ExecuteSkill(skill, target);
        }
        else
        {
            Debug.Log($"{enemyName}: Skill {skill.Name} tidak bisa digunakan karena target terlalu jauh.");
        }

        yield return new WaitForSeconds(0.5f);
        if (RegenerationPasive)
        {
            currentHP += 5;
            if (currentHP > maxHP) currentHP = maxHP;
            Debug.Log($"🌿 {enemyName} memulihkan 3 HP dari efek pasif. Sekarang: {currentHP}/{maxHP}");
            ShowFloatingText("+3 HP", Color.green);
        }

        ClearMoveDebuff();
        turnManager.EndTurn();
    }

    PlayerMover FindNearestPlayer()
    {
        PlayerMover[] all = FindObjectsByType<PlayerMover>(FindObjectsSortMode.None);
        PlayerMover nearest = null;
        float minDist = float.MaxValue;

        foreach (PlayerMover p in all)
        {
            if (!p.gameObject.activeSelf) continue;
            float dist = Vector3.Distance(transform.position, p.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = p;
            }
        }
        return nearest;
    }

    EnemyTarget FindAllyToHeal()
    {
        EnemyTarget[] allEnemies = FindObjectsByType<EnemyTarget>(FindObjectsSortMode.None);
        foreach (EnemyTarget ally in allEnemies)
        {
            if (ally == this) continue;
            if (ally.currentHP < ally.maxHP)
                return ally;
        }
        return null;
    }

    int GetGridDistanceTo(PlayerMover target)
    {
        Vector3Int a = grid.WorldToGridPosition(transform.position);
        Vector3Int b = grid.WorldToGridPosition(target.transform.position);
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }

    SkillData ChooseBestSkill(PlayerMover target)
    {
        // Prioritas tertinggi: Healing sekutu dengan AoE
        for (int i = 0; i < mySkills.Count; i++)
        {
            SkillData skill = mySkills[i];
            if (skillCooldowns[i] > 0) continue;

            if (skill.isHealingSkill && skill.isAOE && skill.affectsAlliesInAOE)
            {
                EnemyTarget[] allies = FindObjectsByType<EnemyTarget>(FindObjectsSortMode.None);

                foreach (EnemyTarget targetSekutu in allies)
                {
                    if (targetSekutu == this) continue;

                    foreach (EnemyTarget calonKorban in allies)
                    {
                        if (calonKorban == targetSekutu) continue;
                        if (calonKorban.currentHP >= calonKorban.maxHP) continue;

                        float aoeDist = Vector3.Distance(targetSekutu.transform.position, calonKorban.transform.position);
                        if (aoeDist <= skill.aoeRadius)
                        {
                            Debug.Log($"🧠 {enemyName} memilih AoE healing: {skill.Name} dengan target pusat di {targetSekutu.enemyName}");
                            return skill;
                        }
                    }
                }
            }

        }

        int bestIndex = -1;
        int maxDamage = -1;

        for (int i = 0; i < mySkills.Count; i++)
        {
            SkillData skill = mySkills[i];
            if (skillCooldowns[i] > 0) continue;

            bool inRange = (skill.targetType == TargetType.Area || GetGridDistanceTo(target) <= skill.maxRange);
            if (!inRange) continue;

            // DEF AoE
            if (skill.skillType == SkillType.DEF && skill.isAOE)
            {
                Debug.Log($"🧠 {enemyName} memilih skill DEF: {skill.Name}");
                return skill;
            }

            // Damage tertinggi
            int dmg = (int)skill.damageDice;
            if (dmg > maxDamage)
            {
                bestIndex = i;
                maxDamage = dmg;
            }
        }

        if (bestIndex == -1) bestIndex = 0;
        Debug.Log($"🧠 {enemyName} memilih skill: {mySkills[bestIndex].Name}");
        return mySkills[bestIndex];
    }


    void ExecuteSkill(SkillData skill, PlayerMover target)
    {
        int dist = GetGridDistanceTo(target);
        if (skill.skillType == SkillType.DEBUFF && skill.isAOE && skill.targetType == TargetType.Area)
        {
            Debug.Log($"🌫️ {enemyName} menggunakan {skill.Name} ke area sekitar {target.name}!");

            Vector3 center = target.transform.position;
            PlayerMover[] allPlayers = FindObjectsByType<PlayerMover>(FindObjectsSortMode.None);
            foreach (PlayerMover p in allPlayers)
            {
                float aoeDist = Vector3.Distance(p.transform.position, center);
                if (aoeDist <= skill.aoeRadius)
                {
                    int aoeTotalDmg = 0;
                    for (int i = 0; i < skill.repeatHitCount; i++)
                        aoeTotalDmg += RollDice(skill.damageDice);

                    p.TakeDamage(aoeTotalDmg);
                    Debug.Log($"💥 {p.name} terkena AoE {skill.Name}: {aoeTotalDmg} damage");

                    if (skill.applyMoveDebuff && skill.movePointDebuffAmount > 0)
                        p.ApplyMoveDebuff(skill.movePointDebuffAmount);

                    if (skill.causesStun)
                        p.ApplyStun();

                    if (skill.atkDebuffAmount > 0)
                    {
                        p.ApplyAtkDebuff(skill.atkDebuffAmount, this);
                    }
                }
            }

            int aoeDebuffSkillIndex = mySkills.IndexOf(skill);
            if (aoeDebuffSkillIndex >= 0 && skill.cooldown > 0)
                skillCooldowns[aoeDebuffSkillIndex] = skill.cooldown;

            return;
        }

        Debug.Log($"🎯 {enemyName} mengeksekusi skill: {skill.Name}");
        Debug.Log($"📛 Cooldown info: {skill.Name} punya cooldown {skill.cooldown} turn");

        if (skill.isHealingSkill && skill.isAOE && skill.affectsAlliesInAOE)
        {
            Debug.Log($"🌟 {enemyName} menggunakan {skill.Name} untuk menyembuhkan sekutu!");

            Vector3 targetCenterPos = transform.position;
            EnemyTarget pusatTargetSekutu = FindTargetCenterForHealing(skill);
            if (pusatTargetSekutu != null)
                targetCenterPos = pusatTargetSekutu.transform.position;

            EnemyTarget[] allies = FindObjectsByType<EnemyTarget>(FindObjectsSortMode.None);
            foreach (EnemyTarget ally in allies)
            {
                if (ally == this) continue;

                float distance = Vector3.Distance(targetCenterPos, ally.transform.position);
                if (distance <= skill.aoeRadius && ally.currentHP < ally.maxHP)
                {
                    ally.currentHP += skill.healAmount;
                    if (ally.currentHP > ally.maxHP) ally.currentHP = ally.maxHP;

                    Debug.Log($"💚 {enemyName} menyembuhkan {ally.enemyName} sebesar {skill.healAmount} HP. Sekarang: {ally.currentHP}/{ally.maxHP}");
                    ally.ShowFloatingText($"+{skill.healAmount} HP", Color.green);
                }
            }

            int idx = mySkills.IndexOf(skill);
            if (idx >= 0) skillCooldowns[idx] = skill.cooldown;
            return;
        }

        if (skill.isHealingSkill && skill.targetType == TargetType.Ally)
        {
            EnemyTarget ally = FindAllyToHeal();
            if (ally != null)
            {
                ally.currentHP += skill.healAmount;
                if (ally.currentHP > ally.maxHP) ally.currentHP = ally.maxHP;

                Debug.Log($"💚 {enemyName} menggunakan {skill.Name} untuk menyembuhkan {ally.enemyName} sebesar {skill.healAmount}. Sekarang: {ally.currentHP}/{ally.maxHP}");
                ally.ShowFloatingText($"+{skill.healAmount} HP", Color.green);

                int healSkillIndex = mySkills.IndexOf(skill);
                if (skill.cooldown > 0)
                {
                    skillCooldowns[healSkillIndex] = skill.cooldown;
                    Debug.Log($"⏳ {enemyName}: {skill.Name} masuk cooldown selama {skill.cooldown} turn");
                }
                return;
            }
        }

        if (skill.skillType == SkillType.DEF && skill.isAOE && skill.affectsAlliesInAOE)
        {
            EnemyTarget[] allies = FindObjectsByType<EnemyTarget>(FindObjectsSortMode.None);
            foreach (EnemyTarget ally in allies)
            {
                float distance = Vector3.Distance(transform.position, ally.transform.position);
                if (distance <= skill.aoeRadius)
                {
                    ally.bonusRangeAC += 2;
                    ally.acBuffSource = this;
                    ally.debugTotalAC = ally.GetTotalAC();
                    Debug.Log($"🛡️ {enemyName} memberi +2 AC ke {ally.enemyName} selama 1 turn.");
                    ally.ShowFloatingText("+2 AC", Color.yellow);
                }
            }

            int Defindex = mySkills.IndexOf(skill);
            if (skill.cooldown > 0) skillCooldowns[Defindex] = skill.cooldown;

            return;
        }

        if (skill.skillType == SkillType.DEF && skill.targetType == TargetType.Self)
        {
            if (skill.Name == "Kulit Kayu")
            {
                bonusRangeAC += 3;
                acBuffSource = this;
                debugTotalAC = GetTotalAC();
                Debug.Log($"🛡️ {enemyName} memperkuat kulit: +3 AC selama 1 giliran");
                ShowFloatingText("+3 AC", Color.blue);

                currentHP += 5;
                if (currentHP > maxHP) currentHP = maxHP;
                Debug.Log($"🌿 {enemyName} memulihkan 5 HP permanen dari Kulit Kayu.");
                ShowFloatingText("+5 HP", Color.green);
            }

            int defSkillIndex = mySkills.IndexOf(skill);
            if (skill.cooldown > 0) skillCooldowns[defSkillIndex] = skill.cooldown;

            return;
        }

        dist = GetGridDistanceTo(target);
        int bonusAC = 0;

        if (!skill.ignoreRangeACBonus &&
            (skill.attackType == AttackType.Medium || skill.attackType == AttackType.Ranged))
        {
            bonusAC = Mathf.Clamp(dist - skill.idealRange, 0, 99);
        }

        int totalAC = target.GetTotalAC() + bonusAC;
        if (skill.ignoreBaseAC) totalAC = 0;

        int roll = Random.Range(1, 21);
        Debug.Log($"{enemyName} roll D20 = {roll} vs AC {totalAC}");

        bool isCrit = roll == 20;
        int totalDmg = 0;

        if (skill.fiftyFiftyCrit)
        {
            isCrit = Random.value < 0.5f;
            if (isCrit) Debug.Log($"🎲 {enemyName} mendapatkan CRIT dari peluang 50/50!");
        }

        for (int i = 0; i < skill.repeatHitCount; i++)
            totalDmg += RollDice(skill.damageDice);

        if (isCrit)
        {
            int baseDmg = totalDmg;
            totalDmg *= 2;
            Debug.Log($"💥 CRITICAL HIT! Damage awal = {baseDmg}, setelah dikali 2 → {totalDmg}");
        }

        if (isCrit || roll >= totalAC || skill.autoHit)
        {
            target.TakeDamage(totalDmg);
            Debug.Log($"➡ {enemyName} menyerang {target.name}: {totalDmg} damage");
            if (skill.reduceACOnce && skill.reduceACAmount > 0)
            {
                target.ApplyTemporaryACDebuff(skill.reduceACAmount);
                Debug.Log($"🛡️ {target.name} terkena debuff -{skill.reduceACAmount} AC dari {skill.Name}");
                ShowFloatingText("-" + skill.reduceACAmount + " AC", Color.yellow);
            }

            if (skill.causesStun)
            {
                target.ApplyStun();
                Debug.Log($"💫 {target.name} terkena efek STUN dari {skill.Name}");
                target.ShowFloatingText("STUN!", Color.cyan);
            }

            if (skill.atkDebuffAmount > 0)
            {
                target.ApplyAtkDebuff(skill.atkDebuffAmount, this);
            }

            if (skill.applyMoveDebuff && skill.movePointDebuffAmount > 0)
            {
                target.ApplyMoveDebuff(skill.movePointDebuffAmount);
                Debug.Log($"🌀 {enemyName} menurunkan MP {target.name} sebesar {skill.movePointDebuffAmount}");
                target.ShowFloatingText("-" + skill.movePointDebuffAmount + " MP", Color.blue);
            }
        }
        else
        {
            Debug.Log($"❌ {enemyName} meleset menyerang {target.name}");
            target.ShowFloatingText("MISS", Color.cyan);
        }

        int index = mySkills.IndexOf(skill);
        if (skill.cooldown > 0)
        {
            skillCooldowns[index] = skill.cooldown;
            Debug.Log($"⏳ {enemyName}: {skill.Name} masuk cooldown selama {skill.cooldown} turn");
        }
    }

    int RollDice(DiceType type)
    {
        switch (type)
        {
            case DiceType.D4: return Random.Range(1, 5);
            case DiceType.D6: return Random.Range(1, 7);
            case DiceType.D8: return Random.Range(1, 9);
            case DiceType.D10: return Random.Range(1, 11);
            case DiceType.D12: return Random.Range(1, 13);
            default: return 0;
        }
    }

    IEnumerator MoveToStep(Vector3Int step)
    {
        Vector3 start = transform.position;
        Vector3 end = grid.GridToWorldPosition(step);
        float travelPercent = 0f;

        Vector3 direction = (end - start).normalized;

        // SET arah gerakan untuk animasi
        if (animator != null)
        {
            animator.SetFloat("MoveX", direction.x);
            animator.SetFloat("MoveY", direction.y);
            animator.SetBool("Moving", true);
        }

        while (travelPercent < 1f)
        {
            travelPercent += Time.deltaTime * 4f;
            transform.position = Vector3.Lerp(start, end, travelPercent);
            yield return null;
        }

        transform.position = end;

        // STOP animasi setelah sampai
        if (animator != null)
        {
            animator.SetBool("Moving", false);
            animator.SetFloat("MoveX", 0);
            animator.SetFloat("MoveY", -1); // arah default hadap ke bawah
        }

        currentMovePoint--;
        if (currentMovePoint < 0) currentMovePoint = 0;
        Debug.Log($"{enemyName} bergerak. MP tersisa: {currentMovePoint}");
    }

    EnemyTarget FindTargetCenterForHealing(SkillData skill)
    {
        EnemyTarget[] allies = FindObjectsByType<EnemyTarget>(FindObjectsSortMode.None);
        Vector3Int myGrid = grid.WorldToGridPosition(transform.position);

        foreach (EnemyTarget targetSekutu in allies)
        {
            if (targetSekutu == this) continue;

            if (targetSekutu.currentHP >= targetSekutu.maxHP) continue;

            Vector3Int targetGrid = grid.WorldToGridPosition(targetSekutu.transform.position);
            int distanceFromPoslen = Mathf.Abs(myGrid.x - targetGrid.x) + Mathf.Abs(myGrid.y - targetGrid.y);
            if (distanceFromPoslen > skill.maxRange) continue;

            return targetSekutu;
        }

        return null;
    }

    Vector3Int FindAttackPositionAroundTarget(Vector3Int targetGrid, int desiredRange)
    {
        List<Vector3Int> candidates = new List<Vector3Int>();

        // Cari semua posisi yang tepat di sekitar target dengan jarak sesuai skill
        for (int x = -desiredRange; x <= desiredRange; x++)
        {
            for (int y = -desiredRange; y <= desiredRange; y++)
            {
                Vector3Int pos = targetGrid + new Vector3Int(x, y, 0);
                int manhattan = Mathf.Abs(x) + Mathf.Abs(y);

                if (manhattan == desiredRange && grid.IsWalkable(pos) && !grid.IsOccupied(pos))
                    candidates.Add(pos);
            }
        }

        // Pilih posisi terdekat dari posisi musuh
        Vector3Int myGrid = grid.WorldToGridPosition(transform.position);
        candidates.Sort((a, b) =>
            (myGrid - a).sqrMagnitude.CompareTo((myGrid - b).sqrMagnitude)
        );

        return candidates.Count > 0 ? candidates[0] : targetGrid;
    }

    List<Vector3Int> FindPath(Vector3Int start, Vector3Int goal)
    {
        Queue<Vector3Int> frontier = new Queue<Vector3Int>();
        Dictionary<Vector3Int, Vector3Int> cameFrom = new Dictionary<Vector3Int, Vector3Int>();

        frontier.Enqueue(start);
        cameFrom[start] = start;

        Vector3Int[] directions = new Vector3Int[]
        {
            new Vector3Int(1, 0, 0),
            new Vector3Int(-1, 0, 0),
            new Vector3Int(0, 1, 0),
            new Vector3Int(0, -1, 0)
        };

        while (frontier.Count > 0)
        {
            Vector3Int current = frontier.Dequeue();

            if (current == goal)
                break;

            foreach (Vector3Int dir in directions)
            {
                Vector3Int next = current + dir;
                if (!cameFrom.ContainsKey(next) && grid.IsWalkable(next) && !grid.IsOccupied(next))
                {
                    frontier.Enqueue(next);
                    cameFrom[next] = current;
                }
            }
        }

        if (!cameFrom.ContainsKey(goal))
            return null;

        List<Vector3Int> path = new List<Vector3Int>();
        Vector3Int temp = goal;
        while (temp != start)
        {
            path.Add(temp);
            temp = cameFrom[temp];
        }
        path.Reverse();
        return path;
    }

    bool AreAllSkillsInCooldown()
    {
        for (int i = 0; i < mySkills.Count; i++)
        {
            if (skillCooldowns[i] <= 0)
                return false;
        }
        return true;
    }

    void ShowFloatingText(string text, Color color)
    {
        if (floatingText != null)
            if (floatingTextAnchor != null)
                floatingText.ShowText(text, floatingTextAnchor.position, color);
            else
                floatingText.ShowText(text, transform.position + new Vector3(0, 1, 0), color);
    }
    public void SetMarker(bool active)
    {
        Transform marker = transform.Find("FloatingPoint");
        if (marker != null)
            marker.gameObject.SetActive(active);
    }
}