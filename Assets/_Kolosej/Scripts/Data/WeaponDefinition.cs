using System;
using Kolosej.Combat;
using UnityEngine;

namespace Kolosej.Data
{
    /// <summary>
    /// Oružje igrača (osnovno ili privremeno). Novo oružje = novi asset: odabereš postojeće ponašanje
    /// (zamah ili projektil) i upišeš vrijednosti, model, ikonu i zvuk. Kod se ne mijenja.
    /// </summary>
    [CreateAssetMenu(menuName = "Kolosej/Oružje", fileName = "Oruzje_")]
    public class WeaponDefinition : ScriptableObject
    {
        public string displayName = "Oružje";
        public Sprite icon;
        public WeaponBehaviour behaviour;

        [Tooltip("Osnovna šteta jednog pogotka.")]
        [Min(0)] public float damage = 10f;

        [Tooltip("Broj napada do loma. 0 = osnovno oružje koje se ne lomi.")]
        [Min(0)] public int durability;

        [Tooltip("Svaki napad troši jednu strijelu (samo osnovni luk).")]
        public bool usesArrows;

        public SwingSettings swing = new SwingSettings { arcDegrees = 100f, reach = 2f, windup = 0.15f, active = 0.1f, recovery = 0.25f };
        public ProjectileSettings projectile = new ProjectileSettings { speed = 25f, pierce = 0, count = 1, spreadDegrees = 0f, maxDistance = 30f, attackDuration = 0.35f };

        [Header("Prikaz")]
        [Tooltip("Model koji igrač drži u ruci.")]
        public GameObject heldModel;
        public AudioClip[] attackSounds;

        public AttackType AttackType => behaviour == WeaponBehaviour.Swing ? AttackType.Melee : AttackType.Ranged;
        public bool IsTemporary => durability > 0;
    }

    [Serializable]
    public struct SwingSettings
    {
        [Tooltip("Širina luka ispred igrača, u stupnjevima.")]
        public float arcDegrees;
        [Tooltip("Doseg u metrima.")]
        public float reach;
        [Tooltip("Faza pripreme (s). Dodge može prekinuti napad samo u ovoj fazi.")]
        public float windup;
        [Tooltip("Faza udarca (s). Šteta se nanosi samo u ovoj fazi.")]
        public float active;
        [Tooltip("Faza oporavka (s).")]
        public float recovery;

        public float TotalDuration => windup + active + recovery;
    }

    [Serializable]
    public struct ProjectileSettings
    {
        [Tooltip("Brzina projektila (m/s).")]
        public float speed;
        [Tooltip("Broj neprijatelja koje projektil probija. -1 = probija sve.")]
        public int pierce;
        [Tooltip("Broj projektila po napadu.")]
        [Min(1)] public int count;
        [Tooltip("Lepeza (°) u kojoj se raspoređuju projektili kad ih je više.")]
        public float spreadDegrees;
        [Tooltip("Najveća udaljenost leta (m).")]
        public float maxDistance;
        [Tooltip("Trajanje napada (s) prije sljedećeg napada.")]
        public float attackDuration;
        public Projectile prefab;
    }
}
