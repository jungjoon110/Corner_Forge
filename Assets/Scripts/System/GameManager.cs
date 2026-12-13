using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

// 게임 전체를 관리하는 스크립트. 씬에 하나만 둔다.
// - 기획 데이터(GameData)와 플레이 데이터(GameState)를 들고 있다.
// - 골드는 반드시 AddGold / TrySpendGold 로만 바꾼다 → 그래야 방송(GameEvents)이 빠짐없이 나간다.
// 1단계: JSON 읽기 + 골드 + 강화 수치
[DefaultExecutionOrder(-100)]   // 다른 스크립트보다 먼저 Awake 실행 → instance가 먼저 준비됨
public class GameManager : MonoBehaviour
{
    // 다른 스크립트에서 GameManager.instance 로 접근
    public static GameManager instance;

    [Header("데이터 폴더 (StreamingAssets 아래)")]
    public string dataFolder = "Data";
    public int shelfSize = 10; //판매 가능 개수
    public string heroWorkerId = "worker_000";

    [Header("기본 수치")]
    public int startingGold = 0;
    public int defaultBagSize = 10;

    [Header("치트")]
    public int cheatGold = 1000;

    [Header("플레이 중에 펼쳐서 확인")]
    public GameData data;// JSON 데이터
    public GameState state; // 골드, 강화 레벨

    void Awake()
    {
        instance = this;

        LoadData();

        state = new GameState();
        state.gold = startingGold;
    }

    void Start()
    {
        GameEvents.RaiseInventoryChanged();
        GameEvents.RaiseWorkersChanged();
        // UI들이 처음 화면을 그릴 수 있게 현재 골드를 한 번 방송
        GameEvents.RaiseGoldChanged(state.gold);
    }

    void Update()
    {
        // F2: 치트 골드
        if (Keyboard.current.f2Key.wasPressedThisFrame)
        {
            AddGold(cheatGold);
            Debug.Log("[치트] 골드 +" + cheatGold + " → 현재 " + state.gold);
        }

        // F5: JSON 다시 읽기 (게임을 끄지 않고 수치 수정 확인)
        if (Keyboard.current.f5Key.wasPressedThisFrame)
        {
            LoadData();
            GameEvents.RaiseDataReloaded();
            Debug.Log("[데이터] 다시 읽음 (F5)");
        }
    }

    // ─────────────────────────────────
    // 데이터 읽기 + 검사
    // ─────────────────────────────────

    void LoadData()
    {
        List<string> errors = new List<string>();     // 빨간 줄로 띄울 내용
        List<string> warnings = new List<string>();   // 노란 줄로 띄울 내용

        // 폴더 위치: Assets/StreamingAssets/Data
        string folder = Path.Combine(Application.streamingAssetsPath, dataFolder);

        data = new GameData();
        data.Load(folder, errors);
        data.Validate(errors, warnings);

        for (int i = 0; i < errors.Count; i++)
        {
            Debug.LogError("[데이터] " + errors[i]);
        }
        for (int i = 0; i < warnings.Count; i++)
        {
            Debug.LogWarning("[데이터] " + warnings[i]);
        }

        Debug.Log("[데이터] 읽기 완료 - 아이템 " + data.items.Count + "개, 재료 " + data.materials.Count +
                  "개, 일꾼 " + data.workers.Count + "명, 강화 " + data.upgrades.Count +
                  "개 / 에러 " + errors.Count + ", 경고 " + warnings.Count);
    }

    // ─────────────────────────────────
    // 강화 레벨 → 실제 수치
    // ─────────────────────────────────

    public int GetLevel(UpgradeType type)
    {
        return state.GetUpgradeLevel(type);
    }

    // 효과 값 = baseValue + valuePerLevel × 레벨 (데이터가 없으면 0)
    float GetUpgradeValue(UpgradeType type)
    {
        UpgradeDef upgrade = data.GetUpgrade(type);
        if (upgrade == null)
        {
            return 0;
        }
        return upgrade.GetValue(GetLevel(type));
    }

    // 수치형: 값이 곧 칸 수
    public int GetBagSize()
    {
        if (data.GetUpgrade(UpgradeType.BagSize) == null)
        {
            return defaultBagSize;
        }
        return Mathf.RoundToInt(GetUpgradeValue(UpgradeType.BagSize));
    }

    // 레벨형: 레벨 숫자를 그대로 사용
    public int GetGatherLevel()
    {
        return GetLevel(UpgradeType.GatherLevel);
    }

    public int GetCraftLevel()
    {
        return GetLevel(UpgradeType.CraftLevel);
    }

    public bool HasAutonomy()
    {
        return GetLevel(UpgradeType.Autonomy) >= 1;
    }

    // 보너스형: 1 + 값  (값 0.1 → 1.1배)
    public float GetSellMultiplier()
    {
        return 1f + GetUpgradeValue(UpgradeType.SellBonus);
    }

    public float GetWorkSpeedMultiplier()
    {
        return 1f + GetUpgradeValue(UpgradeType.WorkSpeed);
    }

    // ─────────────────────────────────
    // 골드 (바뀌면 방송)
    // ─────────────────────────────────

    public void AddGold(int amount)
    {
        state.gold += amount;
        GameEvents.RaiseGoldChanged(state.gold);
    }

    // 골드 쓰기. 부족하면 false
    public bool TrySpendGold(int amount)
    {
        if (amount < 0)
        {
            return false;
        }
        if (state.gold < amount)
        {
            return false;
        }

        state.gold -= amount;
        GameEvents.RaiseGoldChanged(state.gold);
        return true;
    }

    // ─────────────────────────────────
    // 가방(재료) / 진열대(완성품)
    // ─────────────────────────────────

    public int GetMaterialCount(string materialId)
    {
        return state.GetCount(state.materials, materialId);
    }

    public int GetMaterialTotal()
    {
        return state.GetTotal(state.materials);
    }

    public void AddMaterial(string materialId, int amount)
    {
        state.AddCount(state.materials, materialId, amount);
        GameEvents.RaiseInventoryChanged();
    }

    public int GetShelfTotal()
    {
        return state.GetTotal(state.shelf);
    }

    public void AddShelfItem(string itemId, int amount)
    {
        state.AddCount(state.shelf, itemId, amount);
        GameEvents.RaiseInventoryChanged();
    }

    // ─────────────────────────────────
    // 해금 판정
    // ─────────────────────────────────

    public bool IsMaterialUnlocked(MaterialDef material)
    {
        if (material == null)
        {
            return false;
        }
        return material.gatherLevel <= GetGatherLevel();
    }

    public bool IsItemUnlocked(ItemDef item)
    {
        if (item == null)
        {
            return false;
        }
        if (item.CraftLevel > GetCraftLevel())
        {
            return false;
        }

        for (int i = 0; i < item.costs.Count; i++)
        {
            MaterialDef material = data.GetMaterial(item.costs[i].id);
            if (IsMaterialUnlocked(material) == false)
            {
                return false;
            }
        }
        return true;
    }

    // ─────────────────────────────────
    //  일꾼 배치와 작업 속도
    // ─────────────────────────────────

    public void MoveHero(StationType station)
    {
        if (state.heroStation == station)
        {
            return;
        }
        if (HasHiredWorkerAt(station))
        {
            return;
        }
        state.heroStation = station;
        GameEvents.RaiseWorkersChanged();
        Debug.Log("[배치] 주인공 → " + station);
    }

    public int GetWorkerCountAt(StationType station)
    {
        int count = 0;
        if (IsHeroWorkingAt(station))
        {
            count += 1;
        }
        for (int i = 0; i < state.hiredWorkers.Count; i++)
        {
            WorkerDef worker = data.GetWorker(state.hiredWorkers[i]);
            if (worker != null && worker.station == StationToText(station))
            {
                count += 1;
            }
        }
        return count;
    }

    public float GetWorkSpeedAt(StationType station)
    {
        float speed = 0;

        if (IsHeroWorkingAt(station))
        {
            speed += GetWorkerSpeed(heroWorkerId);
        }
        for (int i = 0; i < state.hiredWorkers.Count; i++)
        {
            WorkerDef worker = data.GetWorker(state.hiredWorkers[i]);
            if (worker != null && worker.station == StationToText(station))
            {
                speed += worker.workSpeed;
            }
        }
        return speed * GetWorkSpeedMultiplier();
    }

    float GetWorkerSpeed(string workerId)
    {
        WorkerDef worker = data.GetWorker(workerId);
        if (worker == null)
        {
            return 1f;
        }
        return worker.workSpeed;
    }

    // StationType → Worker.json의 "station" 글자 (gather / craft / sell)
    public string StationToText(StationType station)
    {
        switch (station)
        {
            case StationType.Gather: return "gather";
            case StationType.Craft: return "craft";
            case StationType.Sell: return "sell";
        }
        return "";
    }

    public bool IsHired(string workerId)
    {
        return state.hiredWorkers.Contains(workerId);
    }

    // 이 단계 담당 동료를 고용했나?
    public bool HasHiredWorkerAt(StationType station)
    {
        for (int i = 0; i < state.hiredWorkers.Count; i++)
        {
            WorkerDef worker = data.GetWorker(state.hiredWorkers[i]);
            if (worker != null && worker.station == StationToText(station))
            {
                return true;
            }
        }
        return false;
    }
    // 동료를 고용한 단계는 동료 담당이라 주인공은 일하지 않는다.
    public bool IsHeroWorkingAt(StationType station)
    {
        if (state.heroStation != station)
        {
            return false;
        }
        if (HasHiredWorkerAt(station))
        {
            return false;
        }
        return true;
    }

    void MoveHeroToFreeStation()
    {
        StationType[] order = { StationType.Gather, StationType.Craft, StationType.Sell };

        for (int i = 0; i < order.Length; i++)
        {
            if (HasHiredWorkerAt(order[i]) == false)
            {
                MoveHero(order[i]);
                return;
            }
        }
    }

    public int GetHireCost(string workerId)
    {
        WorkerDef worker = data.GetWorker(workerId);
        if (worker == null)
        {
            return -1;
        }
        return worker.hireCost;
    }

    public bool CanHire(string workerId)
    {
        int cost = GetHireCost(workerId);
        if (cost < 0) return false;                 // 데이터 없음
        if (workerId == heroWorkerId) return false; // 주인공은 고용 대상 아님
        if (IsHired(workerId)) return false;        // 이미 고용함
        return state.gold >= cost;                  // 골드 충분한가
    }

    public bool TryHire(string workerId)
    {
        if (CanHire(workerId) == false)
        {
            return false;
        }
        if (TrySpendGold(GetHireCost(workerId)) == false)
        {
            return false;
        }

        state.hiredWorkers.Add(workerId);

        // 주인공이 있던 단계에 동료가 왔으면 다른 곳으로 이동
        if (HasHiredWorkerAt(state.heroStation))
        {
            MoveHeroToFreeStation();
        }

        GameEvents.RaiseWorkersChanged();

        Debug.Log("[고용] " + data.GetWorker(workerId).name + " 고용 완료");
        return true;
    }

    // ─────────────────────────────────
    // 디버그 (GameManager 컴포넌트 우클릭 메뉴, 플레이 중에 실행)
    // ─────────────────────────────────

    [ContextMenu("현재 수치 출력")]
    void PrintStats()
    {
        Debug.Log("골드 " + state.gold +
                  " / 가방 " + GetBagSize() + "칸" +
                  " / 채집Lv " + GetGatherLevel() +
                  " / 제작Lv " + GetCraftLevel() +
                  " / 판매 x" + GetSellMultiplier() +
                  " / 속도 x" + GetWorkSpeedMultiplier() +
                  " / 자율행동 " + HasAutonomy());
    }
}
