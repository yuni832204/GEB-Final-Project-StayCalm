using UnityEngine;

public class PauseOptionController : MonoBehaviour
{
    [SerializeField] private GameObject optionPanel; // 일시정지 시 표시할 옵션 UI 패널
    [SerializeField] private ThirdPersonCamera thirdPersonCamera; // 외부 제어(카메라 잠금) 대상 3인칭 카메라

    private bool isPaused; // 현재 일시정지 상태 여부

    private void Start() // 초기 패널 비활성화, 카메라 참조 확보 및 커서 잠금 설정
    {
        if (optionPanel != null)
            optionPanel.SetActive(false);

        if (thirdPersonCamera == null)
            thirdPersonCamera = FindFirstObjectByType<ThirdPersonCamera>();

        SetGameplayCursorState(true);
    }

    private void Update() // ESC 키 입력으로 일시정지 및 재개 토글
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame() // 게임을 일시정지하고 옵션 패널과 커서를 활성화
    {
        isPaused = true;
        if (optionPanel != null)
            optionPanel.SetActive(true);

        Time.timeScale = 0f;

        if (thirdPersonCamera != null)
            thirdPersonCamera.SetExternalControl(true);

        SetGameplayCursorState(false);
    }

    public void ResumeGame() // 일시정지를 해제하고 시간 흐름 및 카메라/커서 조작 복구
    {
        isPaused = false;
        if (optionPanel != null)
            optionPanel.SetActive(false);

        Time.timeScale = 1f;

        if (thirdPersonCamera != null)
            thirdPersonCamera.SetExternalControl(false);

        SetGameplayCursorState(true);
    }

    private void SetGameplayCursorState(bool locked) // 플레이 상태에 맞춰 마우스 커서 잠금 및 표시 여부 설정
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    private void OnDestroy() // 오브젝트 파괴 시 시간 배율과 커서 상태를 기본값으로 복구
    {

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}