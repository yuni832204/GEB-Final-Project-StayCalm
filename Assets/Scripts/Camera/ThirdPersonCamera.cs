using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] private Transform target; // 카메라가 추적할 대상 Transform
    [SerializeField] private float targetHeight = 1.4f; // 시점 기준 피벗의 Y 높이 오프셋
    [SerializeField] private float distance = 5f; // 기본 카메라 추적 거리
    [SerializeField] private float sensitivity = 3f; // 기본 마우스 회전 감도

    [SerializeField] private float minPitch = -60f; // 최소 상하 회전 각도(pitch)
    [SerializeField] private float maxPitch = 65f; // 최대 상하 회전 각도(pitch)

    [Header("장애물 충돌 회피")]
    [SerializeField] private LayerMask obstructionMask = ~0; // 시야를 가리는 장애물 판정 레이어 마스크
    [SerializeField, Min(0.05f)] private float collisionRadius = 0.25f; // SphereCast 충돌 반경
    [SerializeField, Min(0.1f)] private float minDistance = 0.8f; // 장애물 접근 시 최소 카메라 거리
    [SerializeField, Min(0.01f)] private float skinOffset = 0.15f; // 충돌 지점 앞쪽 여백 오프셋
    [SerializeField, Min(0.1f)] private float pullInSpeed = 20f; // 장애물에 막혔을 때 당겨지는 속도
    [SerializeField, Min(0.1f)] private float recoverSpeed = 8f; // 시야가 확보되었을 때 원래 거리로 복귀하는 속도

    private float yaw; // 현재 수평 회전 각도(도)
    private float pitch = 20f; // 현재 수직 회전 각도(도)
    private float currentDistance; // 현재 보간 적용 중인 카메라 거리
    private bool isExternalControl; // 외부 스크립트(인트로/일시정지/프리캠 등) 제어 여부
    private float baseSensitivity; // 초기 기준 마우스 감도

    private void Awake() // 초기 거리·기준 감도 저장 및 저장된 감도 적용
    {
        currentDistance = distance;
        baseSensitivity = sensitivity;
        ApplySavedSensitivity();
    }

    private void Start() // 현재 Transform 회전값에서 yaw/pitch 동기화
    {
        SyncAnglesFromTransform();
    }

    public void ApplySavedSensitivity() // PlayerPrefs에 저장된 감도 배율을 불러와 카메라 감도에 반영
    {
        float multiplier = PlayerPrefs.GetFloat("Opt_Sensitivity", 1f);
        sensitivity = baseSensitivity * multiplier;
    }

    public void SetExternalControl(bool external) // 외부 제어 잠금 상태를 설정
    {
        isExternalControl = external;
    }

    public void SyncAnglesFromTransform() // Transform의 오일러 각도를 읽어 yaw와 clamp된 pitch로 동기화
    {
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;

        float rawPitch = angles.x;
        if (rawPitch > 180f)
            rawPitch -= 360f;
        pitch = Mathf.Clamp(rawPitch, minPitch, maxPitch);
    }

    private void LateUpdate() // 마우스 회전·SphereCast 장애물 회피·거리 보간을 적용해 카메라 위치와 회전 갱신
    {
        if (target == null || isExternalControl)
            return;

        //21번 기술: 3인칭 추적,회전 카메라
        yaw += Input.GetAxisRaw("Mouse X") * sensitivity;
        pitch -= Input.GetAxisRaw("Mouse Y") * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Vector3 pivot = target.position + Vector3.up * targetHeight;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 backDir = -(rotation * Vector3.forward);

        float desiredDistance = Mathf.Max(minDistance, distance);
        float allowedDistance = desiredDistance;
        //21번 기술: 3인칭 추적,회전 카메라
        if (Physics.SphereCast(
            pivot,
            collisionRadius,
            backDir,
            out RaycastHit hit,
            desiredDistance,
            obstructionMask,
            QueryTriggerInteraction.Ignore))
        {
            allowedDistance = Mathf.Clamp(hit.distance - skinOffset, minDistance, desiredDistance);
        }
        //21번 기술: 3인칭 추적,회전 카메라
        float speed = allowedDistance < currentDistance ? pullInSpeed : recoverSpeed;
        currentDistance = Mathf.MoveTowards(currentDistance, allowedDistance, speed * Time.deltaTime);

        transform.SetPositionAndRotation(
            pivot + backDir * currentDistance,
            rotation
        );
    }
}