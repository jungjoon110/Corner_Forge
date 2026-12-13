using UnityEngine;

public class UpgradeController : MonoBehaviour
{
    public int GetNextCost(UpgradeType type)
    {
        GameManager gm = GameManager.instance;
        UpgradeDef upgrade = gm.data.GetUpgrade(type);

        if (upgrade == null)
        {
            return -1;
        }
        return upgrade.GetCost(gm.GetLevel(type));
    }

    public bool IsMaxed(UpgradeType type)
    {
        GameManager gm = GameManager.instance;
        UpgradeDef upgrade = gm.data.GetUpgrade(type);

        if (upgrade == null)
        {
            return true; //데이터가 없어서 강화 불가능이니 최대 레벨로 취급한다.
        }
        return upgrade.IsMaxed(gm.GetLevel(type));
    }

    public bool CanUpgrade(UpgradeType type)
    {
        int cost = GetNextCost(type);
        if (cost < 0)
        {
            return false;
        }
        return GameManager.instance.state.gold >= cost;
    }

    // 강화 시도. 성공하면 true
    public bool TryUpgrade(UpgradeType type)
    {
        if (CanUpgrade(type) == false)
        {
            return false;
        }

        GameManager gm = GameManager.instance;
        if (gm.TrySpendGold(GetNextCost(type)) == false)
        {
            return false;
        }

        int nextLevel = gm.GetLevel(type) + 1;
        gm.state.SetUpgradeLevel(type, nextLevel);
        GameEvents.RaiseUpgradeChanged(type, nextLevel);

        Debug.Log("[강화] " + type + " → Lv" + nextLevel + " (남은 골드 " + gm.state.gold + ")");
        return true;
    }
}
