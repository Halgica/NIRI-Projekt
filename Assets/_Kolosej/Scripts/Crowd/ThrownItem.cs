using Kolosej.Data;
using UnityEngine;

namespace Kolosej.Crowd
{
    /// <summary>Let bačenog predmeta po paraboli od tribina do markera.</summary>
    public class ThrownItem : MonoBehaviour
    {
        CrowdThrower thrower;
        ThrowableDefinition item;
        GameObject visual;
        DropMarker marker;
        Vector3 from, to;
        float duration, elapsed, arcHeight;
        bool flying;

        public void Launch(CrowdThrower owner, ThrowableDefinition def, GameObject model, DropMarker dropMarker,
            Vector3 origin, Vector3 target, float flightTime, float height)
        {
            thrower = owner;
            item = def;
            visual = model;
            marker = dropMarker;
            from = origin;
            to = target;
            duration = Mathf.Max(0.05f, flightTime);
            arcHeight = height;
            elapsed = 0f;
            flying = true;
            transform.position = origin;
            if (visual != null)
            {
                visual.transform.SetParent(transform, false);
                visual.transform.localPosition = Vector3.zero;
                visual.transform.localRotation = Quaternion.identity;
            }
        }

        void Update()
        {
            if (!flying) return;
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            var p = Vector3.Lerp(from, to, t);
            p.y += arcHeight * 4f * t * (1f - t);
            transform.position = p;
            transform.Rotate(360f * Time.deltaTime, 90f * Time.deltaTime, 0f, Space.Self);
            if (marker != null) marker.SetProgress(t);

            if (t < 1f) return;
            flying = false;
            transform.rotation = Quaternion.identity;
            if (visual != null)
            {
                visual.transform.SetParent(null, true);
                visual.transform.SetPositionAndRotation(to, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
            }
            thrower.OnLanded(this, item, visual, marker, to);
        }
    }
}
