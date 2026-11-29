using UnityEngine;

namespace Kolosej.Crowd
{
    /// <summary>Marker mjesta pada; korisni i opasni predmet imaju različit izgled.</summary>
    public class DropMarker : MonoBehaviour
    {
        SpriteRenderer spriteRenderer;
        float size;

        public void Show(Sprite sprite, Color color, float markerSize)
        {
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.color = color;
            size = markerSize;
            SetProgress(0f);
        }

        /// <summary>Marker se steže kako se predmet približava (0 → 1).</summary>
        public void SetProgress(float t)
        {
            float pulse = 1f + 0.08f * Mathf.Sin(Time.time * 18f);
            float s = size * Mathf.Lerp(1.4f, 0.9f, t) * pulse;
            transform.localScale = new Vector3(s, s, s);
        }
    }
}
