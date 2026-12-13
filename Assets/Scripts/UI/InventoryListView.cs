using TMPro;
using UnityEngine;

// 가방(재료) 또는 진열대(완성품) 목록을 보여주는 패널.
public class InventoryListView : MonoBehaviour
{
    [Header("무엇을 보여줄까 (체크 = 진열대, 해제 = 가방)")]
    public bool showShelf;

    [Header("화면 요소")]
    public TMP_Text titleText;
    public TMP_Text[] rows;

    void OnEnable()
    {
        GameEvents.InventoryChanged += Refresh; 
        GameEvents.UpgradeChanged += OnUpgradeChanged;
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
        if (showShelf)
        {
            ShowShelf();
        }
        else
        {
            ShowBag();
        }
    }

    // 가방: Item_Material.json 순서대로 한 줄씩
    void ShowBag()
    {
        GameManager gm = GameManager.instance;

        if (titleText != null)
        {
            titleText.text = "가방  " + gm.GetMaterialTotal() + " / " + gm.GetBagSize();
        }

        for (int i = 0; i < rows.Length; i++)
        {
            // JSON에 있는 개수보다 줄이 많으면 남는 줄은 끈다
            if (i >= gm.data.materials.Count)
            {
                rows[i].gameObject.SetActive(false);
                continue;
            }
            rows[i].gameObject.SetActive(true);

            MaterialDef material = gm.data.materials[i];
            if (gm.IsMaterialUnlocked(material))
            {
                rows[i].text = material.name + "  x " + gm.GetMaterialCount(material.id);
            }
            else
            {
                rows[i].text = "??? (채집 숙련 " + material.gatherLevel + " 필요)";
            }
        }
    }

    // 진열대: Item.json 순서대로 한 줄씩
    void ShowShelf()
    {
        GameManager gm = GameManager.instance;

        if (titleText != null)
        {
            titleText.text = "진열대  " + gm.GetShelfTotal() + " / " + gm.shelfSize;
        }

        for (int i = 0; i < rows.Length; i++)
        {
            if (i >= gm.data.items.Count)
            {
                rows[i].gameObject.SetActive(false);
                continue;
            }
            rows[i].gameObject.SetActive(true);

            ItemDef item = gm.data.items[i];
            if (gm.IsItemUnlocked(item))
            {
                int count = gm.state.GetCount(gm.state.shelf, item.id);
                rows[i].text = item.name + "  x " + count + "  (" + item.sellPrice + "G)";
            }
            else
            {
                rows[i].text = "??? (잠김)";
            }
        }
    }
}
