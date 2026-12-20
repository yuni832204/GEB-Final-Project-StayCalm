using TMPro;
using UnityEngine;

public class StageTimerHUD : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject hudRoot; // HUD 전체 루트 오브젝트
    [SerializeField] private TMP_Text stageText; // 현재 스테이지 또는 정상 상태를 표시할 텍스트
    [SerializeField] private TMP_Text timeText; // 경과 시간을 표시할 텍스트

    [Header("Stage Settings")]
    [SerializeField] private int totalStages = 3; // 전체 스테이지 수
    [SerializeField] private int currentStage = 1; // 현재 스테이지 번호
    [SerializeField] private bool isTopReached = false; // 정상 도달 여부

    [Header("Height Check (Auto Stage)")]
    [SerializeField] private Transform playerTransform; // 높이 판정용 플레이어 Transform
    [SerializeField] private float stage2Height = 100f; // 스테이지 2 진입 기준 높이(Y)
    [SerializeField] private float stage3Height = 200f; // 스테이지 3 진입 기준 높이(Y)
    [SerializeField] private float topHeight = 300f; // 정상 판정 기준 높이(Y)



    private float elapsedTime = 0f; // 누적 경과 시간(초)
    private bool isTimerRunning = false; // 타이머 진행 여부

    private void Awake() // HUD 숨김 처리 및 스테이지/시간 UI 초기화
    {
        if (hudRoot != null)
            hudRoot.SetActive(false);

        UpdateStageUI();
        UpdateTimeUI(0f);
    }

    private void Update() // 타이머가 실행 중일 때 시간 갱신 및 플레이어 높이 기반 스테이지 판정
    {
        if (!isTimerRunning) return;

        elapsedTime += Time.deltaTime;
        UpdateTimeUI(elapsedTime);
        CheckCurrentStageByHeight();
    }

    public void ActivateHUD() // HUD를 표시하고 타이머를 시작
    {
        if (hudRoot != null)
            hudRoot.SetActive(true);

        isTimerRunning = true;
    }

    public void SetStage(int stage) // 지정한 스테이지 번호로 갱신하고 정상 상태 해제
    {
        isTopReached = false;
        currentStage = Mathf.Clamp(stage, 1, totalStages);
        UpdateStageUI();
    }


    public void ReachTop() // 정상 도달 상태로 전환하고 스테이지 UI 갱신
    {
        isTopReached = true;
        UpdateStageUI();
    }

    public void SetTimerRunning(bool running) // 타이머 실행/일시정지 상태 설정
    {
        isTimerRunning = running;
    }

    private void CheckCurrentStageByHeight() // 플레이어 Y 좌표를 기준으로 현재 스테이지 또는 정상 도달 여부를 판정
    {
        if (playerTransform == null) return;

        float y = playerTransform.position.y;

        if (y >= topHeight)
        {
            if (!isTopReached)
                ReachTop();
            return;
        }

        int detectedStage = 1;
        if (y >= stage3Height) detectedStage = 3;
        else if (y >= stage2Height) detectedStage = 2;

        if (detectedStage != currentStage || isTopReached)
        {
            SetStage(detectedStage);
        }
    }

    private void UpdateStageUI() // 현재 스테이지 또는 "Top" 문자열을 화면 텍스트에 반영
    {
        if (stageText == null) return;

        if (isTopReached)
            stageText.text = "Top";
        else
            stageText.text = $"Stage {currentStage} / {totalStages}";
    }

    private void UpdateTimeUI(float seconds) // 경과 초를 HH:MM:SS 형식으로 변환해 시간 텍스트에 반영
    {
        int totalSec = Mathf.FloorToInt(seconds);
        int hours = totalSec / 3600;
        int minutes = (totalSec % 3600) / 60;
        int secs = totalSec % 60;

        if (timeText != null)
            timeText.text = $"{hours:00}:{minutes:00}:{secs:00}";
    }
}