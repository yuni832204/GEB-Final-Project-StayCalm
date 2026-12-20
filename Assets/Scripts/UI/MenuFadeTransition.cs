using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CanvasGroup))]
public class MenuFadeTransition : MonoBehaviour
{
    [SerializeField] private string playSceneName = "StayCalm"; // 전환할 인게임 씬 이름
    [SerializeField, Min(0.01f)] private float fadeDuration = 0.6f; // 화면 페이드 아웃 소요 시간(초)
    [SerializeField] private AudioSource bgmSource; // 전환 시 정지할 배경음악 오디오 소스

    private CanvasGroup overlay; // 화면 페이드 연출용 CanvasGroup 참조
    private bool isTransitioning; // 중복 씬 전환 방지 플래그

    private void Awake() // 컴포넌트 초기화 및 오버레이 초기 상태 설정
    {
        overlay = GetComponent<CanvasGroup>();
        overlay.alpha = 0f;
        overlay.blocksRaycasts = false;
    }

    public void StartGame() // 게임 시작 버튼 입력 시 BGM 정지 및 페이드 전환 코루틴 시작
    {
        if (isTransitioning)
            return;

        isTransitioning = true;

        if (bgmSource != null)
            bgmSource.Stop();

        StartCoroutine(FadeThenLoad());
    }

    private IEnumerator FadeThenLoad() // 화면을 어둡게 만든 뒤 지정된 게임 씬을 로드
    {

        overlay.blocksRaycasts = true;

        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            overlay.alpha = Mathf.Clamp01(elapsed / fadeDuration);
            yield return null;
        }

        SceneManager.LoadScene(playSceneName);
    }
}
