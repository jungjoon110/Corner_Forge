using UnityEngine;

// 자율 행동: "자율 행동" 강화를 사면, 주인공이 막혔을 때 일할 수 있는 다른 단계로 스스로 이동한다.
// 아무도 없는 단계 중 일할 수 있는 곳 (빈자리 메우기)
public class HeroAutonomy : MonoBehaviour
{
    [Header("Station 3개 (위에 있을수록 먼저 확인: 판매 → 제작 → 채집 추천)")]
    public Station[] stations;

    void OnEnable()
    {
        GameEvents.StationChanged += CheckHero;              // 어떤 단계가 막히거나 풀리면
        GameEvents.UpgradeChanged += OnUpgradeChanged;       // 자율 행동을 산 순간에도 확인
    }

    void OnDisable()
    {
        GameEvents.StationChanged -= CheckHero;
        GameEvents.UpgradeChanged -= OnUpgradeChanged;
    }

    void OnUpgradeChanged(UpgradeType type, int level)
    {
        CheckHero();
    }

    void CheckHero()
    {
        GameManager gm = GameManager.instance;

        // 자율 행동을 안 샀으면 아무것도 안 함
        if (gm.HasAutonomy() == false)
        {
            return;
        }

        // 주인공이 있는 단계가 막혔나?
        Station heroStation = FindStation(gm.state.heroStation);
        if (heroStation == null || heroStation.isBlocked == false)
        {
            return;     // 잘 일하고 있으면 그대로
        }

        // 1순위: 아무도 없고 + 일할 수 있는 단계
        for (int i = 0; i < stations.Length; i++)
        {
            Station s = stations[i];
            if (s == heroStation)
            {
                continue;
            }
            if (gm.HasHiredWorkerAt(s.type))
            {
                continue;
            }
            if (gm.GetWorkerCountAt(s.type) == 0 && s.CanWork())
            {
                gm.MoveHero(s.type);
                return;
            }
        }

        for (int i = 0; i < stations.Length; i++)
        {
            Station s = stations[i];
            if (s == heroStation)
            {
                continue;
            }
            if (gm.HasHiredWorkerAt(s.type))
            {
                continue;
            }
            if (s.CanWork())
            {
                gm.MoveHero(s.type);
                return;
            }
        }
        // 갈 곳이 없으면 그대로 (전부 막힌 상태)
    }

    // StationType으로 Station 찾기
    Station FindStation(StationType type)
    {
        for (int i = 0; i < stations.Length; i++)
        {
            if (stations[i].type == type)
            {
                return stations[i];
            }
        }
        return null;
    }
}
