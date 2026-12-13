using System;
using System.Collections.Generic;


[Serializable]
public class MaterialDef
{
    public string id;
    public string name;
    public int gatherLevel;   // 채집 숙련 레벨이 이 값 이상이면 채집 가능
    public int value;         // 재료 가치
}

[Serializable]
public class CostEntry
{
    public string id;  // 재료
    public int amount; // 필요 수량
}

/// 아이템 JSON 파일
[Serializable]
public class ItemDef
{
    public string id;
    public string name;
    public int CraftLevel;
    public List<CostEntry> costs = new List<CostEntry>();
    public float craftTime;
    public int sellPrice;
}

// 캐릭터 JSON 파일
[Serializable]
public class WorkerDef
{
    public string id;
    public string name;
    public int hireCost;
    public float workSpeed;
    public string station;
}

/// 강화 JSON 파일
[Serializable]
public class UpgradeDef
{
    public string type;       // JsonUtility는 enum을 문자열로 못 읽어서 string으로 받고 로더에서 변환
    public string name;
    public int[] costs;
    public float baseValue;
    public float valuePerLevel;

    [NonSerialized] public UpgradeType parsedType;
    [NonSerialized] public bool isValid;

    public int GetMaxLevel()
    {
        if (costs == null) return 0;
        return costs.Length;
    }
    public bool IsMaxed(int level)
    {
        if (level >= GetMaxLevel()) return true;
        return false;
    }
    public int GetCost(int level)
    {
        if (IsMaxed(level)) return -1;
        return costs[level];
    }

    public float GetValue(int level)
    {
        return baseValue + valuePerLevel * level;
    }

}


[Serializable] public class ItemTable { public List<ItemDef> items; }
[Serializable] public class MaterialTable { public List<MaterialDef> item_Material; }
[Serializable] public class WorkerTable { public List<WorkerDef> Workers; }
[Serializable] public class UpgradeTable { public List<UpgradeDef> upgrade; }
