using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace OffRoadGame
{
    public class UIManager : MonoBehaviour
    {
        private static UIManager _instance;
        public static UIManager Instance
        {
            get
            {
                if (_instance == null) _instance = FindObjectOfType<UIManager>();
                return _instance;
            }
        }

        [Header("Vehicle Reference")]
        public Rigidbody vehicleRigidbody;
        public float vehicleHealth = 100f;
        public float maxHealth = 100f;

        [Header("Canvas Panels")]
        public GameObject mainMenuPanel;
        public GameObject hudPanel;
        public GameObject pauseMenuPanel;
        public GameObject settingsMenuPanel;

        [Header("HUD Elements")]
        public Text speedometerText;
        public Text objectiveText;
        public Slider healthSlider;
        public Image healthFillImage;
        public GameObject lavaWarningBanner;
        public Text checkpointBannerText;
        public GameObject introOverlay;

        [Header("Settings UI")]
        public Slider masterVolumeSlider;
        public Slider musicVolumeSlider;
        public Slider sfxVolumeSlider;

        private bool isPaused = false;
        private Coroutine checkpointRoutine;

        private void Awake()
        {
            if (_instance == null) _instance = this;
            else if (_instance != this) Destroy(gameObject);
        }

        private void OnEnable()
        {
            LavaHazard.OnVehicleDamaged += ApplyDamage;
            LavaHazard.OnLavaZoneStatusChanged += SetLavaWarning;
        }

        private void OnDisable()
        {
            LavaHazard.OnVehicleDamaged -= ApplyDamage;
            LavaHazard.OnLavaZoneStatusChanged -= SetLavaWarning;
        }

        private void Start()
        {
            if (maxHealth <= 0f) maxHealth = 100f;
            vehicleHealth = maxHealth;
            ShowHUD();
            UpdateHealthUI();
            if (lavaWarningBanner != null) lavaWarningBanner.SetActive(false);
            if (checkpointBannerText != null) checkpointBannerText.gameObject.SetActive(false);

            if (CheckpointSystem.Instance != null)
            {
                CheckpointSystem.Instance.OnCheckpointReached += UpdateCheckpointUI;
            }
        }

        private void OnDestroy()
        {
            if (CheckpointSystem.Instance != null)
            {
                CheckpointSystem.Instance.OnCheckpointReached -= UpdateCheckpointUI;
            }
        }

        public void UpdateCheckpointUI(int current, int total)
        {
            if (objectiveText != null)
            {
                objectiveText.text = string.Format("CIRCUIT: CHECKPOINT {0} / {1}", current, total);
            }
        }

        private void Update()
        {
            // Toggle Pause
            #if ENABLE_INPUT_SYSTEM
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame)
            {
                TogglePause();
            }
            #else
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
            #endif

            // Speedometer update
            if (vehicleRigidbody != null && speedometerText != null)
            {
                #if UNITY_6000_0_OR_NEWER
                float speedKmh = vehicleRigidbody.linearVelocity.magnitude * 3.6f;
                #else
                float speedKmh = vehicleRigidbody.velocity.magnitude * 3.6f;
                #endif
                speedometerText.text = string.Format("{0:0} KM/H", speedKmh);
            }
        }

        public void ApplyDamage(float amount)
        {
            vehicleHealth = Mathf.Max(0f, vehicleHealth - amount);
            UpdateHealthUI();
        }

        public void SetLavaWarning(bool inside)
        {
            if (lavaWarningBanner != null)
            {
                lavaWarningBanner.SetActive(inside);
            }
        }

        public void ShowCheckpointNotification(string text)
        {
            if (checkpointBannerText == null) return;
            if (checkpointRoutine != null) StopCoroutine(checkpointRoutine);
            checkpointRoutine = StartCoroutine(CheckpointBannerRoutine(text));
        }

        private IEnumerator CheckpointBannerRoutine(string text)
        {
            checkpointBannerText.text = text;
            checkpointBannerText.gameObject.SetActive(true);
            yield return new WaitForSeconds(2.5f);
            checkpointBannerText.gameObject.SetActive(false);
        }

        public void HideIntroOverlay()
        {
            if (introOverlay != null) introOverlay.SetActive(false);
        }

        private void UpdateHealthUI()
        {
            if (healthSlider != null)
            {
                healthSlider.maxValue = maxHealth;
                healthSlider.value = vehicleHealth;
            }
            if (healthFillImage != null)
            {
                float frac = vehicleHealth / maxHealth;
                healthFillImage.color = Color.Lerp(Color.red, Color.green, frac);
            }
        }

        // Panel controls
        public void ShowMainMenu()
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
            if (hudPanel != null) hudPanel.SetActive(false);
            if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
            if (settingsMenuPanel != null) settingsMenuPanel.SetActive(false);
            Time.timeScale = 0f;
        }

        public void StartGame()
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
            ShowHUD();
            Time.timeScale = 1f;
        }

        public void ShowHUD()
        {
            if (hudPanel != null) hudPanel.SetActive(true);
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
            if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
            if (settingsMenuPanel != null) settingsMenuPanel.SetActive(false);
        }

        public void TogglePause()
        {
            isPaused = !isPaused;
            if (pauseMenuPanel != null) pauseMenuPanel.SetActive(isPaused);
            Time.timeScale = isPaused ? 0f : 1f;
        }

        public void ResumeGame()
        {
            isPaused = false;
            if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
            Time.timeScale = 1f;
        }

        public void OpenSettings()
        {
            if (settingsMenuPanel != null) settingsMenuPanel.SetActive(true);
        }

        public void CloseSettings()
        {
            if (settingsMenuPanel != null) settingsMenuPanel.SetActive(false);
        }
    }
}
