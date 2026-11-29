using Kolosej.Data;
using UnityEngine;

namespace Kolosej.Crowd
{
    /// <summary>
    /// Korisni predmet na tlu: traje zadano vrijeme, zadnje sekunde treperi, zatim nestaje.
    /// Neprijatelji ga ne podižu i ne nanosi štetu.
    /// </summary>
    public class GroundPickup : MonoBehaviour
    {
        const float BlinkRate = 8f;

        CrowdThrower thrower;
        GameObject visual;
        float lifeLeft, blinkTime, spin;

        public PickupDefinition Definition { get; private set; }
        public bool IsAvailable => Definition != null && lifeLeft > 0f;
        public float LifeLeft => lifeLeft;

        public void Begin(CrowdThrower owner, PickupDefinition def, GameObject model, float lifetime, float blink)
        {
            thrower = owner;
            Definition = def;
            visual = model;
            lifeLeft = lifetime;
            blinkTime = blink;
            spin = 0f;
            if (visual != null)
            {
                visual.transform.SetParent(transform, false);
                visual.transform.localPosition = Vector3.up * 0.3f;
                visual.SetActive(true);
            }
        }

        void Update()
        {
            if (Definition == null) return;
            float dt = Time.deltaTime;
            lifeLeft -= dt;
            if (lifeLeft <= 0f)
            {
                var t = thrower;
                Definition = null;
                t.Expire(this);
                return;
            }

            if (visual == null) return;
            spin += 90f * dt;
            visual.transform.localRotation = Quaternion.Euler(0f, spin, 0f);
            visual.transform.localPosition = Vector3.up * (0.3f + 0.1f * Mathf.Sin(spin * 0.05f));
            bool show = lifeLeft > blinkTime || Mathf.Repeat(lifeLeft * BlinkRate, 1f) > 0.5f;
            if (visual.activeSelf != show) visual.SetActive(show);
        }

        /// <summary>Predaje model natrag bazenu.</summary>
        public GameObject DetachVisual()
        {
            Definition = null;
            var v = visual;
            visual = null;
            if (v != null)
            {
                v.SetActive(true);
                v.transform.SetParent(null, true);
            }
            return v;
        }
    }
}
