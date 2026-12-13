using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StageView : MonoBehaviour
{
    [Header("연결할 Station (Systems 쪽에 있는 로직)")]
    public Station station;

    [Header("화면 요소 (이 페이지 안의 오브젝트)")]
    public GameObject character;        // 캐릭터 이미지
    public GameObject companion;        // 해당 단계 캐릭터 이미지
    public GameObject blockedIcon;      // "!" 말풍선
    public TMP_Text blockedText;        // 말풍선 안 글씨 (없어도 됨)
    public GameObject workHereButton;   // "여기서 일하기" 버튼
    public Image progressFill;          // 진행 바 (없어도 됨, Image Type = Filled)

    void OnEnable()
    {
        GameEvents.WorkersChanged += Refresh;
        GameEvents.StationChanged += Refresh;

        if (GameManager.instance != null)
        {
            Refresh();
        }
    }

    void OnDisable()
    {
        GameEvents.WorkersChanged -= Refresh;
        GameEvents.StationChanged -= Refresh;
    }

    // 진행 바는 매 프레임 조금씩 차니까 Update에서 갱신
    void Update()
    {
        if (progressFill != null)
        {
            progressFill.fillAmount = station.GetProgressRatio();
        }
    }

    void Refresh()
    {
        GameManager gm = GameManager.instance;
        bool someoneWorking = gm.GetWorkerCountAt(station.type) > 0;

        character.SetActive(gm.IsHeroWorkingAt(station.type));   // 주인공이 여기 있으면
        if (companion != null)
        {
            companion.SetActive(gm.HasHiredWorkerAt(station.type));  // 이 단계 동료를 고용했으면
        }

        blockedIcon.SetActive(someoneWorking && station.isBlocked);
        if (blockedText != null)
        {
            blockedText.text = station.blockedReason;
        }

        // 주인공이 이미 여기 있으면 버튼 숨기기
        workHereButton.SetActive(gm.state.heroStation != station.type && gm.HasHiredWorkerAt(station.type)==false);

        if (progressFill != null)
        {
            progressFill.gameObject.SetActive(someoneWorking);
        }
    }

    // "여기서 일하기" 버튼 OnClick()에 연결
    public void OnClickWorkHere()
    {
        GameManager.instance.MoveHero(station.type);
    }
}
