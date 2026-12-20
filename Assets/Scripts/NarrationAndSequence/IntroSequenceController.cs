using System.Collections;
using UnityEngine;

public class IntroSequenceController : MonoBehaviour
{
    [Header("필수 연결")]
    [SerializeField] private PlayerMovement playerMovement; // 인트로 중 조작 잠금 대상 플레이어 이동 스크립트
    [SerializeField] private ThirdPersonCamera thirdPersonCamera; // 인트로 중 외부 제어 전환 대상 카메라
    [SerializeField] private StageTimerHUD stageTimerHUD; // 인트로 종료 후 활성화할 HUD
    [SerializeField] private AudioSource narrationSource; // 인트로 나레이션 재생용 AudioSource
    [SerializeField] private AudioClip introNarrationClip; // 인트로 나레이션 오디오 클립

    [Header("카메라 줌인 설정")]
    [Tooltip("비워두면 플레이어 앞쪽 기준 위치로 자동 계산합니다.")]
    [SerializeField] private Transform introCameraPoint; // 지정 시 사용할 인트로 카메라 목표 지점
    [SerializeField] private Vector3 fallbackOffset = new Vector3(0f, 1.6f, 2.6f); // 목표 지점 미지정 시 플레이어 기준 오프셋
    [SerializeField] private Vector3 lookAtOffset = new Vector3(0f, 1.2f, 0f); // 카메라 시선 보정 오프셋
    [SerializeField, Min(0.1f)] private float zoomDuration = 1.5f; // 카메라 줌인 소요 시간(초)

    [Header("나레이션 설정")]
    [SerializeField, Range(0f, 1f)] private float narrationVolume = 1f; // 인트로 나레이션 볼륨(0~1)
    [SerializeField] private bool allowSkipWithSpace = false; // Space 키로 인트로 스킵 허용 여부

    private void Start() // 시작 시 인트로 연출 코루틴 실행
    {
        StartCoroutine(PlayIntroRoutine());
    }

    private IEnumerator PlayIntroRoutine() // 조작 잠금·나레이션 재생·카메라 줌인·종료 대기 후 HUD 및 조작 활성화
    {
        // 1. 이동 및 카메라 스크립트 잠금
        if (playerMovement != null)
            playerMovement.SetIntroLocked(true);

        if (thirdPersonCamera != null)
            thirdPersonCamera.SetExternalControl(true);

        Transform camTransform = thirdPersonCamera != null
            ? thirdPersonCamera.transform
            : (Camera.main != null ? Camera.main.transform : null);

        Vector3 startPos = camTransform != null ? camTransform.position : Vector3.zero;
        Quaternion startRot = camTransform != null ? camTransform.rotation : Quaternion.identity;

        Vector3 targetPos = GetZoomTargetPosition();
        Vector3 lookTarget = GetLookTargetPosition();
        Quaternion targetRot = lookTarget != Vector3.zero
            ? Quaternion.LookRotation(lookTarget - targetPos)
            : startRot;

        // 2. 시작 나레이션 재생
        if (narrationSource != null && introNarrationClip != null)
        {
            narrationSource.loop = false;
            narrationSource.clip = introNarrationClip;
            narrationSource.volume = narrationVolume;
            narrationSource.Play();
        }

        // 3. 카메라 부드럽게 줌인
        float elapsed = 0f;
        while (elapsed < zoomDuration)
        {
            if (allowSkipWithSpace && Input.GetKeyDown(KeyCode.Space))
                break;

            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / zoomDuration));

            if (camTransform != null)
            {
                camTransform.position = Vector3.Lerp(startPos, targetPos, t);
                camTransform.rotation = Quaternion.Slerp(startRot, targetRot, t);
            }

            yield return null;
        }

        if (camTransform != null)
        {
            camTransform.position = targetPos;
            camTransform.rotation = targetRot;
        }

        // 4. 나레이션이 끝날 때까지 대기
        if (narrationSource != null && introNarrationClip != null)
        {
            while (narrationSource.isPlaying)
            {
                if (allowSkipWithSpace && Input.GetKeyDown(KeyCode.Space))
                {
                    narrationSource.Stop();
                    break;
                }

                yield return null;
            }
        }

        // 5. 카메라 추적 및 플레이어 조작 시작
        if (thirdPersonCamera != null)
        {
            thirdPersonCamera.SyncAnglesFromTransform();
            thirdPersonCamera.SetExternalControl(false);
        }

        if (playerMovement != null)
            playerMovement.SetIntroLocked(false);

        if (stageTimerHUD != null)
            stageTimerHUD.ActivateHUD();

    }

    private Vector3 GetZoomTargetPosition() // 인트로 카메라 줌인 목표 월드 좌표를 계산
    {
        if (introCameraPoint != null)
            return introCameraPoint.position;

        if (playerMovement == null)
            return fallbackOffset;

        Transform playerTf = playerMovement.transform;
        return playerTf.position
             + playerTf.forward * fallbackOffset.z
             + Vector3.up * fallbackOffset.y
             + playerTf.right * fallbackOffset.x;
    }

    private Vector3 GetLookTargetPosition() // 카메라가 바라볼 플레이어 기준 시선 좌표를 계산
    {
        if (playerMovement == null)
            return Vector3.zero;

        return playerMovement.transform.position + lookAtOffset;
    }
}   