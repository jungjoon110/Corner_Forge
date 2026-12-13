using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeButtonView : MonoBehaviour
{
    public UpgradeType upgradeType;
    public UpgradeController controller;
    public Button button;
    public TMP_Text label;

    // 켜질 때 방송 구독
    void OnEnable()
    {
        GameEvents.GoldChanged += OnGoldChanged;
        GameEvents.UpgradeChanged += OnUpgradeChanged;
        GameEvents.DataReloaded += Refresh;

        if (GameManager.instance != null)
        {
            Refresh();
        }
    }

    void OnDisable()
    {
        GameEvents.GoldChanged -= OnGoldChanged;
        GameEvents.UpgradeChanged -= OnUpgradeChanged;
        GameEvents.DataReloaded -= Refresh;
    }

    // 방송의 형식(받는 값)에 맞춘 함수들. 받은 값은 안 쓰고 화면만 다시 그린다.
    void OnGoldChanged(int gold)
    {
        Refresh();
    }

    void OnUpgradeChanged(UpgradeType type, int level)
    {
        Refresh();
    }

    // 버튼 글씨와 누를 수 있는지 다시 그리기
    void Refresh()
    {
        GameManager gm = GameManager.instance;
        UpgradeDef upgrade = gm.data.GetUpgrade(upgradeType);

        if (upgrade == null)
        {
            label.text = upgradeType + "\n(데이터 없음)";
            button.interactable = false;
            return;
        }

        int level = gm.GetLevel(upgradeType);
        int maxLevel = upgrade.GetMaxLevel();

        if (controller.IsMaxed(upgradeType))
        {
            label.text = upgrade.name + " Lv" + level + "/" + maxLevel + "\nMAX";
            button.interactable = false;
        }
        else
        {
            label.text = upgrade.name + " Lv" + level + "/" + maxLevel + "\n" + controller.GetNextCost(upgradeType) + " G";
            button.interactable = controller.CanUpgrade(upgradeType);
        }
    }

    // Button의 OnClick()에 연결
    public void OnClickUpgrade()
    {
        controller.TryUpgrade(upgradeType);
    }
}
