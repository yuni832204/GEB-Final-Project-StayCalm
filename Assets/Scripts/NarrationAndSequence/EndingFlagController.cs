using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class EndingFlagController : MonoBehaviour
{


    [Header("필수 연결")]
    [SerializeField] private PlayerMovement playerMovement; // 엔딩 시 입력 잠금 대상 플레이어 이동 스크립트
    [SerializeField] private ThirdPersonCamera thirdPersonCamera; // 엔딩 시 외부 제어 전환 대상 카메라
    [SerializeField] private AudioSource narrationSource; // 엔딩 나레이션 재생용 AudioSource
    [SerializeField] private AudioClip endingNarrationClip; // 엔딩 나레이션 오디오 클립

    [Header("자막 연결 (선택)")]
    [SerializeField] private GameObject subtitlePanel; // 엔딩 자막 패널 오브젝트
    [SerializeField] private TMP_Text subtitleText; // 엔딩 자막 출력용 텍스트
    [TextArea(2, 4)]
    [SerializeField] private string endingKoreanSubtitle = "정상까지 올라왔군요. 수고했습니다."; // 엔딩 자막 문구

    [Header("페이드 아웃 & 씬 이동")]
    [SerializeField] private Image fadeImage; // 화면 암전용 페이드 이미지
    [SerializeField, Min(0.1f)] private float fadeDuration = 1.5f; // 페이드 아웃 소요 시간(초)
    [SerializeField] private float delayBeforeFade = 0.5f; // 나레이션 종료 후 페이드 시작 전 대기 시간(초)
    [SerializeField] private string mainMenuSceneName = "MainMenu"; // 복귀할 메인 메뉴 씬 이름
    [SerializeField] private string playerTag = "Player"; // 플레이어 판별용 태그

    [Header("나레이션 설정")]
    [SerializeField, Range(0f, 1f)] private float narrationVolume = 1f; // 엔딩 나레이션 볼륨(0~1)
    [SerializeField] private bool stopOtherAudioOnWin = false; // 승리 시 다른 오디오 정지 여부 플래그

    [SerializeField] private GameObject fallSubtitlePanel; // 엔딩 시 숨길 추락 자막 패널

    [SerializeField] private StageTimerHUD stageTimerHUD; // 완주 시 타이머 정지 대상 HUD

    private bool isTriggered; // 엔딩 트리거 중복 실행 방지 플래그

    private void Start() // 페이드 이미지를 투명 및 비활성 상태로 초기화
    {
        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;
            fadeImage.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other) // 플레이어가 정상 깃발 트리거에 진입하면 엔딩 시퀀스 시작
    {
        if (isTriggered || !other.CompareTag(playerTag))
            return;

        isTriggered = true;
        StartCoroutine(PlayEndingRoutine());
    }

    private IEnumerator PlayEndingRoutine() // 타이머 정지·조작 잠금·엔딩 나레이션/자막·페이드 아웃 후 메인 메뉴 로드
    {

        if (stageTimerHUD != null)
            stageTimerHUD.SetTimerRunning(false);

        if (fallSubtitlePanel != null)
            fallSubtitlePanel.SetActive(false);

        // 1. 플레이어 이동 및 카메라 회전 잠금
        if (playerMovement != null)
            playerMovement.SetIntroLocked(true);

        if (thirdPersonCamera != null)
            thirdPersonCamera.SetExternalControl(true);

        // 2. 엔딩 나레이션 & 자막 시작
        if (subtitleText != null)
            subtitleText.text = endingKoreanSubtitle;

        if (subtitlePanel != null)
            subtitlePanel.SetActive(true);
        else if (subtitleText != null)
            subtitleText.gameObject.SetActive(true);

        if (narrationSource != null && endingNarrationClip != null)
        {
            narrationSource.Stop();
            narrationSource.loop = false;
            narrationSource.clip = endingNarrationClip;
            narrationSource.volume = narrationVolume;
            narrationSource.Play();

            // 나레이션이 끝날 때까지 대기
            while (narrationSource.isPlaying)
                yield return null;
        }
        else
        {
            yield return new WaitForSeconds(2f);
        }

        // 자막 숨김
        if (subtitlePanel != null)
            subtitlePanel.SetActive(false);
        else if (subtitleText != null)
            subtitleText.gameObject.SetActive(false);

        if (delayBeforeFade > 0f)
            yield return new WaitForSeconds(delayBeforeFade);

        // 3. 화면 페이드 아웃
        if (fadeImage != null)
        {
            fadeImage.gameObject.SetActive(true);
            float elapsed = 0f;
            Color c = fadeImage.color;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                c.a = Mathf.Clamp01(elapsed / fadeDuration);
                fadeImage.color = c;
                yield return null;
            }

            c.a = 1f;
            fadeImage.color = c;
        }

        // 4. 커서·시간 배속 복구 후 메인메뉴 로드
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(mainMenuSceneName);
    }
}