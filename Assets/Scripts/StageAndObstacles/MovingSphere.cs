using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingSphere : MonoBehaviour
{
    [SerializeField] private Transform[] points; // 왕복 이동 경로점 배열
    [SerializeField, Min(0.1f)] private float speed = 3f; // 경로점 간 이동 속도

    private Rigidbody body; // 물리 이동 제어용 Rigidbody 참조
    private int targetIndex = 1; // 현재 향하는 목표 경로점 인덱스
    private int direction = 1; // 경로 순회 방향(1: 정방향, -1: 역방향)

    private void Start() // 경로점 유효성 검사 및 시작 위치 배치
    {
        body = GetComponent<Rigidbody>();

        // 경로점이 두 개 이상 있어야 왕복
        if (points == null || points.Length < 2)
        {
            enabled = false;
            return;
        }

        foreach (Transform point in points)
        {
            if (point == null)
            {
                Debug.LogWarning("MovingSphere의 Points에 비어 있는 칸이 있어요.", this);
                enabled = false;
                return;
            }
        }

        // 첫 번째 점에서 출발해 두 번째 점으로 향함
        body.position = points[0].position;
    }

    private void FixedUpdate() // 물리 스텝마다 목표 경로점으로 이동하고 양끝 도달 시 방향 전환
    {
        Vector3 target = points[targetIndex].position;
        Vector3 next = Vector3.MoveTowards(
            body.position, target, speed * Time.fixedDeltaTime);

        body.MovePosition(next);

        if ((next - target).sqrMagnitude > 0.000001f)
            return;

        // 경로의 양끝에 도착하면 진행 방향을 바꿈
        if (targetIndex == points.Length - 1)
            direction = -1;
        else if (targetIndex == 0)
            direction = 1;

        targetIndex += direction;
    }
}