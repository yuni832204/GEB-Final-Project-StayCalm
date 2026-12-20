using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[Serializable]
public struct SubtitleEntry // 타임스탬프별 자막 데이터 구조체
{
    [Tooltip("나레이션 시작 기준 이 자막이 뜨기 시작할 시간(초)")]
    public float startTime; // 자막 표시 시작 시각(초)

    [TextArea(2, 4)]
    public string koreanText; // 표시할 한국어 자막 문자열
}

public class NarrationSubtitleController : MonoBehaviour
{
    [Header("필수 연결")]
    [SerializeField] private AudioSource narrationSource; // 나레이션 재생 중인 AudioSource
    [SerializeField] private TMP_Text subtitleText; // 자막 출력용 TextMeshPro 텍스트
    [SerializeField] private GameObject subtitlePanel; // 자막 배경 패널 오브젝트

    [Header("자막 리스트 (시간순 정렬 권장)")]
    [SerializeField] private List<SubtitleEntry> subtitles = new List<SubtitleEntry>(); // 시간순 자막 목록

    private AudioClip lastPlayedClip; // 직전에 감지된 나레이션 오디오 클립
    private int currentIndex = -1; // 현재 화면에 출력 중인 자막 인덱스

    private void Awake() // 시작 시 자막 UI 초기화 및 숨김
    {
        ClearSubtitles();
    }

    private void Update() // 나레이션 재생 시간을 기준으로 현재 구간 자막을 갱신
    {
        if (narrationSource == null || subtitleText == null)
            return;

        if (!narrationSource.isPlaying || narrationSource.clip == null)
        {
            if (lastPlayedClip != null)
                ClearSubtitles();

            return;
        }

        if (narrationSource.clip != lastPlayedClip)
        {
            lastPlayedClip = narrationSource.clip;
            currentIndex = -1;
            subtitleText.text = string.Empty;
            SetSubtitleVisible(true);
        }

        float currentTime = narrationSource.time;

        int matchedIndex = -1;
        for (int i = 0; i < subtitles.Count; i++)
        {
            if (currentTime >= subtitles[i].startTime)
                matchedIndex = i;
            else
                break;
        }

        if (matchedIndex >= 0 && matchedIndex != currentIndex)
        {
            currentIndex = matchedIndex;
            subtitleText.text = subtitles[currentIndex].koreanText;
        }
    }

    public void ClearSubtitles() // 자막 상태·텍스트를 초기화하고 UI를 숨김
    {
        currentIndex = -1;
        lastPlayedClip = null;

        if (subtitleText != null)
            subtitleText.text = string.Empty;

        SetSubtitleVisible(false);
    }

    private void SetSubtitleVisible(bool visible) // 자막 패널 및 텍스트 오브젝트의 활성 상태를 설정
    {
        if (subtitlePanel != null)
            subtitlePanel.SetActive(visible);

        if (subtitleText != null)
            subtitleText.gameObject.SetActive(visible);
    }
}