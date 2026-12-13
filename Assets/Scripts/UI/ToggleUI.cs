using UnityEngine;

// 버튼을 누를 때마다 패널을 켰다 껐다 한다
public class ToggleUI : MonoBehaviour
{
    public GameObject panel;

    // 버튼 OnClick()에 연결
    public void Toggle()
    {
        panel.SetActive(!panel.activeSelf);
    }
}