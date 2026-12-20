using UnityEngine;

public class RotatingBar : MonoBehaviour
{
    [Tooltip("초당 회전 각도 (X, Y, Z)")]
    [SerializeField] private Vector3 rotationSpeed = new Vector3(0f, 90f, 0f); // 축별 초당 회전 각도

    [Tooltip("외부에서 일시정지할 때 사용 (Esc 일시정지 연동용)")]
    [SerializeField] private bool isPaused = false; // 외부 일시정지 상태 플래그

    public void SetPaused(bool paused) // 외부에서 회전 일시정지 상태를 설정
    {
        isPaused = paused;
    }

    private void Update() // 일시정지 상태가 아니면 로컬 축 기준으로 회전 적용
    {
        if (isPaused) return;

        transform.Rotate(rotationSpeed * Time.deltaTime, Space.Self);
    }
}