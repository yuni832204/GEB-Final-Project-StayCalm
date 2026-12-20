using UnityEngine;

public class FreeCameraController : MonoBehaviour
{
    [Header("필수 연결")]
    [SerializeField] private PlayerMovement playerMovement; // 자유 시점 전환 시 잠글 플레이어 이동 스크립트
    [SerializeField] private ThirdPersonCamera thirdPersonCamera; // 자유 시점 전환 시 제어권을 넘길 3인칭 카메라
    [SerializeField] private Transform cameraTransform; // 이동 및 회전시킬 카메라 Transform

    [Header("자유 시점 이동/회전 설정")]
    [SerializeField] private KeyCode toggleKey = KeyCode.T; // 자유 시점 온/오프 토글 키
    [SerializeField] private float moveSpeed = 12f; // 기본 자유 이동 속도
    [SerializeField] private float fastMultiplier = 2.5f; // Shift 입력 시 이동 속도 배율
    [SerializeField] private float verticalSpeed = 8f; // Q/E 수직 이동 속도 계수
    [SerializeField] private float lookSensitivity = 3f; // 자유 시점 마우스 회전 감도
    [SerializeField] private bool requireRightMouseToLook = true; // 우클릭 유지 시에만 시점 회전 허용 여부

    private bool isFreeCamActive; // 자유 카메라 활성화 상태
    private float yaw; // 자유 카메라 수평 회전 각도(도)
    private float pitch; // 자유 카메라 수직 회전 각도(도)

    private void Awake() // 대상 카메라 Transform 참조를 자동 보완
    {
        if (cameraTransform == null && thirdPersonCamera != null)
            cameraTransform = thirdPersonCamera.transform;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void Update() // 토글 키 입력 처리 및 활성 상태일 때 자유 회전·이동 갱신
    {
        if (Input.GetKeyDown(toggleKey))
        {
            if (isFreeCamActive)
                ExitFreeCam();
            else
                EnterFreeCam();
        }

        if (!isFreeCamActive || cameraTransform == null)
            return;

        UpdateFreeLook();
        UpdateFreeMove();
    }

    private void EnterFreeCam() // 플레이어·3인칭 카메라 제어를 잠그고 현재 각도로 자유 시점 진입
    {
        isFreeCamActive = true;

        if (playerMovement != null)
            playerMovement.SetIntroLocked(true);

        if (thirdPersonCamera != null)
            thirdPersonCamera.SetExternalControl(true);

        if (cameraTransform != null)
        {
            Vector3 angles = cameraTransform.eulerAngles;
            yaw = angles.y;

            float rawPitch = angles.x;
            if (rawPitch > 180f)
                rawPitch -= 360f;
            pitch = Mathf.Clamp(rawPitch, -85f, 85f);
        }
    }

    private void ExitFreeCam() // 자유 시점을 종료하고 3인칭 카메라 각도 동기화 및 플레이어 제어 복구
    {
        isFreeCamActive = false;

        if (thirdPersonCamera != null)
        {
            thirdPersonCamera.SyncAnglesFromTransform();
            thirdPersonCamera.SetExternalControl(false);
        }

        if (playerMovement != null)
            playerMovement.SetIntroLocked(false);
    }

    private void UpdateFreeLook() // 마우스 입력으로 자유 카메라 yaw/pitch 회전 적용
    {
        if (requireRightMouseToLook && !Input.GetMouseButton(1))
            return;

        yaw += Input.GetAxisRaw("Mouse X") * lookSensitivity;
        pitch -= Input.GetAxisRaw("Mouse Y") * lookSensitivity;
        pitch = Mathf.Clamp(pitch, -85f, 85f);

        cameraTransform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    private void UpdateFreeMove() // WASD·Q/E·Shift 입력을 조합해 unscaledDeltaTime 기준으로 카메라 이동
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        float upDown = 0f;
        if (Input.GetKey(KeyCode.E))
            upDown += 1f;
        if (Input.GetKey(KeyCode.Q))
            upDown -= 1f;

        float speed = moveSpeed;
        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            speed *= fastMultiplier;

        Vector3 moveDir = cameraTransform.right * h + cameraTransform.forward * v + Vector3.up * (upDown * verticalSpeed);
        if (moveDir.sqrMagnitude > 1f)
            moveDir.Normalize();

        cameraTransform.position += moveDir * speed * Time.unscaledDeltaTime;
    }

    private void OnDisable() // 컴포넌트 비활성화 시 자유 카메라 상태가 남아 있으면 해제
    {
        if (isFreeCamActive)
            ExitFreeCam();
    }
}