using System;
using Random = UnityEngine.Random;
using System.Collections.Generic;
using Kolosej.Core;
using Kolosej.Data;
using UnityEngine;
using UnityEngine.AI;

namespace Kolosej.Crowd
{
    /// <summary>
    /// Publika baca predmete (MDD 5.5): marker pada odmah, predmet leti u luku s tribina i pada kad marker istekne.
    /// Korisni predmet pada blizu igrača na dostupno mjesto; opasni cilja mjesto gdje je igrač bio pri bacanju.
    /// </summary>
    public class CrowdThrower : MonoBehaviour
    {
        [SerializeField] ArenaContext context;
        [SerializeField] CrowdConfig config;
        [SerializeField] CrowdView view;

        [Header("Markeri")]
        [SerializeField] Sprite usefulMarker;
        [SerializeField] Sprite hazardMarker;
        [SerializeField] Color usefulColor = new Color(0.55f, 1f, 0.55f, 0.9f);
        [SerializeField] Color hazardColor = new Color(1f, 0.35f, 0.25f, 0.95f);
        [SerializeField] float markerSize = 1.6f;

        readonly List<GroundPickup> pickups = new List<GroundPickup>();
        GameObject markerTemplate, flightTemplate, pickupTemplate;

        public IReadOnlyList<GroundPickup> PickupsOnGround => pickups;
        public CrowdConfig Config => config;
        public ArenaContext Context => context;

        /// <summary>Predmet je bačen (predmet, mjesto pada).</summary>
        public event Action<ThrowableDefinition, Vector3> Thrown;
        public event Action<ThrowableDefinition, Vector3> Landed;
        /// <summary>Opasni predmet je eksplodirao ili zapalio tlo (definicija, mjesto).</summary>

        void Awake()
        {
            markerTemplate = Template<DropMarker>("Marker");
            flightTemplate = Template<ThrownItem>("Let");
            pickupTemplate = Template<GroundPickup>("KorisniPredmet");
            var sr = markerTemplate.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 5;
        }

        GameObject Template<T>(string name) where T : Component
        {
            var go = new GameObject(name);
            go.SetActive(false);
            go.transform.SetParent(transform, false);
            go.AddComponent<T>();
            return go;
        }

        public void ThrowPotion(PickupDefinition potion)
        {
            Random.InitState((int)(Time.realtimeSinceStartup * 100));
            var player = context.Player;
            var angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            var target = player.Position + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * Random.Range(2f, config.usefulDropRadius);
            Throw(potion, target);
        }

        /// <summary>Baca zadani predmet na zadano mjesto (koristi i provjerni način).</summary>
        public void Throw(ThrowableDefinition item, Vector3 target)
        {
            if (item == null) return;
            target = context.ClampToArena(target, 0.5f);
            target.y = 0f;
            float flightTime = item.IsHazard ? config.hazardMarkerTime : config.usefulMarkerTime;

            var marker = context.Pool.Spawn(markerTemplate, target + Vector3.up * 0.03f, Quaternion.Euler(90f, 0f, 0f)).GetComponent<DropMarker>();
            marker.Show(item.IsHazard ? hazardMarker : usefulMarker, item.IsHazard ? hazardColor : usefulColor, markerSize);

            var origin = view != null ? view.RandomSeatPosition(context.Rng) : target + new Vector3(0f, 8f, 18f);
            var flight = context.Pool.Spawn(flightTemplate, origin, Quaternion.identity).GetComponent<ThrownItem>();
            var visual = item.model != null ? context.Pool.Spawn(item.model, origin, Quaternion.identity) : null;
            flight.Launch(this, item, visual, marker, origin, target, flightTime, config.throwArcHeight);

            Thrown?.Invoke(item, target);
        }

        /// <summary>Poziva ThrownItem kad predmet padne.</summary>
        internal void OnLanded(ThrownItem flight, ThrowableDefinition item, GameObject visual, DropMarker marker, Vector3 point)
        {
            context.Pool.Despawn(marker.gameObject);
            context.Pool.Despawn(flight.gameObject);

            if (item is PickupDefinition pickupDef)
            {
                var p = context.Pool.Spawn(pickupTemplate, point, Quaternion.identity).GetComponent<GroundPickup>();
                p.Begin(this, pickupDef, visual, config.pickupLifetime, config.pickupBlinkTime);
                pickups.Add(p);
            }
            else if (visual != null)
            {
                context.Pool.Despawn(visual);
            }

            Landed?.Invoke(item, point);
        }

        /// <summary>Igrač je podigao predmet.</summary>
        public void Collect(GroundPickup pickup) => Remove(pickup);

        internal void Expire(GroundPickup pickup) => Remove(pickup);


        void Remove(GroundPickup pickup)
        {
            if (!pickups.Remove(pickup)) return;
            var visual = pickup.DetachVisual();
            if (visual != null) context.Pool.Despawn(visual);
            context.Pool.Despawn(pickup.gameObject);
        }

    }
}
