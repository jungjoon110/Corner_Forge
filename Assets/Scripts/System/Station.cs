using UnityEngine;

// 작업 단계 하나 (채집 / 제작 / 판매). type으로 어떤 일을 할지 정한다.
// 이 오브젝트는 "실제로 일하는 로직"이라 항상 켜져 있어야 한다. (화면 페이지와 분리!)
// TickManager가 일정 간격마다 DoTick()을 불러준다.
public class Station : MonoBehaviour
{
    [Header("어떤 단계인가")]
    public StationType type;

    [Header("작업 시간 (작업 속도 1 기준, 초)")]
    public float gatherTime = 1.5f;     // 재료 1개 줍는 시간
    public float sellTime = 2f;         // 물건 1개 파는 시간
    // 제작 시간은 Item.json의 craftTime을 쓴다

    [Header("상태 (플레이 중에 확인용)")]
    public float progress;              // 지금 작업이 얼마나 진행됐나 (초)
    public bool isBlocked;              // 일 하고 있는가?
    public string blockedReason;        // 일을 멈춘 이유

    // ─────────────────────────────────
    // TickManager가 부르는 함수
    // ─────────────────────────────────

    public void DoTick(float deltaTime)
    {
        GameManager gm = GameManager.instance;
        float speed = gm.GetWorkSpeedAt(type);

        //station에 아무도 없음
        if (speed <= 0)
        {
            SetBlocked(false, "");
            return;
        }

        //일할 사람은 있는데 조건이 안 되면 block
        if (CanWork() == false)
        {
            SetBlocked(true, GetBlockedReason());
            progress = 0;
            return;
        }
        SetBlocked(false, "");

        // 진행도를 쌓고, 작업 시간만큼 쌓이면 작업 1번 완료
        progress += deltaTime * speed;

        float duration = GetDuration();
        while (progress >= duration && CanWork())
        {
            progress -= duration;
            CompleteWork();
            duration = GetDuration();
        }
    }

    // 진행 바 표시용: 0 ~ 1
    public float GetProgressRatio()
    {
        float duration = GetDuration();
        if (duration <= 0)
        {
            return 0;
        }
        return Mathf.Clamp01(progress / duration);
    }

    // 막힘 상태가 바뀔 때만 방송 (매 틱마다 방송하면 낭비)
    void SetBlocked(bool blocked, string reason)
    {
        if (isBlocked == blocked && blockedReason == reason)
        {
            return;
        }
        isBlocked = blocked;
        blockedReason = reason;
        GameEvents.RaiseStationChanged();
    }

    // ─────────────────────────────────
    // type에 따라 나눠주는 함수들 (switch)
    // ─────────────────────────────────

    public bool CanWork()
    {
        switch (type)
        {
            case StationType.Gather: return CanGather();
            case StationType.Craft: return CanCraft();
            case StationType.Sell: return CanSell();
        }
        return false;
    }

    float GetDuration()
    {
        switch (type)
        {
            case StationType.Gather:
                return gatherTime;

            case StationType.Craft:
                ItemDef item = PickCraftItem();
                if (item == null)
                {
                    return 1f;
                }
                return item.craftTime;

            case StationType.Sell:
                return sellTime;
        }
        return 1f;
    }

    void CompleteWork()
    {
        switch (type)
        {
            case StationType.Gather: Gather(); break;
            case StationType.Craft: Craft(); break;
            case StationType.Sell: Sell(); break;
        }
    }

    string GetBlockedReason() // 게임이 진행되지 않는 이유 출력
    {
        GameManager gm = GameManager.instance;
        switch (type)
        {
            case StationType.Gather:
                return "";

            case StationType.Craft:
                if (gm.GetShelfTotal() >= gm.shelfSize)
                {
                    return "";
                }
                return "";

            case StationType.Sell:
                return "";
        }
        return "";
    }

    // ─────────────────────────────────
    // 채집
    // ─────────────────────────────────

    bool CanGather()
    {
        GameManager gm = GameManager.instance;
        if (gm.GetMaterialTotal() >= gm.GetBagSize())
        {
            return false;   // 가방 꽉 참
        }
        return PickGatherMaterial() != null;
    }

    void Gather()
    {
        string materialId = PickGatherMaterial();
        if (materialId != null)
        {
            GameManager.instance.AddMaterial(materialId, 1);
        }
    }

    // 무엇을 주울까?
    // 목표 아이템(지금 만들 수 있는 가장 비싼 것)에 가장 부족한 재료를 줍는다.
    // 목표가 없으면 해금된 재료 중 아무거나.
    string PickGatherMaterial()
    {
        GameManager gm = GameManager.instance;
        ItemDef target = GetTargetItem();

        if (target != null)
        {
            string bestId = null;
            float bestRatio = 999999f;

            for (int i = 0; i < target.costs.Count; i++)
            {
                CostEntry cost = target.costs[i];
                // 보유량 / 필요량 이 가장 낮은 재료 = 가장 부족한 재료
                float ratio = (float)gm.GetMaterialCount(cost.id) / cost.amount;
                if (ratio < bestRatio)
                {
                    bestRatio = ratio;
                    bestId = cost.id;
                }
            }
            return bestId;
        }

        // 목표가 없을 때: 해금된 재료 중 랜덤
        int unlockedCount = 0;
        for (int i = 0; i < gm.data.materials.Count; i++)
        {
            if (gm.IsMaterialUnlocked(gm.data.materials[i]))
            {
                unlockedCount++;
            }
        }
        if (unlockedCount == 0)
        {
            return null;
        }

        int pick = Random.Range(0, unlockedCount);
        for (int i = 0; i < gm.data.materials.Count; i++)
        {
            if (gm.IsMaterialUnlocked(gm.data.materials[i]))
            {
                if (pick == 0)
                {
                    return gm.data.materials[i].id;
                }
                pick--;
            }
        }
        return null;
    }

    // ─────────────────────────────────
    // 제작
    // ─────────────────────────────────

    bool CanCraft()
    {
        GameManager gm = GameManager.instance;
        if (gm.GetShelfTotal() >= gm.shelfSize)
        {
            return false;   // 진열대 꽉 참
        }
        return PickCraftItem() != null;
    }

    void Craft()
    {
        ItemDef item = PickCraftItem();
        if (item == null)
        {
            return;
        }

        GameManager gm = GameManager.instance;
        for (int i = 0; i < item.costs.Count; i++)
        {
            gm.AddMaterial(item.costs[i].id, -item.costs[i].amount);   // 재료 빼기
        }
        gm.AddShelfItem(item.id, 1);                                    // 진열대에 추가
    }

    // 목표 아이템 = 해금된 아이템 중 가장 비싼 것
    ItemDef GetTargetItem()
    {
        GameManager gm = GameManager.instance;
        ItemDef best = null;

        for (int i = 0; i < gm.data.items.Count; i++)
        {
            ItemDef item = gm.data.items[i];
            if (gm.IsItemUnlocked(item) == false)
            {
                continue;
            }
            if (best == null || item.sellPrice > best.sellPrice)
            {
                best = item;
            }
        }
        return best;
    }

    // 무엇을 만들까?
    // 1) 목표 아이템(가장 비싼 것)을 만들 수 있으면 그걸 만든다.
    // 2) 못 만들면, 목표에 필요한 재료는 "예약"해두고 남은 재료로 만들 수 있는 것 중 가장 비싼 걸 만든다.
    //    → 싼 아이템이 비싼 아이템 재료를 계속 뺏어가는 걸 막는다.
    ItemDef PickCraftItem()
    {
        GameManager gm = GameManager.instance;
        ItemDef target = GetTargetItem();
        if (target == null)
        {
            return null;
        }

        if (HasMaterials(target, null))
        {
            return target;
        }

        ItemDef best = null;
        for (int i = 0; i < gm.data.items.Count; i++)
        {
            ItemDef item = gm.data.items[i];
            if (item == target)
            {
                continue;
            }
            if (gm.IsItemUnlocked(item) == false)
            {
                continue;
            }
            if (HasMaterials(item, target) == false)
            {
                continue;
            }
            if (best == null || item.sellPrice > best.sellPrice)
            {
                best = item;
            }
        }
        return best;
    }

    // item을 만들 재료가 있나? reserved가 있으면 그 아이템에 필요한 재료는 빼고 계산한다.
    bool HasMaterials(ItemDef item, ItemDef reserved)
    {
        GameManager gm = GameManager.instance;

        for (int i = 0; i < item.costs.Count; i++)
        {
            CostEntry cost = item.costs[i];
            int have = gm.GetMaterialCount(cost.id);

            if (reserved != null)
            {
                have -= GetCostAmount(reserved, cost.id);   // 예약분 빼기
            }

            if (have < cost.amount)
            {
                return false;
            }
        }
        return true;
    }

    // item의 재료 목록에서 materialId가 몇 개 필요한지 (없으면 0)
    int GetCostAmount(ItemDef item, string materialId)
    {
        for (int i = 0; i < item.costs.Count; i++)
        {
            if (item.costs[i].id == materialId)
            {
                return item.costs[i].amount;
            }
        }
        return 0;
    }

    // ─────────────────────────────────
    // 판매
    // ─────────────────────────────────

    bool CanSell()
    {
        return GameManager.instance.GetShelfTotal() > 0;
    }

    // 진열대에서 가장 비싼 물건부터 하나 판다
    void Sell()
    {
        GameManager gm = GameManager.instance;
        ItemDef best = null;

        for (int i = 0; i < gm.state.shelf.Count; i++)
        {
            ItemCount stack = gm.state.shelf[i];
            if (stack.count <= 0)
            {
                continue;
            }
            ItemDef item = gm.data.GetItem(stack.id);
            if (item == null)
            {
                continue;
            }
            if (best == null || item.sellPrice > best.sellPrice)
            {
                best = item;
            }
        }

        if (best == null)
        {
            return;
        }

        gm.AddShelfItem(best.id, -1);
        int price = Mathf.RoundToInt(best.sellPrice * gm.GetSellMultiplier());
        gm.AddGold(price);
    }
}
