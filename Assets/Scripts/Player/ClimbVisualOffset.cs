using UnityEngine;

public class ClimbVisualOffset : MonoBehaviour
{
    [SerializeField] private Animator ninjaAnimator; // 클라이밍 상태를 판정할 닌자 Animator

    [SerializeField, Min(0f)] private float lowerAmount = 0.3f; // 모델 시각적 하강 최대 거리
    [SerializeField, Range(0f, 1f)] private float lowerAt = 0.80f; // 하강 블렌딩 시작 정규화 시간
    [SerializeField, Range(0f, 1f)] private float restoreBy = 0.98f; // 원래 높이 복귀 완료 정규화 시간

    private const float BlendWidth = 0.06f; // 하강·복귀 전환 구간 폭
    private Vector3 originalLocalPosition; // 초기 로컬 위치 백업

    private void Awake() // 초기 로컬 위치 저장
    {
        originalLocalPosition = transform.localPosition;
    }

    private void LateUpdate() // Climbing 구간 말미에 외형 모델만 아래로 내렸다가 원래 위치로 복구
    {
        float weight = 0f;

        if (ninjaAnimator != null && restoreBy > lowerAt)
        {
            AnimatorStateInfo state = ninjaAnimator.GetCurrentAnimatorStateInfo(0);

            if (state.IsName("Base Layer.Climbing"))
            {
                float time = state.normalizedTime;

                // 붕 뜨는 구간에 들어갈 때 모델을 부드럽게 내림
                float lower = Mathf.InverseLerp(lowerAt, lowerAt + BlendWidth, time);

                // 일어서는 자세에 맞춰 모델을 원래 높이로 돌림
                float restore = 1f - Mathf.InverseLerp(
                    restoreBy - BlendWidth, restoreBy, time
                );

                weight = Mathf.Min(lower, restore);
            }
        }

        // Player와 캡슐은 움직이지 않고, 외형의 높이만 바꿈
        transform.localPosition = originalLocalPosition
                                + Vector3.down * (lowerAmount * weight);
    }

    private void OnDisable() // 비활성화 시 모델 로컬 위치를 원래대로 복구
    {
        transform.localPosition = originalLocalPosition;
    }
}