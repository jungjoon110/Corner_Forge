using TMPro;
using UnityEngine;

// 골드를 화면에 표시. 골드 방송을 들으면 글씨를 바꾼다.
// 1단계: 골드만. 다음 단계에서 가방/진열대 표시가 추가된다.
public class HudView : MonoBehaviour
{
    public TMP_Text goldText;

    void OnEnable()
    {
        GameEvents.GoldChanged += OnGoldChanged;
    }

    void OnDisable()
    {
        GameEvents.GoldChanged -= OnGoldChanged;
    }

    void OnGoldChanged(int gold)
    {
        goldText.text = gold + " G";
    }
}
