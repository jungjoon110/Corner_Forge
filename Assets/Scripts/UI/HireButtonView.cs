using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 고용 버튼 하나에 붙이는 스크립트. (강화 버튼과 같은 구조)
// 1) Worker Id(예: worker_001), Button, Label 을 인스펙터에서 연결
// 2) Button 컴포넌트의 OnClick()에 이 스크립트의 OnClickHire 를 연결
public class HireButtonView : MonoBehaviour
{
    public string workerId;     // Worker.json의 id
    public Button button;
    public TMP_Text label;

    void OnEnable()
    {
        GameEvents.GoldChanged += OnGoldChanged;     // 골드가 바뀌면 → 살 수 있는지 달라짐
        GameEvents.WorkersChanged += Refresh;        // 고용하면 → "고용 완료"로
        GameEvents.DataReloaded += Refresh;          // F5 → 비용이 바뀌었을 수 있음

        if (GameManager.instance != null)
        {
            Refresh();
        }
    }

    void OnDisable()
    {
        GameEvents.GoldChanged -= OnGoldChanged;
        GameEvents.WorkersChanged -= Refresh;
        GameEvents.DataReloaded -= Refresh;
    }

    void OnGoldChanged(int gold)
    {
        Refresh();
    }

    void Refresh()
    {
        GameManager gm = GameManager.instance;
        WorkerDef worker = gm.data.GetWorker(workerId);

        if (worker == null)
        {
            label.text = workerId + "\n(데이터 없음)";
            button.interactable = false;
            return;
        }

        if (gm.IsHired(workerId))
        {
            label.text = worker.name + "\n고용 완료";
            button.interactable = false;
            return;
        }

        label.text = worker.name + " 고용\n" + worker.hireCost + " G";
        button.interactable = gm.CanHire(workerId);
    }

    // Button의 OnClick()에 연결
    public void OnClickHire()
    {
        GameManager.instance.TryHire(workerId);
    }
}
