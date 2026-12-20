using UnityEngine;

public class SphereKnockback : MonoBehaviour
{
    [SerializeField] private float pushSpeed = 6f; // 충돌 시 플레이어를 밀어내는 속도

    private void OnTriggerEnter(Collider other) // 플레이어 트리거 진입 시 구체 바깥 방향으로 넉백 적용
    {
        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
        if (player == null)
            return;

        // 구체 중심에서 닌자 쪽을 향하는 방향이에요.
        Vector3 pushDirection = player.transform.position - transform.position;
        player.ApplyKnockback(pushDirection, pushSpeed);
    }
}