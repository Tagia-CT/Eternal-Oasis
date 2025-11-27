using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;


public class PlayerMover : MonoBehaviour
{
    public Sprite characterIcon;
    public string characterName;
    public int maxHP = 20;
    public int currentHP = 20;
    public int baseAC = 10;
    private int turnACBonus = 0;
    private bool isReceivingTempACFromAlly = false;
    private Vector3Int acBuffOriginalPosition;
    [SerializeField] public int debugTotalAC;
    public int currentMP;
    private TurnManager turnManager;
    private bool isMyTurn = false;
    private bool SkillThisTurn = false;
    private bool alreadyEndedTurn = false;
    private bool canAcceptInput = false;
    public int maxMovePoint;
    private int currentMovePoint;
    private Vector3Int selectedGrid;
    private bool isTargetSelected = false;
    private bool isMoving = false;
    private List<int> skillCooldowns = new List<int>();
    public float moveSpeed = 2f;
    private SkillData selectedSkill = null;
    private EnemyTarget selectedEnemy = null;
    private PlayerMover selectedAlly = null;
    private bool isSelectingSkill = false;
    private bool isRedirectTarget = false;
    private PlayerMover redirectGuardian = null;
    private bool isProtectingAllies = false;
    public bool hasRedirectEffect;
    private int acDebuffAmount = 0;
    private bool hasTempACDebuff = false;
    public int movePointDebuff = 0;
    private bool hasMoveDebuff = false;
    public int tempAtkDebuffAmount = 0;
    public EnemyTarget atkDebuffSource = null;
    public bool isStunned = false;
    private bool hasExtraAction = false;
    private FloatingTextManager floatingText;
    public Transform floatingTextAnchor;
    public int selectedSkillIndex = -1;
    public List<int> SkillCooldowns => skillCooldowns;
    private bool isWaitingForD20Result = false;
    private bool isWaitingForDamageRoll = false;
    private int pendingD20Roll = 0;
    private int pendingTargetAC = 0;
    private int pendingDamageDiceMax = 0;
    private int pendingDamageHitCount = 0;
    public GridManager grid;
    private static BattleEndUIManager battleUI;
    private float[] keyHoldTime = new float[4];
    private float holdThreshold = 0.4f;
    private bool[] keyHeld = new bool[4];
    private bool[] isShowingDescription = new bool[4];
    private bool[] keyDownFrame = new bool[4];
    private Animator animator;
    public List<SkillData> mySkills = new List<SkillData>();

    void Start()
    {
        animator = transform.Find("karakter")?.GetComponent<Animator>();
        if (animator == null)
            Debug.LogWarning("Animator tidak ditemukan di anak bernama 'Karakter'");
        turnManager = FindAnyObjectByType<TurnManager>();
        currentMovePoint = maxMovePoint;
        selectedGrid = grid.WorldToGridPosition(transform.position);
        floatingText = FindFirstObjectByType<FloatingTextManager>();
        if (battleUI == null)
            battleUI = FindFirstObjectByType<BattleEndUIManager>();
    }

    void Update()
    {
        debugTotalAC = GetTotalAC();

        for (int i = 0; i < 4; i++)
            keyDownFrame[i] = false;

        if (Input.GetKeyDown(KeyCode.Alpha1)) keyDownFrame[0] = true;
        if (Input.GetKeyDown(KeyCode.Alpha2)) keyDownFrame[1] = true;
        if (Input.GetKeyDown(KeyCode.Alpha3)) keyDownFrame[2] = true;
        if (Input.GetKeyDown(KeyCode.Alpha4)) keyDownFrame[3] = true;

        if (isMyTurn && canAcceptInput && Input.GetKeyDown(KeyCode.X) && !isSelectingSkill)
        {
            Debug.Log($"⚙️{name} mengakhiri gilirannya.");
            ClearTargetMarkers();
            turnManager.EndTurn();
            return;
        }

        if (!isMyTurn || isMoving) return;

        if (isWaitingForD20Result && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
        {
            isWaitingForD20Result = false;

            bool isCrit = pendingD20Roll == 20;
            bool isHit = selectedSkill != null && (isCrit || pendingD20Roll >= pendingTargetAC || selectedSkill.autoHit);

            if (!isHit)
            {
                Debug.Log("❌ Serangan meleset.");
                ShowFloatingText("MISS!", Color.cyan);
                ResetSkillAfterUse();
            }
            else
            {
                if (selectedSkill.isAOE)
                {
                    Debug.Log("🎯 AoE mengenai target! Tekan ENTER/SPACE lagi untuk Roll Damage.");
                    isWaitingForDamageRoll = true;
                    pendingDamageDiceMax = GetDiceMaxValue(selectedSkill.damageDice);
                    pendingDamageHitCount = 1; // AoE: roll sekali saja
                    RollUIManager.Instance?.SetDiceTypeLabel(pendingDamageDiceMax);
                }
                else
                {
                    Debug.Log("🎯 Serangan mengenai target! Tekan ENTER/SPACE lagi untuk Roll Damage.");
                    isWaitingForDamageRoll = true;
                    pendingDamageDiceMax = GetDiceMaxValue(selectedSkill.damageDice);
                    pendingDamageHitCount = selectedSkill.repeatHitCount;
                    RollUIManager.Instance?.SetDiceTypeLabel(pendingDamageDiceMax);
                }
            }
            return;
        }

        if (isWaitingForDamageRoll && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
        {
            isWaitingForDamageRoll = false;

            int totalDamage = 0;
            List<int> rollLog = new List<int>();
            int diceMax = pendingDamageDiceMax;
            int hitCount = pendingDamageHitCount;

            void ApplyDamageAfterRoll()
            {
                if (tempAtkDebuffAmount > 0)
                {
                    Debug.Log($"⚠️ Damage dikurangi {tempAtkDebuffAmount} karena debuff -ATK.");
                    ShowFloatingText("-" + tempAtkDebuffAmount + " Damage", Color.blue);
                    totalDamage -= tempAtkDebuffAmount;
                    if (totalDamage < 0) totalDamage = 0;
                }

                if (pendingD20Roll == 20)
                {
                    totalDamage *= 2;
                    Debug.Log("🔥 CRIT! Damage dikalikan 2!");
                    ShowFloatingText("CRIT!", Color.yellow);
                }

                if (selectedSkill.isAOE)
                {
                    Debug.Log($"💥 AoE mengenai area. Total Damage: {totalDamage}");

                    Vector3 center = selectedEnemy.transform.position;
                    int radius = selectedSkill.aoeRadius;

                    foreach (Collider2D hit in Physics2D.OverlapCircleAll(center, radius))
                    {
                        EnemyTarget enemy = hit.GetComponent<EnemyTarget>();
                        PlayerMover ally = hit.GetComponent<PlayerMover>();

                        if (enemy != null)
                        {
                            enemy.TakeDamage(totalDamage, pendingD20Roll == 20, this);

                            if (selectedSkill.applyMoveDebuff && selectedSkill.movePointDebuffAmount > 0)
                                enemy.ApplyMoveDebuff(selectedSkill.movePointDebuffAmount);

                            if (selectedSkill.reduceACOnce)
                                enemy.ApplyTemporaryACDebuff(selectedSkill.acDebuffAmount);

                            if (selectedSkill.causesStun)
                                enemy.ApplyStun();

                            Debug.Log($"➡ {enemy.enemyName} terkena AoE: {totalDamage} damage");
                        }

                        if (selectedSkill.affectsAlliesInAOE && ally != null && ally != this)
                        {
                            ally.TakeDamage(totalDamage);
                            Debug.Log($"⚠ {ally.name} terkena AoE: {totalDamage} damage");
                        }
                    }
                }
                else
                {
                    Debug.Log($"💥 Total Damage: {totalDamage} | Roll: {string.Join(", ", rollLog)}");
                    selectedEnemy.TakeDamage(totalDamage, pendingD20Roll == 20, this);

                    if (selectedSkill.applyMoveDebuff && selectedSkill.movePointDebuffAmount > 0)
                        selectedEnemy.ApplyMoveDebuff(selectedSkill.movePointDebuffAmount);

                    if (selectedSkill.reduceACOnce)
                        selectedEnemy.ApplyTemporaryACDebuff(selectedSkill.acDebuffAmount);

                    if (selectedSkill.causesStun)
                        selectedEnemy.ApplyStun();
                }

                ResetSkillAfterUse();
            }

            // Roll satu per satu dengan delay
            StartCoroutine(RollMultipleDamageDice(diceMax, hitCount, rollLog, 0.6f, (total) =>
            {
                totalDamage = total;
                ApplyDamageAfterRoll();
            }));
            return;
        }

        if (!isWaitingForD20Result && !isWaitingForDamageRoll)
        {
            for (int i = 0; i < 4; i++)
            {
                if (keyDownFrame[i]) SelectSkill(i);
            }
        }
        else
        {
            for (int i = 0; i < 4; i++)
            {
                if (keyDownFrame[i])
                {
                    Debug.Log("⚠️ Tidak bisa mengganti skill saat proses serangan sedang berlangsung.");
                    BattleLogUI.Instance.ShowLog("<color=#FF4444>X Tidak bisa mengganti skill.</color>");
                    break;
                }
            }
        }

        // PEMILIHAN TARGET MUSUH atau SEKUTU
        if (isSelectingSkill && Input.GetMouseButtonDown(0))
        {
            Vector2 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Collider2D hit = Physics2D.OverlapPoint(worldPos);
            if (hit != null)
            {
                // Bersihkan marker lama
                ClearTargetMarkers();

                if (selectedSkill.targetType == TargetType.Ally)
                {
                    PlayerMover ally = hit.GetComponent<PlayerMover>();
                    if (ally != null && ally != this)
                    {
                        selectedAlly = ally;
                        ally.SetMarker(true);
                        Debug.Log($"🎯 Target sekutu dipilih: {ally.name}");
                    }
                }
                else if (selectedSkill.targetType == TargetType.Enemy || selectedSkill.targetType == TargetType.Area)
                {
                    EnemyTarget enemy = hit.GetComponent<EnemyTarget>();
                    if (enemy != null)
                    {
                        selectedEnemy = enemy;
                        enemy.SetMarker(true);
                        Debug.Log($"🎯 Target musuh dipilih: {enemy.enemyName}");
                    }
                }
            }
        }

        if (!isSelectingSkill && Input.GetMouseButtonDown(0))
        {
            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3Int gridPos = grid.WorldToGridPosition(mouseWorld);

            int dx = Mathf.Abs(gridPos.x - selectedGrid.x);
            int dy = Mathf.Abs(gridPos.y - selectedGrid.y);
            int distance = dx + dy;

            if (dx > 0 && dy > 0)
            {
                Debug.Log("Tidak bisa bergerak menyilang! Hanya vertikal atau horizontal.");
                BattleLogUI.Instance.ShowLog("<color=#FF4444>X Tidak bisa bergerak menyilang!</color>");
                return;
            }

            if (distance > currentMovePoint)
            {
                Debug.Log($"Move Point tidak cukup! Jarak: {distance}, Move Point tersedia: {currentMovePoint}");
                BattleLogUI.Instance.ShowLog($"<color=#FF4444>X Move Point tidak cukup!</color>");
                return;
            }

            if (grid.IsWalkable(gridPos) && !IsGridOccupiedByCollider(gridPos))
            {
                selectedGrid = gridPos;
                isTargetSelected = true;
                Debug.Log("Target dipilih: " + gridPos);
            }
            else
            {
                Debug.Log("❌ Tile tidak bisa dipilih (tidak bisa dilewati atau sudah terisi).");
                BattleLogUI.Instance.ShowLog("<color=#FF4444>X Tile tidak bisa dipilih!</color>");
            }
        }

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            if (selectedSkill != null)
            {
                if (selectedSkill.targetType == TargetType.Self)
                {
                    ExecuteSkill();
                    return;
                }

                if (((selectedSkill.targetType == TargetType.Enemy || selectedSkill.targetType == TargetType.Area) && selectedEnemy != null) ||
                    (selectedSkill.targetType == TargetType.Ally && selectedAlly != null))

                {
                    ExecuteSkill();
                    return;
                }

                Debug.LogWarning("❗ Belum memilih target untuk skill ini.");
                BattleLogUI.Instance.ShowLog("<color=#FFD700>! Belum memilih target.</color>");
                return;
            }

            if (isTargetSelected)
            {
                StartCoroutine(MoveToTarget());
                return;
            }
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            if (isSelectingSkill && !isWaitingForD20Result && !isWaitingForDamageRoll)
            {
                Debug.Log($"❌ Skill dibatalkan: {selectedSkill?.Name}");
                ClearTargetMarkers();
                selectedSkill = null;
                selectedSkillIndex = -1;
                selectedEnemy = null;
                selectedAlly = null;
                isSelectingSkill = false;

                PanelSkillUI.Instance?.UpdateSkillPanel(this);
            }
            else if (isSelectingSkill && (isWaitingForD20Result || isWaitingForDamageRoll))
            {
                Debug.Log("⚠️ Tidak bisa membatalkan Skill setelah proses serangan dimulai!");
                BattleLogUI.Instance.ShowLog("<color=#FF4444>X Tidak bisa membatalkan Skill.</color>");
            }
        }
        HandleSkillKeyHold(0, KeyCode.Alpha1);
        HandleSkillKeyHold(1, KeyCode.Alpha2);
        HandleSkillKeyHold(2, KeyCode.Alpha3);
        HandleSkillKeyHold(3, KeyCode.Alpha4);
    }

    public void StartTurn()
    {
        RollUIManager.Instance?.SetDiceTypeLabel(20);
        debugTotalAC = GetTotalAC();
        if (isStunned)
        {
            Debug.Log($"💫 {name} STUN! Melewati giliran ini.");
            isStunned = false;
            FindFirstObjectByType<TurnManager>().EndTurn();
            return;
        }

        for (int i = 0; i < skillCooldowns.Count; i++)
        {
            if (skillCooldowns[i] > 0)
                skillCooldowns[i]--;
                Debug.Log($"Cooldown skill {mySkills[i].Name} berkurang menjadi {skillCooldowns[i]}");

        }

        if (hasMoveDebuff)
        {
            currentMovePoint = maxMovePoint - movePointDebuff;
            currentMP = currentMovePoint;
            currentMovePoint = Mathf.Max(currentMovePoint, 0);
            Debug.Log($"{name}: MP berkurang menjadi {currentMovePoint} karena efek debuff.");
        }
        else
        {
            currentMovePoint = maxMovePoint;
        }
        currentMP = currentMovePoint;

        isMyTurn = true;
        ClearTemporaryACDebuff();
        SkillThisTurn = false;
        alreadyEndedTurn = false;
        canAcceptInput = false;

        EnemyTarget enemy = GetComponent<EnemyTarget>();
        if (enemy != null)
        {
            enemy.ClearTemporaryACDebuff();
        }

        if (isReceivingTempACFromAlly)
        {
            Debug.Log($"⏳ {name}: Bonus AC dari sekutu hilang karena giliran dimulai.");
            turnACBonus = 0;
            isReceivingTempACFromAlly = false;
        }

        turnACBonus = 0;
        StartCoroutine(DelayAcceptInput());

        if (isProtectingAllies)
        {
            foreach (PlayerMover ally in FindObjectsByType<PlayerMover>(FindObjectsSortMode.None))
            {
                if (ally.redirectGuardian == this)
                {
                    ally.isRedirectTarget = false;
                    ally.redirectGuardian = null;
                }
            }

            isProtectingAllies = false;
            Debug.Log($"{name} tidak lagi melindungi siapa pun.");
        }

        isRedirectTarget = false;
        redirectGuardian = null;
        Debug.Log($"⭐ {name} memulai giliran dengan {currentMovePoint} MP.");

        PanelSkillUI.Instance?.UpdateSkillPanel(this);
    }

    IEnumerator DelayAcceptInput()
    {
        yield return null;
        canAcceptInput = true;
    }

    public void EndTurn()
    {
        movePointDebuff = 0;
        hasMoveDebuff = false;
        if (alreadyEndedTurn) return;
        alreadyEndedTurn = true;
        isMyTurn = false;
    }

    public void TakeDamage(int amount)
    {
        if (isRedirectTarget && redirectGuardian != null)
        {
            Debug.Log($"{name} dilindungi! Damage {amount} dialihkan ke {redirectGuardian.name}.");
            ShowFloatingText("Guard" + amount.ToString(), Color.blue);
            redirectGuardian.TakeDamage(amount);
            return;
        }

        currentHP -= amount;
        ShowFloatingText("-" + amount.ToString(), Color.red);
        Debug.Log($"{name} kena {amount} damage. Sisa HP: {currentHP}");

        if (currentHP <= 0)
        {
            Debug.Log($"{name} telah KO!");
            ShowFloatingText("KO!", Color.red);
            gameObject.SetActive(false);

            // Cek apakah semua player sudah KO
            bool semuaKO = true;
            foreach (PlayerMover p in FindObjectsByType<PlayerMover>(FindObjectsSortMode.None))
            {
                if (p != null && p.gameObject.activeSelf && p.currentHP > 0)
                {
                    semuaKO = false;
                    break;
                }
            }

            if (semuaKO && battleUI != null)
            {
                Debug.Log("🔴 Semua Player KO! GAME OVER!");
                battleUI.TampilkanKalah();
            }
        }
    }
    public void ApplyRedirectFrom(PlayerMover guardian)
    {
        redirectGuardian = guardian;
        isRedirectTarget = true;
        Debug.Log($"{name} sekarang dilindungi oleh {guardian.name}.");
        ShowFloatingText("Guarded", Color.blue);
    }

    public void AddAC(int bonus)
    {
        turnACBonus = bonus;
        Debug.Log($"🛡️ {name} mendapat +{bonus} AC selama 1 turn. Total AC sekarang: {GetTotalAC()}");
    }

    public void ApplyTemporaryACDebuff(int amount)
    {
        acDebuffAmount = amount;
        hasTempACDebuff = true;
        Debug.Log($"{name} terkena DEBUFF: -{amount} AC (1 turn)");
        ShowFloatingText("-" + amount + " AC", Color.yellow);
    }

    public void ClearTemporaryACDebuff()
    {
        if (hasTempACDebuff)
        {
            acDebuffAmount = 0;
            hasTempACDebuff = false;
            Debug.Log($"⏳ DEBUFF -AC pada {name} telah hilang.");
        }
    }

    public int GetTotalAC()
    {
        return baseAC + turnACBonus - acDebuffAmount;
    }

    void SelectSkill(int index)
    {
        if (SkillThisTurn && !hasExtraAction)
        {
            Debug.Log("❗ Kamu sudah menggunakan 1 aksi skill di turn ini.");
            BattleLogUI.Instance.ShowLog("<color=#FF4444>X Kamu sudah skill di turn ini.</color>");
            return;
        }

        if (index < mySkills.Count)
        {
            if (skillCooldowns[index] > 0)
            {
                Debug.Log($"Skill {mySkills[index].Name} sedang cooldown! Sisa: {skillCooldowns[index]} turn.");
                BattleLogUI.Instance.ShowLog("<color=#FFD700>! Skill sedang cooldown!</color>");
                return;
            }

            selectedSkill = mySkills[index];
            selectedSkillIndex = index;
            isSelectingSkill = true;
            Debug.Log($"Memilih skill: {selectedSkill.Name}");
            PanelSkillUI.Instance?.UpdateSkillPanel(this);
        }
    }

    public void AssignSkills(List<SkillData> skillList)
    {
        mySkills = skillList;
        skillCooldowns = new List<int>();
        for (int i = 0; i < mySkills.Count; i++)
            skillCooldowns.Add(0);
    }

    void ExecuteSkill()
    {
        if (selectedSkill == null) return;

        // === BUFF, DEF, atau UTILITY ke diri sendiri ===
        if (selectedSkill.targetType == TargetType.Self)
        {
            Debug.Log($"{name} menggunakan {selectedSkill.Name} ke diri sendiri.");

            if (selectedSkill.skillType == SkillType.BUFF)
            {
                currentMovePoint += selectedSkill.extraMovePoint;
                if (selectedSkill.extraMovePoint > 0)
                    Debug.Log($"Move Point bertambah: +{selectedSkill.extraMovePoint}");
                ShowFloatingText("+" + selectedSkill.extraMovePoint + " MP", Color.green);
                if (selectedSkill.extraAction)
                {
                    hasExtraAction = true;
                    SkillThisTurn = false;
                    Debug.Log($"Mendapatkan 1 aksi tambahan!");
                    ShowFloatingText("Extra Action!", Color.cyan);
                }
            }
            else if (selectedSkill.skillType == SkillType.DEF)
            {
                AddAC(4);
                debugTotalAC = GetTotalAC();
                PanelSkillUI.Instance?.UpdateSkillPanel(this);
                Debug.Log($"🛡️ {name} menaikkan AC diri sendiri sebanyak +4!");
                ShowFloatingText("+4 AC", Color.green);
            }
            else if (selectedSkill.skillType == SkillType.UTILITY && selectedSkill.hasRedirectEffect)
            {
                Vector3Int myGrid = grid.WorldToGridPosition(transform.position);
                isProtectingAllies = true;

                foreach (PlayerMover other in FindObjectsByType<PlayerMover>(FindObjectsSortMode.None))
                {
                    if (other == this) continue;
                    Vector3Int otherGrid = grid.WorldToGridPosition(other.transform.position);
                    int redirectDistance = Mathf.Abs(otherGrid.x - myGrid.x) + Mathf.Abs(otherGrid.y - myGrid.y);
                    if (redirectDistance <= 4)
                        other.ApplyRedirectFrom(this);
                }

                Debug.Log($"{name} mengaktifkan efek Transfer Damage ke sekutu radius 4 tile.");
                ShowFloatingText("Redirect Damage!", Color.cyan);
            }

            int cooldownIndex = mySkills.IndexOf(selectedSkill);
            if (cooldownIndex >= 0 && selectedSkill.cooldown > 0)
                skillCooldowns[cooldownIndex] = selectedSkill.cooldown;

            selectedSkill = null;
            selectedSkillIndex = -1;
            selectedEnemy = null;
            selectedAlly = null;
            isSelectingSkill = false;
            PanelSkillUI.Instance?.UpdateSkillPanel(this);

            if (hasExtraAction)
            {
                SkillThisTurn = false;
                hasExtraAction = false;
            }
            else
            {
                SkillThisTurn = true;
            }
            return;
        }

        // === VALIDASI TARGET ===
        bool isAllyTarget = selectedSkill.targetType == TargetType.Ally && selectedAlly != null;
        bool isEnemyTarget = (selectedSkill.targetType == TargetType.Enemy || selectedSkill.targetType == TargetType.Area) && selectedEnemy != null;

        if (!isAllyTarget && !isEnemyTarget)
        {
            Debug.LogWarning("❗ Skill membutuhkan target, tapi belum ada yang dipilih.");
            BattleLogUI.Instance.ShowLog("<color=#FF4444>X Belum memilih target.</color>");
            return;
        }

        // === HITUNG JARAK SESUAI TARGET ===
        int distance = 0;
        if (isEnemyTarget)
        {
            distance = Mathf.Abs((int)(selectedEnemy.transform.position.x - transform.position.x)) +
                    Mathf.Abs((int)(selectedEnemy.transform.position.y - transform.position.y));
        }
        else if (isAllyTarget)
        {
            distance = Mathf.Abs((int)(selectedAlly.transform.position.x - transform.position.x)) +
                    Mathf.Abs((int)(selectedAlly.transform.position.y - transform.position.y));
        }

        if (distance > selectedSkill.maxRange)
        {
            Debug.Log($"❌ Target terlalu jauh! Jarak = {distance}, Maksimum = {selectedSkill.maxRange}");
            BattleLogUI.Instance.ShowLog($"<color=#FFD700>! Target terlalu jauh!</color>");
            return;
        }

        // === DEFENSE KE SEKUTU ===
        if (selectedSkill.skillType == SkillType.DEF && isAllyTarget)
        {
            selectedAlly.ApplyTempACFromAlly(4);
            Debug.Log($"🛡️ {name} memberikan +4 AC ke {selectedAlly.name}.");
            ClearTargetMarkers();
            SkillThisTurn = true;
            int cooldownIndex = mySkills.IndexOf(selectedSkill);
            if (cooldownIndex >= 0 && selectedSkill.cooldown > 0)
                skillCooldowns[cooldownIndex] = selectedSkill.cooldown;
            selectedSkill = null;
            selectedAlly = null;
            isSelectingSkill = false;
            selectedSkillIndex = -1;
            PanelSkillUI.Instance?.UpdateSkillPanel(this);
            return;
        }

        // === AREA ATTACK (pusat = musuh) ===
        if (selectedSkill.targetType == TargetType.Area && selectedSkill.isAOE && selectedEnemy != null)
        {
            Debug.Log($"🎯 {name} bersiap menggunakan {selectedSkill.Name} sebagai AoE");

            distance = Mathf.Abs((int)(selectedEnemy.transform.position.x - transform.position.x)) +
                        Mathf.Abs((int)(selectedEnemy.transform.position.y - transform.position.y));

            int bonusAC = 0;
            if (!selectedSkill.ignoreRangeACBonus &&
                (selectedSkill.attackType == AttackType.Medium || selectedSkill.attackType == AttackType.Ranged))
            {
                bonusAC = Mathf.Clamp(distance - selectedSkill.idealRange, 0, 99);
                Debug.Log(bonusAC > 0 ? $"Bonus AC karena jarak: +{bonusAC}" : "Jarak ideal, tidak ada bonus AC.");
            }

            int totalAC = selectedEnemy.GetTotalAC() + bonusAC;
            if (selectedSkill.ignoreBaseAC) totalAC = 0;

            pendingTargetAC = totalAC;
            pendingD20Roll = Random.Range(1, 21);
            RollUIManager.Instance?.StartRoll(20, pendingD20Roll, 1f, null);
            isWaitingForD20Result = true;
            canAcceptInput = true;

            Debug.Log($"Roll D20 = {pendingD20Roll} vs AC {totalAC}. Tekan ENTER/SPACE untuk lanjut.");
            return;
        }

        // === SERANGAN BIASA KE MUSUH ===
        if (isEnemyTarget)
        {
            Debug.Log($"🎯 {name} menyerang {selectedEnemy.enemyName} dengan {selectedSkill.Name}");

            int bonusAC = 0;
            if (!selectedSkill.ignoreRangeACBonus &&
                (selectedSkill.attackType == AttackType.Medium || selectedSkill.attackType == AttackType.Ranged))
            {
                bonusAC = Mathf.Clamp(distance - selectedSkill.idealRange, 0, 99);
                Debug.Log(bonusAC > 0 ? $"Bonus AC karena jarak: +{bonusAC}" : "Jarak ideal, tidak ada bonus AC.");
            }

            int totalAC = selectedEnemy.GetTotalAC() + bonusAC;
            if (selectedSkill.ignoreBaseAC) totalAC = 0;

            pendingTargetAC = totalAC;
            pendingD20Roll = Random.Range(1, 21);
            RollUIManager.Instance?.StartRoll(20, pendingD20Roll, 1f, null);
            isWaitingForD20Result = true;
            canAcceptInput = true;

            Debug.Log($"Roll D20 = {pendingD20Roll} vs AC {totalAC}. Tekan ENTER/SPACE untuk lanjut.");
            return;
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

    int GetDiceMaxValue(DiceType type)
    {
        switch (type)
        {
            case DiceType.D4: return 4;
            case DiceType.D6: return 6;
            case DiceType.D8: return 8;
            case DiceType.D10: return 10;
            case DiceType.D12: return 12;
            default: return 0;
        }
    }

    public void ApplyTempACFromAlly(int amount)
    {
        turnACBonus += amount;
        isReceivingTempACFromAlly = true;
        acBuffOriginalPosition = grid.WorldToGridPosition(transform.position);
        Debug.Log($"🛡️ {name} mendapat +{amount} AC dari sekutu (sementara, 1 giliran penuh).");
        ShowFloatingText("+" + amount + " AC", Color.blue);
    }

    void HandleSkillKeyHold(int index, KeyCode key)
    {
        if (Input.GetKeyDown(key))
        {
            keyHoldTime[index] = Time.time;
            keyHeld[index] = true;
            isShowingDescription[index] = false;
        }

        if (keyHeld[index] && Input.GetKey(key))
        {
            float duration = Time.time - keyHoldTime[index];
            if (duration >= holdThreshold && !isShowingDescription[index])
            {
                if (index < mySkills.Count)
                {
                    SkillData skill = mySkills[index];
                    PanelSkillUI.Instance?.ShowSkillDescription(skill);
                    isShowingDescription[index] = true;
                }
            }
        }

        if (Input.GetKeyUp(key))
        {
            keyHeld[index] = false;

            if (isShowingDescription[index])
            {
                PanelSkillUI.Instance?.HideSkillDescription();
                isShowingDescription[index] = false;
            }
        }
    }

    IEnumerator MoveToTarget()
    {
        isMoving = true;
        Vector3 start = transform.position;
        Vector3 end = grid.GridToWorldPosition(selectedGrid);
        float travelPercent = 0f;

        Vector3Int startGrid = grid.WorldToGridPosition(start);
        int cost = Mathf.Abs(selectedGrid.x - startGrid.x) + Mathf.Abs(selectedGrid.y - startGrid.y);

        Vector3 direction = (end - start).normalized;
        animator.SetFloat("MoveX", direction.x);
        animator.SetFloat("MoveY", direction.y);
        animator.SetBool("Moving", true);

        while (travelPercent < 1f)
        {
            travelPercent += Time.deltaTime * moveSpeed;
            transform.position = Vector3.Lerp(start, end, travelPercent);
            yield return null;
        }

        animator.SetBool("Moving", false); // Berhenti setelah sampai

        animator.SetFloat("MoveX", 0);
        animator.SetFloat("MoveY", -1);


        transform.position = end;
        if (isReceivingTempACFromAlly)
        {
            Vector3Int newPos = grid.WorldToGridPosition(transform.position);
            if (newPos != acBuffOriginalPosition)
            {
                Debug.Log($"🚶 {name}: Bonus AC dari sekutu hilang karena bergerak.");
                turnACBonus = 0;
                isReceivingTempACFromAlly = false;
            }
        }

        currentMovePoint -= cost;
        currentMP = currentMovePoint;
        Debug.Log($"Karakter berjalan {cost} kotak. Move Point tersisa: {currentMovePoint}");
        isTargetSelected = false;
        isMoving = false;

        PanelSkillUI panel = FindFirstObjectByType<PanelSkillUI>();
        if (panel != null)
        {
            panel.UpdateSkillPanel(this);
        }

        if (currentMovePoint <= 0)
        {
            Debug.Log("Move Point habis. Giliran karakter selesai.");
        }
    }

    public void ApplyMoveDebuff(int amount)
    {
        movePointDebuff = amount;
        hasMoveDebuff = true;
        Debug.Log($"{name} terkena debuff -{amount} MP");
        ShowFloatingText("-" + amount + " MP", Color.blue);
    }

    public void ApplyStun()
    {
        isStunned = true;
        Debug.Log($"{name} terkena efek STUN dan akan skip 1 giliran berikutnya!");
        ShowFloatingText("STUN!", Color.cyan);
    }

    public void ApplyAtkDebuff(int amount, EnemyTarget source)
    {
        tempAtkDebuffAmount = amount;
        atkDebuffSource = source;
        Debug.Log($"{name} terkena debuff: -{amount} ATK dari {source.enemyName} selama 1 giliran.");
        ShowFloatingText("-" + amount + " ATK", Color.blue);
    }

    public void ShowFloatingText(string text, Color color)
    {
        if (floatingText != null)
            if (floatingTextAnchor != null)
                floatingText.ShowText(text, floatingTextAnchor.position, color);
            else
                floatingText.ShowText(text, transform.position + new Vector3(0, 1, 0), color); // fallback
    }

    void ResetSkillAfterUse()
    {
        int index = mySkills.IndexOf(selectedSkill);
        if (index >= 0 && selectedSkill.cooldown > 0)
            skillCooldowns[index] = selectedSkill.cooldown;

        selectedSkill = null;
        selectedEnemy = null;
        selectedAlly = null;
        isSelectingSkill = false;
        selectedSkillIndex = -1;

        if (hasExtraAction)
        {
            SkillThisTurn = false;
            hasExtraAction = false;
        }
        else
        {
            SkillThisTurn = true;
        }

        PanelSkillUI.Instance?.UpdateSkillPanel(this);
    }

    IEnumerator RollMultipleDamageDice(int diceType, int count, List<int> resultList, float interval, System.Action<int> onComplete)
    {
        int total = 0;

        for (int i = 0; i < count; i++)
        {
            int roll = Random.Range(1, diceType + 1);
            resultList.Add(roll);
            total += roll;

            bool isLastRoll = (i == count - 1);

            RollUIManager.Instance.StartRoll(diceType, roll, 0.6f, () =>
            {
                if (isLastRoll)
                    onComplete?.Invoke(total);
            });

            yield return new WaitForSeconds(interval);
        }
    }

    public void SetMarker(bool active)
    {
        Transform marker = transform.Find("FloatingPoint");
        if (marker != null)
            marker.gameObject.SetActive(active);
    }

    private void ClearTargetMarkers()
    {
        foreach (var enemy in FindObjectsByType<EnemyTarget>(FindObjectsSortMode.None))
            enemy.SetMarker(false);

        foreach (var ally in FindObjectsByType<PlayerMover>(FindObjectsSortMode.None))
            ally.SetMarker(false);
    }

    private bool IsGridOccupiedByCollider(Vector3Int gridPos)
    {
        Vector3 worldPos = grid.GridToWorldPosition(gridPos);
        Collider2D hit = Physics2D.OverlapPoint(worldPos);
        return hit != null;
    }

    public void SelectSkillFromUI(int index)
    {
        if (isWaitingForD20Result || isWaitingForDamageRoll)
        {
            Debug.Log("⚠️ Tidak bisa mengganti skill saat proses serangan sedang berlangsung (UI).");
            BattleLogUI.Instance?.ShowLog("<color=#FF4444>X Tidak bisa mengganti skill saat serangan berlangsung.</color>");
            return;
        }

        if (SkillThisTurn && !hasExtraAction)
        {
            Debug.Log("❗ Kamu sudah menggunakan 1 aksi skill di turn ini.");
            BattleLogUI.Instance?.ShowLog("<color=#FF4444>X Kamu sudah skill di turn ini.</color>");
            return;
        }

        if (index < mySkills.Count)
        {
            if (skillCooldowns[index] > 0)
            {
                Debug.Log($"Skill {mySkills[index].Name} sedang cooldown!");
                BattleLogUI.Instance?.ShowLog("<color=#FFD700>! Skill sedang cooldown!</color>");
                return;
            }

            selectedSkill = mySkills[index];
            selectedSkillIndex = index;
            isSelectingSkill = true;

            Debug.Log($"Memilih skill dari UI: {selectedSkill.Name}");
            PanelSkillUI.Instance?.UpdateSkillPanel(this);
        }
    }
}