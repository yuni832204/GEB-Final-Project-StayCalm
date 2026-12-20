using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Animator ninjaAnimator; // 캐릭터 애니메이션 제어용 Animator
    [SerializeField] private Transform cameraTransform; // 카메라 기준 이동 계산용 Transform
    [SerializeField] private float moveSpeed = 4f; // 수평 이동 속도
    [SerializeField] private float jumpHeight = 1.6f; // 점프 도달 높이
    [SerializeField] private float jumpReleaseSpeed = 2f; // 점프 키 조기 해제 시 하강/감속 목표 속도
    [SerializeField, Min(0.01f)] private float gravityScale = 1.5f; // 중력 배율

    [SerializeField] private AudioSource audioSource; // 점프 효과음 재생용 AudioSource
    [SerializeField] private AudioClip jumpClip; // 점프 효과음 클립
    [SerializeField, Range(0f, 1f)] private float jumpVolume = 1f; // 점프 효과음 볼륨(0~1)

    [SerializeField] private float grabHeadHeight = 1.55f; // 난간 탐색 기준 머리 높이
    [SerializeField] private float grabDistance = 0.65f; // 벽면 감지 레이캐스트 거리
    [SerializeField] private float maxLedgeAboveHead = 0.6f; // 머리 위 허용 최대 난간 높이

    [SerializeField] private ClimbHandIK climbHandIK; // 등반 시 양손 IK 제어 컴포넌트

    [SerializeField, Min(0f)] private float jumpColliderLift = 0.08f; // 점프 중 캡슐 중심 상승 오프셋
    private Vector3 standingColliderCenter; // 기본 서 있을 때의 CharacterController 중심 좌표

    // 0.2 = 애니메이션 전체의 20% 지점. 손이 턱을 짚는 순간에 맞춤
    [SerializeField, Range(0f, 1f)] private float climbHandsOn = 0.2f; // 등반 IK 손 고정 시작 비율

    // 0.85 = 전체의 85% 지점. 발을 발판 위에 디디는 순간에 맞춤
    [SerializeField, Range(0f, 1f)] private float climbFeetOn = 0.85f; // 등반 보간 완료 비율

    [Header("Fall Narration")]
    [SerializeField] private FallNarrationController fallNarration; // 낙하 나레이션 재생 컨트롤러
    [SerializeField] private float minFallDropHeight = 8f; // 낙하 나레이션 발동 최소 낙차

    private float highestStableY; // 접지 상태 기준 최고 Y 좌표
    private bool wasGrounded; // 이전 프레임 접지 여부

    private bool isClimbing; // 현재 난간 등반 코루틴 진행 중 여부

    private CharacterController controller; // 이동 및 충돌 처리용 CharacterController
    private float verticalSpeed; // 현재 수직 속도
    private bool isJumping; // 현재 점프 상태 여부

    private bool isIntroLocked; // 인트로 연출 중 조작 잠금 여부

    // 왼쪽 버튼을 한 번 누르고 있는 동안에는 한 번만 재생
    private bool climbTriggeredThisHold; // 현재 마우스 좌클릭 유지 중 등반 트리거 발동 여부

    private Vector3 knockbackVelocity; // 넉백으로 적용 중인 수평 속도

    public void ApplyKnockback(Vector3 direction, float speed) // 수평 방향과 속도로 넉백 속도를 설정
    {
        direction.y = 0f; // 위아래로 튀지 않고 수평으로만 밀려요.
        knockbackVelocity = direction.normalized * speed;
    }

    private void Awake() // CharacterController·콜라이더 중심·AudioSource 초기화
    {
        controller = GetComponent<CharacterController>();
        // Inspector에서 맞춰둔 캡슐의 원래 중심을 저장
        standingColliderCenter = controller.center;

        if (audioSource == null) //  있으면 같은 오브젝트의 AudioSource 사용
            audioSource = GetComponent<AudioSource>();
    }

    private void Start() // 초기 높이 및 접지 상태 기록
    {
        highestStableY = transform.position.y;
        wasGrounded = controller.isGrounded;
    }

    private void Update() // 이동·점프·낙하 감지·애니메이션 갱신 및 난간 잡기 입력 처리
    {
        if (isIntroLocked || isClimbing)
            return;

        bool grounded = controller.isGrounded;

        if (grounded)
        {
            if (transform.position.y > highestStableY)
                highestStableY = transform.position.y;

            if (!wasGrounded)
            {
                float dropDistance = highestStableY - transform.position.y;
                if (dropDistance >= minFallDropHeight && fallNarration != null)
                {
                    fallNarration.PlayRandomFallNarration();
                }

                highestStableY = transform.position.y;
            }
        }

        wasGrounded = grounded;

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        // 대각선으로 움직여도 더 빨라지지 않도록 제한
        // 카메라가 아래를 내려다봐도 닌자는 바닥과 평행하게 이동
        //13번 카메라 기준 캐릭터 제어 
        Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.Cross(Vector3.up, forward);

        Vector3 direction = Vector3.ClampMagnitude(forward * z + right * x, 1f);

        // 왼쪽 버튼을 누르는 동안에는 수평 이동을 멈춤
        if (Input.GetMouseButton(0))
            direction = Vector3.zero;
        //13번 카메라 기준 캐릭터 제어
        bool isMoving = direction.sqrMagnitude > 0.01f;
        //13번 카메라 기준 캐릭터 제어
        if (isMoving)
            transform.rotation = Quaternion.LookRotation(direction);

        float gravity = Physics.gravity.y * gravityScale;
        if (controller.isGrounded && verticalSpeed < 0f)
            verticalSpeed = -2f;

        // 바닥에 있을 때만 점프 시작
        if (controller.isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            verticalSpeed = Mathf.Sqrt(-2f * gravity * jumpHeight);
            isJumping = true;

            if (audioSource != null && jumpClip != null) // 점프 순간 효과음 재생
                audioSource.PlayOneShot(jumpClip, jumpVolume);
        }

        // 상승 중에 스페이스바를 놓으면 남은 상승 속도를 줄임
        if (Input.GetKeyUp(KeyCode.Space) && verticalSpeed > jumpReleaseSpeed)
        {
            verticalSpeed = jumpReleaseSpeed;
        }

        verticalSpeed += gravity * Time.deltaTime;

        // 상승 중과 하강 초반에는 캡슐을 위에 유지
        // 하강 속도가 -1에서 -2 사이일 때 부드럽게 원위치로 돌림
        float liftWeight = isJumping
            ? Mathf.InverseLerp(-2f, -1f, verticalSpeed)
            : 0f;

        Vector3 targetCenter = standingColliderCenter;
        targetCenter.y += jumpColliderLift * liftWeight;

        if (controller.center != targetCenter)
            controller.center = targetCenter;

        Vector3 velocity = direction * moveSpeed + Vector3.up * verticalSpeed;

        CollisionFlags collisions = controller.Move((velocity + knockbackVelocity) * Time.deltaTime);

        knockbackVelocity = Vector3.MoveTowards(knockbackVelocity, Vector3.zero, 20f * Time.deltaTime);

        if ((collisions & CollisionFlags.Below) != 0 && verticalSpeed <= 0f)
            isJumping = false;
        //31번 기술애니메이션 상태 전환
        if (ninjaAnimator != null)
        {
            ninjaAnimator.SetBool("IsMoving", isMoving);
            ninjaAnimator.SetBool("IsJumping", isJumping);
        }

        // 버튼을 놓으면 다음에 다시 잡기를 시도할 수 있음
        if (!Input.GetMouseButton(0))
            climbTriggeredThisHold = false;

        if (Input.GetMouseButton(0) &&
            !climbTriggeredThisHold &&
            ninjaAnimator != null &&
            TryFindLedge(out Vector3 ledgeTop, out Vector3 leftGrip, out Vector3 rightGrip))
        {
            climbTriggeredThisHold = true;
            ninjaAnimator.SetTrigger("Climb");
            // 잡기에 성공한 블록 안, SetTrigger 바로 앞
            if (climbHandIK != null)
                climbHandIK.SetGrip(leftGrip, rightGrip, climbHandsOn);

            controller.center = standingColliderCenter;

            StartCoroutine(ClimbToLedge(ledgeTop));

            // 잡기에 성공한 이 프레임에도 평소 이동·낙하 처리를 건너뜀
            return;
        }
    }

    private bool TryFindLedge(out Vector3 ledgeSTop, out Vector3 leftGrip, out Vector3 rightGrip) // 공중에서 Climbable 벽면과 윗모서리 및 양손 IK 좌표를 탐색
    {
        ledgeSTop = Vector3.zero;
        leftGrip = Vector3.zero;
        rightGrip = Vector3.zero;

        // 바닥에 서 있을 때만 잡기를 막음
        // 공중에서는 올라갈 때도, 떨어질 때도 난간을 검사
        if (controller.isGrounded)
            return false;

        Vector3 head = transform.position + Vector3.up * grabHeadHeight;

        // 먼저 기존처럼 머리 높이에서 옆면을 찾기
        bool hitWall = Physics.Raycast(
            head, transform.forward, out RaycastHit wall,
            grabDistance, Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        // 머리 높이에서 아무것도 안 맞으면, 0.2유닛 아래에서 한 번 더 쏨
        if (!hitWall)
        {
            Vector3 lowerOrigin = head - Vector3.up * 0.2f;

            hitWall = Physics.Raycast(
                lowerOrigin, transform.forward, out wall,
                grabDistance, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore
            );
        }

        // 두 검사 모두 아무것도 못 맞히면 잡기 실패
        if (!hitWall)
            return false;

        if (!wall.collider.CompareTag("Climbable"))
            return false;

        // 윗면을 찾기 위한 검사 시작 높이
        // 이 값을 높여도 실제로 잡을 수 있는 높이는 늘어나지 않음
        float topProbeHeight = Mathf.Max(0.8f, maxLedgeAboveHead + 0.3f);

        Vector3 above = wall.point
                      - wall.normal * 0.05f
                      + Vector3.up * topProbeHeight;

        if (!Physics.Raycast(above, Vector3.down, out RaycastHit top,
            topProbeHeight + 0.15f, Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
            return false;

        // 같은 블록의 윗면이어야 하고, 너무 가파르면 올라가지 않음
        if (top.collider != wall.collider || Vector3.Dot(top.normal, Vector3.up) < 0.8f)
            return false;

        // 옆면과 윗면이 만나는 지점: 손을 붙일 윗모서리 후보
        // 기울어진 블록에서도 두 면의 방향을 사용해 계산
        Vector3 towardTop = Vector3.ProjectOnPlane(top.normal, wall.normal);
        float denominator = Vector3.Dot(top.normal, towardTop);

        if (denominator < 0.001f)
            return false;

        float amount = Vector3.Dot(top.normal, top.point - wall.point) / denominator;
        Vector3 edgePoint = wall.point + towardTop * amount;

        // 실제 윗모서리가 머리보다 너무 높으면 등반을 시작하지 않음
        // 아래쪽 보조 Raycast가 맞았더라도, 높이 기준은 여전히 head
        if (edgePoint.y - head.y > maxLedgeAboveHead)
            return false;

        // 노란 선의 시작점이 손을 붙일 모서리 후보
        Debug.DrawRay(edgePoint, Vector3.up * 0.25f, Color.yellow, 1f);

        // 윗면과 옆면이 만나는 선을 따라 양손을 벌림
        // 블록이 기울어져 있으면 양손 목표도 그 모서리의 기울기를 따라감
        Vector3 edgeRight = Vector3.Cross(wall.normal, top.normal).normalized;

        if (Vector3.Dot(edgeRight, transform.right) < 0f)
            edgeRight = -edgeRight;

        leftGrip = edgePoint - edgeRight * 0.18f;
        rightGrip = edgePoint + edgeRight * 0.18f;

        ledgeSTop = top.point;
        return true;
    }

    private IEnumerator ClimbToLedge(Vector3 ledgeTop) // Climbing 애니메이션 진행도에 맞춰 캐릭터를 난간 위쪽으로 이동·보간
    {
        float feetOffset = transform.position.y - controller.bounds.min.y;

        isClimbing = true; // 평소 WASD 이동과 중력을 잠시 멈춤
        verticalSpeed = 0f;
        isJumping = false;
        ninjaAnimator.SetBool("IsJumping", false);
        ninjaAnimator.SetBool("IsMoving", false);

        // Trigger를 보낸 프레임에 바로 상태가 바뀌지는 않으므로 기다림
        const string climbState = "Base Layer.Climbing";
        float waitTime = 0f;

        while (!ninjaAnimator.GetCurrentAnimatorStateInfo(0).IsName(climbState))
        {
            waitTime += Time.deltaTime;
            if (waitTime >= 1f)
            {
                // 상태 이름이나 전환 설정이 틀렸을 때 멈춘 채로 남지 않게 함
                Debug.LogWarning("Animator가 Climbing 상태에 진입하지 못했어요.");
                isClimbing = false;
                yield break;
            }

            yield return null;
        }

        Vector3 start = transform.position;

        // 기존과 같이 먼저 벽 바깥에서 위로, 그다음 발판 안쪽으로 
        Vector3 upTarget = start;
        upTarget.y = Mathf.Max(start.y, ledgeTop.y + feetOffset + 0.0f);
        Vector3 insideTarget = new Vector3(ledgeTop.x, upTarget.y, ledgeTop.z);

        while (true)
        {
            AnimatorStateInfo state = ninjaAnimator.GetCurrentAnimatorStateInfo(0);
            if (!state.IsName(climbState))
                break;

            // 손을 뻗는 동안은 0, 발을 디딜 때는 1
            float progress = Mathf.InverseLerp(
                climbHandsOn, climbFeetOn, state.normalizedTime
            );

            // 등반 이동의 앞 65%는 상승, 나머지는 발판 안쪽으로 
            Vector3 desired = progress < 0.65f
                ? Vector3.Lerp(start, upTarget, progress / 0.65f)
                : Vector3.Lerp(upTarget, insideTarget, (progress - 0.65f) / 0.35f);

            controller.Move(desired - transform.position);

            // 발을 디디는 시점부터 일반 이동과 중력을 다시 적용
            if (progress >= 1f)
                break;

            yield return null;
        }

        if (climbHandIK != null)
            climbHandIK.ClearGrip();

        isClimbing = false;
    }

    private void OnControllerColliderHit(ControllerColliderHit hit) //#5 상호작용 환경 // 밟은 발판이 CrumblingPlatform이면 붕괴 시퀀스 시작
    {
        // 위를 향한 면에 닿았을 때만 감지 / 옆면이나 밑면은 제외
        if (hit.normal.y < 0.7f || hit.moveDirection.y >= 0f)
            return;

        CrumblingPlatform platform =
            hit.collider.GetComponentInParent<CrumblingPlatform>();

        if (platform != null)
            platform.BeginCrumble();
    }

    public void SetIntroLocked(bool locked) // 인트로 중 입력 잠금 상태를 설정하고 이동/점프 애니메이션을 초기화
    {
        isIntroLocked = locked;

        if (locked && ninjaAnimator != null)
        {
            ninjaAnimator.SetBool("IsMoving", false);
            ninjaAnimator.SetBool("IsJumping", false);
        }
    }
}