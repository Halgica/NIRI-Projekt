using UnityEngine;

namespace Kolosej.Data
{
    /// <summary>Tip neprijatelja: statovi, ponašanje i nagrada u slavi (Prilog D).</summary>
    [CreateAssetMenu(menuName = "Kolosej/Neprijatelj", fileName = "Neprijatelj_")]
    public class EnemyDefinition : ScriptableObject
    {
        [Tooltip("Stabilan identifikator (koristi ga i benchmark), npr. Macevalac.")]
        public string id = "Macevalac";
        public string displayName = "Mačevalac";
        [Tooltip("Varijante modela; pri stvaranju se bira jedna.")]
        public GameObject[] prefabs = new GameObject[0];

        [Header("Statovi")]
        [Min(1)] public float maxHealth = 40f;
        [Min(0)] public float damage = 10f;
        [Min(0)] public float moveSpeed = 3.5f;
        [Tooltip("Domet napada (m).")]
        [Min(0)] public float attackRange = 1.5f;

        [Header("Napad")]
        [Tooltip("Vidljiva priprema prije štete (s).")]
        [Min(0)] public float attackWindup = 0.5f;
        [Min(0)] public float attackRecovery = 0.5f;
        [Tooltip("Najmanji razmak između dva napada (s).")]
        [Min(0)] public float attackCooldown = 1f;

        [Header("Ostalo")]
        [Tooltip("Trajanje primanja udarca (s).")]
        [Min(0)] public float hitStun = 0.25f;
        [Tooltip("Koliko dugo tijelo ostaje u areni (s).")]
        [Min(0)] public float corpseTime = 2f;
        [Tooltip("Slava za ubojstvo (prije množitelja oduševljenja).")]
        [Min(0)] public int gloryReward = 10;
    }
}
