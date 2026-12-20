using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[RequireComponent(typeof(AudioSource))]
public class FallNarrationController : MonoBehaviour
{
    public enum Category // 추락 나레이션 성격 분류
    {
        Advice,
        Mockery,
        Annoying
    }

    [Serializable]
    public struct NarrationLine // 카테고리·오디오 클립·자막을 묶은 나레이션 항목
    {
        public Category category; // 대사 분류
        public AudioClip clip; // 재생할 나레이션 오디오 클립
        [TextArea(1, 3)] public string koreanSubtitle; // 대응하는 한국어 자막
    }

    [Header("9개 나레이션 데이터")]
    [SerializeField] private List<NarrationLine> lines = new List<NarrationLine>(); // 추락 나레이션 후보 리스트

    [Header("자막 UI 연결 (선택)")]
    [SerializeField] private GameObject subtitlePanel; // 추락 자막 패널 오브젝트
    [SerializeField] private TMP_Text subtitleText; // 추락 자막 출력용 텍스트

    [Header("재생 설정")]
    [SerializeField] private float cooldownSeconds = 4f; // 재발동 제한 쿨다운(초)
    [SerializeField] private bool avoidImmediateRepeat = true; // 직전 대사 연속 재생 방지 여부

    private AudioSource audioSource; // 나레이션 재생용 AudioSource
    private float lastTriggerTime = -999f; // 마지막 재생 시각(unscaledTime)
    private int lastIndex = -1; // 직전에 재생된 나레이션 인덱스
    private float subtitleHideTimer = -1f; // 자막 자동 숨김 남은 시간(초)

    private void Awake() // AudioSource 초기화 및 자막 숨김 처리
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        HideSubtitle();
    }

    private void Update() // 자막 표시 타이머를 감소시키고 만료 시 숨김
    {
        if (subtitleHideTimer > 0f)
        {
            subtitleHideTimer -= Time.deltaTime;
            if (subtitleHideTimer <= 0f)
                HideSubtitle();
        }
    }

    public void PlayRandomFallNarration() // 쿨다운을 통과하면 중복을 피해 랜덤 추락 나레이션과 자막을 재생
    {
        if (lines == null || lines.Count == 0)
            return;

        if (Time.unscaledTime - lastTriggerTime < cooldownSeconds)
            return;

        int index = PickRandomIndex();
        if (index < 0)
            return;

        NarrationLine selected = lines[index];
        if (selected.clip == null)
            return;

        lastTriggerTime = Time.unscaledTime;
        lastIndex = index;

        audioSource.Stop();
        audioSource.clip = selected.clip;
        audioSource.Play();

        ShowSubtitle(selected.koreanSubtitle, selected.clip.length);
    }

    private int PickRandomIndex() // 설정에 따라 직전 인덱스를 피하며 랜덤 나레이션 인덱스를 선택
    {
        if (lines.Count <= 1 || !avoidImmediateRepeat || lastIndex < 0)
            return UnityEngine.Random.Range(0, lines.Count);

        int idx;
        int guard = 0;
        do
        {
            idx = UnityEngine.Random.Range(0, lines.Count);
            guard++;
        } while (idx == lastIndex && guard < 15);

        return idx;
    }

    private void ShowSubtitle(string text, float duration) // 자막 텍스트를 표시하고 유지 타이머를 설정
    {
        if (subtitleText != null)
            subtitleText.text = text;

        if (subtitlePanel != null)
            subtitlePanel.SetActive(true);
        else if (subtitleText != null)
            subtitleText.gameObject.SetActive(true);

        subtitleHideTimer = Mathf.Max(1.5f, duration);
    }

    private void HideSubtitle() // 자막 텍스트를 비우고 패널/오브젝트를 비활성화
    {
        subtitleHideTimer = -1f;

        if (subtitleText != null)
            subtitleText.text = string.Empty;

        if (subtitlePanel != null)
            subtitlePanel.SetActive(false);
        else if (subtitleText != null)
            subtitleText.gameObject.SetActive(false);
    }
}