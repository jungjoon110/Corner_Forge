using UnityEngine;
using UnityEngine.InputSystem;

// 게임의 "시계". 일정 간격(tickInterval)마다 모든 Station에게 "일해!"라고 알려준다.
// 매 프레임이 아니라 정해진 간격으로 진행하니까, 프레임이 30이든 60이든 같은 속도로 진행된다.
public class TickManager : MonoBehaviour
{
    [Header("씬의 Station 3개 연결 (채집, 제작, 판매)")]
    public Station[] stations;

    [Header("틱 간격 (초)")]
    public float tickInterval = 0.2f;   // 0.2초마다 한 번

    [Header("디버그 배속 (F1로 바꿈)")]
    public float[] debugSpeeds = { 1f, 10f, 60f };
    public int speedIndex = 0;

    float timer;    // 쌓인 시간

    void Update()
    {
        // F1: 배속 바꾸기 (1배 → 10배 → 60배 → 1배 ...)
        if (Keyboard.current.f1Key.wasPressedThisFrame)
        {
            speedIndex++;
            if (speedIndex >= debugSpeeds.Length)
            {
                speedIndex = 0;
            }
            Debug.Log("[배속] x" + debugSpeeds[speedIndex]);
        }

        // 지난 프레임부터 흐른 시간을 쌓는다 (배속 적용)
        timer += Time.deltaTime * debugSpeeds[speedIndex];

        // 쌓인 시간이 틱 간격보다 크면, 그만큼 틱을 실행
        // (60배속이면 한 프레임에 여러 번 실행될 수 있어서 while)
        int safety = 0;
        while (timer >= tickInterval && safety < 1000)
        {
            timer -= tickInterval;
            safety++;

            for (int i = 0; i < stations.Length; i++)
            {
                stations[i].DoTick(tickInterval);
            }
        }
    }
}
