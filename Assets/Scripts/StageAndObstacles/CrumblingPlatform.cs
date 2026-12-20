using System.Collections;
using UnityEngine;

public class CrumblingPlatform : MonoBehaviour
{
    [SerializeField] private Renderer platformRenderer; // 발판 외형 제어용 렌더러
    [SerializeField] private Collider platformCollider; // 발판 충돌 판정용 콜라이더
    [SerializeField] private Material ghostMaterial; // 고스트 상태 표시용 머티리얼
    [SerializeField, Min(0f)] private float ghostTime = 3f; // 발판 비활성 유지 시간(초)

    private bool isActive; // 붕괴 시퀀스 진행 중 여부

    // 기존 PlayerMovement가 이 함수를 호출
    public void BeginCrumble() //#5 상호작용 환경 // 발판 깜빡임 및 붕괴 코루틴을 시작
    {
        if (isActive || platformRenderer == null ||
            platformCollider == null || ghostMaterial == null)
            return;

        isActive = true;
        StartCoroutine(BlinkThenGhost());
    }

    private IEnumerator BlinkThenGhost() //#5 상호작용 환경 // 깜빡임 후 콜라이더를 꺼 통과시키고 일정 시간 뒤 복구
    {
        Material originalMaterial = platformRenderer.sharedMaterial;

        // 세 번 깜빡이는 동안에는 콜라이더가 켜져 있어서 밟을 수 있음
        for (int i = 0; i < 3; i++)
        {
            platformRenderer.enabled = false;
            yield return new WaitForSeconds(0.5f);

            platformRenderer.enabled = true;
            yield return new WaitForSeconds(0.5f);
        }

        // 모습은 남겨 두되, 콜라이더를 꺼서 아래로 통과함
        platformRenderer.enabled = false;
        platformCollider.enabled = false;

        yield return new WaitForSeconds(ghostTime);


        platformRenderer.sharedMaterial = originalMaterial;
        platformRenderer.enabled = true;
        platformCollider.enabled = true;
        isActive = false;
    }
}