using UnityEngine;

[RequireComponent(typeof(Animator))]
public class ClimbHandIK : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float handsOff = 0.75f; // 클라이밍 애니메이션에서 손을 떼기 시작하는 정규화 시간

    private Animator animator; // IK를 적용할 Animator 컴포넌트 참조
    private Vector3 leftGrip; // 왼손 IK 목표 월드 좌표
    private Vector3 rightGrip; // 오른손 IK 목표 월드 좌표
    private float handsOn; // 손을 붙이기 시작하는 정규화 시간
    private bool hasGrip; // 유효한 손잡기 좌표 설정 여부

    private void Awake() // Animator 컴포넌트 참조 초기화
    {
        animator = GetComponent<Animator>();
    }

    public void SetGrip(Vector3 left, Vector3 right, float startTime) // 양손 IK 좌표와 시작 시점을 설정하고 IK 활성화
    {
        leftGrip = left;
        rightGrip = right;
        handsOn = startTime;
        hasGrip = true;
    }

    public void ClearGrip() // 손잡기 IK 상태를 해제
    {
        hasGrip = false;
    }

    private void OnAnimatorIK(int layerIndex) // Base Layer의 Climbing 애니메이션 구간 동안 양손 위치 IK 가중치와 좌표를 적용
    {
        if (layerIndex != 0)
            return;

        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
        float time = state.normalizedTime;
        float weight = 0f;

        if (hasGrip && state.IsName("Base Layer.Climbing"))
        {
            // 턱을 짚을 즈음 손을 붙이고, 턱을 놓을 즈음 부드럽게 품
            float attach = Mathf.InverseLerp(handsOn - 0.06f, handsOn, time);
            float release = 1f - Mathf.InverseLerp(handsOff, handsOff + 0.08f, time);
            weight = attach * release;
        }

        animator.SetIKPositionWeight(AvatarIKGoal.LeftHand, weight);
        animator.SetIKPositionWeight(AvatarIKGoal.RightHand, weight);
        animator.SetIKPosition(AvatarIKGoal.LeftHand, leftGrip);
        animator.SetIKPosition(AvatarIKGoal.RightHand, rightGrip);
    }
}