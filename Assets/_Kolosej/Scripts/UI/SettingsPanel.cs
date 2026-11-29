using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Kolosej.UI
{
    /// <summary>
    /// Panel postavki: glasnoća se primjenjuje odmah i sprema pri zatvaranju.
    /// </summary>
    public class SettingsPanel : MonoBehaviour
    {
        [SerializeField] Slider volumeSlider;
        [SerializeField] TMP_Text volumeValue;
        [SerializeField] Button closeButton;

        public event Action Closed;

        void Awake()
        {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            closeButton.onClick.AddListener(Close);
        }

        void OnDestroy()
        {
            volumeSlider.onValueChanged.RemoveListener(OnVolumeChanged);
            closeButton.onClick.RemoveListener(Close);
        }

        public void Open()
        {
            gameObject.SetActive(true);
            volumeSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
            UpdateLabel(volumeSlider.value);
            EventSystem.current?.SetSelectedGameObject(volumeSlider.gameObject);
        }

        public void Close()
        {
            GameSettings.Save();
            gameObject.SetActive(false);
            Closed?.Invoke();
        }

        void Update()
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                Close();
        }

        void OnVolumeChanged(float value)
        {
            GameSettings.MasterVolume = value;
            UpdateLabel(value);
        }

        void UpdateLabel(float value)
        {
            if (volumeValue != null) volumeValue.text = Mathf.RoundToInt(value * 100f) + " %";
        }
    }
}
