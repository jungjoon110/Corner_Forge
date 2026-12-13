using System.Collections.Generic;
using System.IO;
using UnityEngine;


// 순서: Load() 로 읽기 → Validate() 로 검사 → GetItem / GetMaterial ... 로 찾기
[System.Serializable]
public class GameData
{
    // JSON 파일 이름
    public const string ItemFile = "Item.json";
    public const string MaterialFile = "Item_Material.json";
    public const string WorkerFile = "Worker.json";
    public const string UpgradeFile = "Upgrade.json";

    // 읽은 데이터
    public List<ItemDef> items = new List<ItemDef>();
    public List<MaterialDef> materials = new List<MaterialDef>();
    public List<WorkerDef> workers = new List<WorkerDef>();
    public List<UpgradeDef> upgrades = new List<UpgradeDef>();



    // 폴더에서 JSON 4개를 읽는다.
    public void Load(string folder, List<string> errors)
    {
        // 아이템
        string itemJson = ReadFile(folder, ItemFile, errors);
        if (itemJson != null)
        {
            ItemTable itemTable = null;
            try
            {
                itemTable = JsonUtility.FromJson<ItemTable>(itemJson);
            }
            catch (System.Exception e)
            {
                errors.Add("[" + ItemFile + "] JSON 문법 오류: " + e.Message);
            }

            if (itemTable != null)
            {
                if (itemTable.items == null)
                {
                    errors.Add("[" + ItemFile + "] \"items\" 키를 못 찾음 (철자/대소문자 확인)");
                }
                else
                {
                    items = itemTable.items;
                }
            }
        }

        // 재료
        string materialJson = ReadFile(folder, MaterialFile, errors);
        if (materialJson != null)
        {
            MaterialTable materialTable = null;
            try
            {
                materialTable = JsonUtility.FromJson<MaterialTable>(materialJson);
            }
            catch (System.Exception e)
            {
                errors.Add("[" + MaterialFile + "] JSON 문법 오류: " + e.Message);
            }

            if (materialTable != null)
            {
                if (materialTable.item_Material == null)
                {
                    errors.Add("[" + MaterialFile + "] \"item_Material\" 키를 못 찾음");
                }
                else
                {
                    materials = materialTable.item_Material;
                }
            }
        }

        // 캐릭터
        string workerJson = ReadFile(folder, WorkerFile, errors);
        if (workerJson != null)
        {
            WorkerTable workerTable = null;
            try
            {
                workerTable = JsonUtility.FromJson<WorkerTable>(workerJson);
            }
            catch (System.Exception e)
            {
                errors.Add("[" + WorkerFile + "] JSON 문법 오류: " + e.Message);
            }

            if (workerTable != null)
            {
                if (workerTable.Workers == null)
                {
                    errors.Add("[" + WorkerFile + "] \"Workers\" 키를 못 찾음");
                }
                else
                {
                    workers = workerTable.Workers;
                }
            }
        }

        // 스킬
        string upgradeJson = ReadFile(folder, UpgradeFile, errors);
        if (upgradeJson != null)
        {
            UpgradeTable upgradeTable = null;
            try
            {
                upgradeTable = JsonUtility.FromJson<UpgradeTable>(upgradeJson);
            }
            catch (System.Exception e)
            {
                errors.Add("[" + UpgradeFile + "] JSON 문법 오류: " + e.Message);
            }

            if (upgradeTable != null)
            {
                if (upgradeTable.upgrade == null)
                {
                    errors.Add("[" + UpgradeFile + "] \"upgrade\" 키를 못 찾음");
                }
                else
                {
                    upgrades = upgradeTable.upgrade;
                }
            }
        }

        // 강화 "type" 글자 → UpgradeType 으로 바꾸기
        // (JsonUtility는 enum을 글자로 못 읽어서 직접 변환)
        for (int i = 0; i < upgrades.Count; i++)
        {
            UpgradeDef u = upgrades[i];
            u.isValid = System.Enum.TryParse(u.type, out u.parsedType);

            if (u.isValid == false)
            {
                errors.Add("[" + UpgradeFile + "] 알 수 없는 type \"" + u.type + "\"");
            }
        }
    }

    // 파일을 글자로 읽어오기. 파일이 없으면 null
    string ReadFile(string folder, string fileName, List<string> errors)
    {
        string path = Path.Combine(folder, fileName);

        if (File.Exists(path) == false)
        {
            errors.Add("[" + fileName + "] 파일이 없음: " + path);
            return null;
        }

        return File.ReadAllText(path);
    }

    // ─────────────────────────────────
    // 찾기 (id로 검색, 못 찾으면 null)
    // ─────────────────────────────────

    public ItemDef GetItem(string id)
    {
        for (int i = 0; i < items.Count; i++)
        {
            if (items[i].id == id)
            {
                return items[i];
            }
        }
        return null;
    }

    public MaterialDef GetMaterial(string id)
    {
        for (int i = 0; i < materials.Count; i++)
        {
            if (materials[i].id == id)
            {
                return materials[i];
            }
        }
        return null;
    }

    public WorkerDef GetWorker(string id)
    {
        for (int i = 0; i < workers.Count; i++)
        {
            if (workers[i].id == id)
            {
                return workers[i];
            }
        }
        return null;
    }

    public UpgradeDef GetUpgrade(UpgradeType type)
    {
        for (int i = 0; i < upgrades.Count; i++)
        {
            if (upgrades[i].isValid && upgrades[i].parsedType == type)
            {
                return upgrades[i];
            }
        }
        return null;
    }

}
