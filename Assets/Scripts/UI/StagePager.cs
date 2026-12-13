using UnityEngine;
using UnityEngine.UI;

// ◀ ▶ 화살표로 페이지(재료 수집 / 제작 / 판매)를 넘김

public class StagePager : MonoBehaviour
{
    [Header("페이지 3개 (수집, 제작, 판매)")]
    public GameObject[] pages;

    [Header("화살표 버튼")]
    public Button leftButton;
    public Button rightButton;

    public int currentIndex = 0;

    void Start()
    {
        ShowPage(currentIndex);
    }

    // ◀ 버튼
    public void OnClickLeft()
    {
        ShowPage(currentIndex - 1);
    }

    // ▶ 버튼
    public void OnClickRight()
    {
        ShowPage(currentIndex + 1);
    }

    void ShowPage(int index)
    {
        // 범위 밖 페이지라면 무시
        if (index < 0 || index >= pages.Length)
        {
            return;
        }
        currentIndex = index;

        // 선택한 페이지만 켜고 나머지는 끄기
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(i == currentIndex);
        }

        // 맨 왼쪽이면 ◀ 비활성, 맨 오른쪽이면 ▶ 비활성
        leftButton.interactable = currentIndex > 0;
        rightButton.interactable = currentIndex < pages.Length - 1;
    }
}
