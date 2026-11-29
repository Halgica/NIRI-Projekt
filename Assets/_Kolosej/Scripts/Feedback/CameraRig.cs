using UnityEngine;

namespace Kolosej.Feedback
{
    /// <summary>
    /// Kamera prati igrača pod fiksnim kutom. Cilj je pomaknut prema središtu arene da dio tribina
    /// s publikom uvijek ostane u kadru (MDD 5.1). Tresnja koristi nescalirano vrijeme.
    /// </summary>
    public class CameraRig : MonoBehaviour
    {
        [SerializeField] Transform target;
        [Tooltip("Pomak kamere od cilja.")]
        [SerializeField] Vector3 offset = new Vector3(0f, 17f, -17f);
        [Tooltip("Koliko se cilj vuče prema središtu arene (0–1).")]
        [Range(0, 1)] [SerializeField] float centerBias = 0.3f;
        [SerializeField] Vector3 arenaCenter = Vector3.zero;
        [SerializeField] float smoothTime = 0.15f;
        [SerializeField] float shakeDecay = 2.5f;
        [SerializeField] float maxShakeOffset = 0.5f;

        Vector3 velocity;
        float trauma;
        Vector3 basePosition;

        public void SetTarget(Transform t) => target = t;

        void Start()
        {
            if (target != null) basePosition = Desired();
            else basePosition = transform.position;
            transform.position = basePosition;
            transform.rotation = Quaternion.LookRotation(-offset, Vector3.up);
        }

        /// <summary>Dodaje tresnju (0–1).</summary>
        public void Shake(float amount) => trauma = Mathf.Clamp01(trauma + amount);

        void LateUpdate()
        {
            if (target != null)
                basePosition = Vector3.SmoothDamp(basePosition, Desired(), ref velocity, smoothTime, Mathf.Infinity, Time.unscaledDeltaTime);

            var shake = Vector3.zero;
            if (trauma > 0f)
            {
                float t = Time.unscaledTime * 25f;
                float strength = trauma * trauma * maxShakeOffset;
                shake = new Vector3(Mathf.PerlinNoise(t, 0f) - 0.5f, Mathf.PerlinNoise(0f, t) - 0.5f, Mathf.PerlinNoise(t, t) - 0.5f) * 2f * strength;
                trauma = Mathf.Max(0f, trauma - shakeDecay * Time.unscaledDeltaTime);
            }
            transform.position = basePosition + shake;
        }

        Vector3 Desired()
        {
            var focus = Vector3.Lerp(target.position, arenaCenter, centerBias);
            focus.y = target.position.y;
            return focus + offset;
        }
    }
}
