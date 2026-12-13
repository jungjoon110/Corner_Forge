using TMPro;
using UnityEngine;

// 가방(재료) 개수를 "현재 / 최대"로 표시. 진열대 표시도 선택으로 연결 가능.
public class BagView : MonoBehaviour
{
    public TMP_Text bagText;
    public TMP_Text shelfText;      // 없어도 됨

    void OnEnable()
    {
        GameEvents.InventoryChanged += Refresh;
        GameEvents.UpgradeChanged += OnUpgradeChanged;   // 가방 확장하면 최대치가 바뀜
        GameEvents.DataReloaded += Refresh;

        if (GameManager.instance != null)
        {
            Refresh();
        }
    }

    void OnDisable()
    {
        GameEvents.InventoryChanged -= Refresh;
        GameEvents.UpgradeChanged -= OnUpgradeChanged;
        GameEvents.DataReloaded -= Refresh;
    }

    void OnUpgradeChanged(UpgradeType type, int level)
    {
        Refresh();
    }

    void Refresh()
    {
        GameManager gm = GameManager.instance;
        bagText.text = gm.GetMaterialTotal() + " / " + gm.GetBagSize();

        if (shelfText != null)
        {
            shelfText.text = gm.GetShelfTotal() + " / " + gm.shelfSize;
        }
    }
}
