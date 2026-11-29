using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Kolosej.UI
{
    /// <summary>
    /// Ekran učitavanja: asinkrono učitava scenu i animira se dok traje prijelaz.
    /// </summary>
    public class LoadingScreen : MonoBehaviour
    {
        [SerializeField] CanvasGroup group;
        [SerializeField] Image progressFill;
        [SerializeField] TMP_Text progressText;
        [SerializeField] RectTransform spinner;
        [SerializeField] float spinnerSpeed = 180f;
        [SerializeField] float minimumDuration = 0.75f;
        [SerializeField] float fadeDuration = 0.25f;

        bool loading;

        void Awake()
        {
            SetVisible(0f);
            gameObject.SetActive(false);
        }

        public void Load(string sceneName)
        {
            if (loading) return;
            gameObject.SetActive(true);
            StartCoroutine(LoadRoutine(sceneName));
        }

        IEnumerator LoadRoutine(string sceneName)
        {
            loading = true;
            group.blocksRaycasts = true;

            for (float t = 0; t < fadeDuration; t += Time.unscaledDeltaTime)
            {
                SetVisible(t / fadeDuration);
                yield return null;
            }
            SetVisible(1f);

            SetProgress(0.5f);
            yield return null;
            SceneManager.LoadScene(sceneName);
        }

        void Update()
        {
            if (spinner != null)
                spinner.Rotate(0f, 0f, -spinnerSpeed * Time.unscaledDeltaTime);
        }

        void SetProgress(float value)
        {
            if (progressFill != null) progressFill.fillAmount = value;
            if (progressText != null) progressText.text = Mathf.RoundToInt(value * 100f) + " %";
        }

        void SetVisible(float alpha)
        {
            if (group != null) group.alpha = alpha;
        }
    }
}
