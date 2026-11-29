using Kolosej.Data;
using UnityEngine;

namespace Kolosej.Waves
{
    /// <summary>Vrata arene: neprijatelj se pojavi izvan zida i ulazi do točke unutar arene.</summary>
    public class ArenaGate : MonoBehaviour
    {
        [SerializeField] GateMask mask = GateMask.NE;
        [Tooltip("Točka izvan arene gdje se neprijatelj pojavi.")]
        [SerializeField] Transform spawnPoint;
        [Tooltip("Koliko metara od vrata prema središtu neprijatelj ulazi prije potjere.")]
        [SerializeField] float entryDepth = 2.5f;

        public GateMask Mask => mask;

        public Vector3 SpawnPosition
        {
            get
            {
                var p = spawnPoint != null ? spawnPoint.position : transform.position;
                return new Vector3(p.x, 0f, p.z);
            }
        }

        public Vector3 EntryPosition
        {
            get
            {
                var gate = new Vector3(transform.position.x, 0f, transform.position.z);
                var inward = -gate;
                inward.y = 0f;
                return gate + (inward.sqrMagnitude > 0.001f ? inward.normalized : Vector3.forward) * entryDepth;
            }
        }

        void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(SpawnPosition, 0.4f);
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(EntryPosition, 0.4f);
            Gizmos.DrawLine(SpawnPosition, EntryPosition);
        }
    }
}
