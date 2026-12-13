using System;

// event Action<int> = "int 하나를 받는 함수들의 목록"
//   구독:   GameEvents.GoldChanged += 내함수;
//   구독해제: GameEvents.GoldChanged -= 내함수;
//   방송:   목록에 있는 함수들을 전부 실행
public static class GameEvents
{
    // 골드가 바뀌었을 때
    public static event Action<int> GoldChanged;

    // 강화 레벨이 바뀌었을 때
    public static event Action<UpgradeType, int> UpgradeChanged;

    // JSON을 다시 읽었을 때 (F5)
    public static event Action DataReloaded;

    // 가방이나 진열대 개수가 바뀌었을 때
    public static event Action InventoryChanged;

    // 일꾼 배치가 바뀌었을 때
    public static event Action WorkersChanged;

    // 어떤 단계가 막히거나 풀렸을 때 ("!" 표시용)
    public static event Action StationChanged;


    public static void RaiseGoldChanged(int gold)
    {
        if (GoldChanged != null)
        {
            GoldChanged(gold);
        }
    }

    public static void RaiseUpgradeChanged(UpgradeType type, int level)
    {
        if (UpgradeChanged != null)
        {
            UpgradeChanged(type, level);
        }
    }

    public static void RaiseDataReloaded()
    {
        if (DataReloaded != null)
        {
            DataReloaded();
        }
    }

    public static void RaiseInventoryChanged()
    {
        if (InventoryChanged != null)
        {
            InventoryChanged();
        }
    }

    public static void RaiseWorkersChanged()
    {
        if (WorkersChanged != null)
        {
            WorkersChanged();
        }
    }

    public static void RaiseStationChanged()
    {
        if (StationChanged != null)
        {
            StationChanged();
        }
    }
}
