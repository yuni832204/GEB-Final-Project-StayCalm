using UnityEngine;

public class StageCheckpointEffect : MonoBehaviour
{
    [Header("최초 진입 시 재생할 파티클들")]
    [SerializeField] private ParticleSystem[] entryParticles; // 최초 진입 시 재생할 파티클 배열
    [SerializeField] private Transform particleRoot; // 지정 시 하위 모든 ParticleSystem도 함께 재생

    [Header("최초 진입 효과음")]
    [SerializeField] private AudioSource audioSource; // 효과음 재생용 오디오 소스
    [SerializeField] private AudioClip checkpointClip; // 체크포인트 진입 효과음 클립
    [SerializeField, Range(0f, 1f)] private float volume = 1f; // 효과음 재생 볼륨(0~1)

    [Header("연동 (선택)")]
    [SerializeField] private StageTimerHUD stageTimerHUD; // 스테이지/정상 상태 갱신 대상 HUD
    [SerializeField] private int stageNumberToSet = 0; // 진입 시 설정할 스테이지 번호(0이면 미변경)
    [SerializeField] private bool isTopCheckpoint = false; // 정상 체크포인트 여부

    [Header("감지 설정")]
    [SerializeField] private string playerTag = "Player"; // 플레이어 판별용 태그

    private bool hasActivatedOnce = false; // 체크포인트 최초 발동 여부

    private void Awake() // 오디오 소스 참조가 없으면 현재 오브젝트에서 가져와 초기화
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter(Collider other) // 플레이어 최초 진입 시 효과음·파티클 재생 및 HUD 스테이지 갱신
    {
        if (hasActivatedOnce)
            return;

        if (!other.CompareTag(playerTag))
            return;

        hasActivatedOnce = true;

        if (audioSource != null && checkpointClip != null)
        {
            audioSource.PlayOneShot(checkpointClip, volume);
        }

        if (entryParticles != null)
        {
            foreach (ParticleSystem ps in entryParticles)
            {
                if (ps != null)
                    ps.Play();
            }
        }

        if (particleRoot != null)
        {
            ParticleSystem[] childParticles = particleRoot.GetComponentsInChildren<ParticleSystem>(true);
            foreach (ParticleSystem ps in childParticles)
            {
                ps.Play();
            }
        }

        if (stageTimerHUD != null)
        {
            if (isTopCheckpoint)
                stageTimerHUD.ReachTop();
            else if (stageNumberToSet > 0)
                stageTimerHUD.SetStage(stageNumberToSet);
        }
    }
}