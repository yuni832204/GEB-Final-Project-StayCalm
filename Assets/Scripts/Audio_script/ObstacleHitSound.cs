using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ObstacleHitSound : MonoBehaviour
{
    public enum SoundType // 장애물 충돌 효과음 유형 구분
    {
        HitThud,     // 움직이는 구체 / 회전하는 막대 ("퍽")
        BounceBoing  // 튕겨 나가는 구 ("디용~")
    }

    [Header("Sound Settings")]
    [SerializeField] private SoundType soundType = SoundType.HitThud; // 현재 적용할 충돌 효과음 타입
    [SerializeField] private AudioClip hitThudClip; // 둔탁한 충돌 효과음 클립
    [SerializeField] private AudioClip bounceBoingClip; // 튕김 효과음 클립
    [SerializeField, Range(0f, 1f)] private float volumeScale = 1f; // 재생 볼륨 배율(0~1)
    [SerializeField] private float randomPitchRange = 0.06f; // 피치 랜덤 변조 범위(±값)

    [Header("Trigger Filter")]
    [SerializeField] private string playerTag = "Player"; // 플레이어 판별용 태그
    [SerializeField] private float cooldown = 0.1f; // 연속 재생 방지 쿨다운(초)

    private AudioSource audioSource; // 효과음 재생용 AudioSource 참조
    private float lastPlayTime = -999f; // 마지막 재생 시각(unscaledTime)

    private void Awake() // AudioSource 참조 확보 및 초기 재생/공간감 설정
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0.5f; // 0 = 2D 사운드, 1 = 3D 거리감 적용
    }

    private void OnCollisionEnter(Collision collision) // 물리 충돌 시 충돌 효과음 재생 시도
    {
        TryPlaySound(collision.gameObject);
    }

    private void OnTriggerEnter(Collider other) // 트리거 진입 시 충돌 효과음 재생 시도
    {
        TryPlaySound(other.gameObject);
    }

    private void TryPlaySound(GameObject otherObj) // 플레이어 태그·쿨다운·클립 유효성을 검사한 뒤 피치를 변조해 재생
    {
        if (!otherObj.CompareTag(playerTag))
            return;

        if (Time.unscaledTime - lastPlayTime < cooldown)
            return;

        AudioClip clipToPlay = (soundType == SoundType.BounceBoing) ? bounceBoingClip : hitThudClip;
        if (clipToPlay == null)
            return;

        lastPlayTime = Time.unscaledTime;
        audioSource.pitch = 1f + Random.Range(-randomPitchRange, randomPitchRange);
        audioSource.PlayOneShot(clipToPlay, volumeScale);
    }
}