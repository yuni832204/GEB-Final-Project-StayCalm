using UnityEngine;
using UnityEngine.UI;

public class OptionsMenu : MonoBehaviour
{
    [Header("UI Controls")]
    [SerializeField] private Slider volumeSlider; // 마스터 볼륨 조절 슬라이더
    [SerializeField] private Slider sensitivitySlider; // 카메라 감도 조절 슬라이더
    [SerializeField] private Toggle fullscreenToggle; // 전체 화면 전환 토글

    private const string KEY_VOLUME = "Opt_Volume"; // PlayerPrefs 볼륨 저장 키
    private const string KEY_SENSITIVITY = "Opt_Sensitivity"; // PlayerPrefs 감도 저장 키
    private const string KEY_FULLSCREEN = "Opt_Fullscreen"; // PlayerPrefs 전체 화면 저장 키

    private void Start() // 저장된 설정값을 불러와 UI에 반영하고 즉시 적용
    {
        // 저장된 설정 불러오기 (없으면 기본값)
        float savedVolume = PlayerPrefs.GetFloat(KEY_VOLUME, 1f);
        float savedSens = PlayerPrefs.GetFloat(KEY_SENSITIVITY, 1f);
        bool savedFull = PlayerPrefs.GetInt(KEY_FULLSCREEN, 1) == 1;

        if (volumeSlider != null)
        {
            volumeSlider.value = savedVolume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        if (sensitivitySlider != null)
        {
            sensitivitySlider.value = savedSens;
            sensitivitySlider.onValueChanged.AddListener(SetSensitivity);
        }

        if (fullscreenToggle != null)
        {
            fullscreenToggle.isOn = savedFull;
            fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
        }

        // 시작 시 즉시 적용
        SetVolume(savedVolume);
        SetFullscreen(savedFull);
    }

    public void SetVolume(float value) // 전체 오디오 볼륨을 변경하고 저장
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(KEY_VOLUME, value);
    }

    public void SetSensitivity(float value) // 카메라 감도를 저장하고 활성 3인칭 카메라에 반영
    {
        PlayerPrefs.SetFloat(KEY_SENSITIVITY, value);

        ThirdPersonCamera cam = FindFirstObjectByType<ThirdPersonCamera>();
        if (cam != null)
            cam.ApplySavedSensitivity();
    }

    public void SetFullscreen(bool isFullscreen) // 전체 화면 모드를 전환하고 저장
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt(KEY_FULLSCREEN, isFullscreen ? 1 : 0);
    }

    private void OnDisable() // 오브젝트 비활성화 시 PlayerPrefs 변경 사항을 디스크에 저장
    {
        PlayerPrefs.Save();
    }
}