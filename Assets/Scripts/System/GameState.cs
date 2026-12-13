using System.Collections.Generic;
[System.Serializable]
public class ItemCount
{
    public string id;
    public int count;
}
[System.Serializable]
public class GameState
{
    public int gold;

    // 강화 레벨. 칸 번호 = UpgradeType 번호 ([0]=가방, [1]=채집숙련, ... [5]=자율행동)
    public int[] upgradeLevels = new int[System.Enum.GetNames(typeof(UpgradeType)).Length];

    public List<ItemCount> materials = new List<ItemCount>(); //가방 내부 재료 개수
    public List<ItemCount> shelf = new List<ItemCount>(); // 완성품 개수
    public StationType heroStation = StationType.Gather; // 캐릭터가 일하고 있는 위치

    public List<string> hiredWorkers = new List<string>();   // 고용한 동료 id 목록

    public int GetUpgradeLevel(UpgradeType type)
    {
        return upgradeLevels[(int)type];
    }

    public void SetUpgradeLevel(UpgradeType type, int level)
    {
        upgradeLevels[(int)type] = level;
    }

    // list에서 id의 개수 (없으면 0)
    public int GetCount(List<ItemCount> list, string id)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i].id == id)
            {
                return list[i].count;
            }
        }
        return 0;
    }

    // list에서 id의 개수를 amount만큼 더한다.
    public void AddCount(List<ItemCount> list, string id, int amount)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i].id == id)
            {
                list[i].count += amount;
                if (list[i].count < 0)
                {
                    list[i].count = 0;
                }
                return;
            }
        }

        ItemCount newItem = new ItemCount();
        newItem.id = id;
        newItem.count = amount;
        if (newItem.count < 0)
        {
            newItem.count = 0;
        }
        list.Add(newItem);
    }

    // list 전체 개수 합
    public int GetTotal(List<ItemCount> list)
    {
        int total = 0;
        for (int i = 0; i < list.Count; i++)
        {
            total += list[i].count;
        }
        return total;
    }
}
