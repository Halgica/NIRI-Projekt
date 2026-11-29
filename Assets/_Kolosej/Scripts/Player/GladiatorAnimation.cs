using Kolosej.Combat;
using Kolosej.Data;
using UnityEngine;

namespace Kolosej.Player
{
    /// <summary>
    /// Samo prikaz: parametri Animatora i model oružja u ruci. Ne mijenja stanje igre.
    /// Parametri su isti kao kod neprijatelja (MoveX, MoveZ, Attack, AttackSpeed, Hit, IsDead).
    /// </summary>
    public class GladiatorAnimation : MonoBehaviour
    {
        static readonly int MoveX = Animator.StringToHash("MoveX");
        static readonly int MoveZ = Animator.StringToHash("MoveZ");
        static readonly int Attack = Animator.StringToHash("Attack");
        static readonly int AttackSpeed = Animator.StringToHash("AttackSpeed");
        static readonly int Hit = Animator.StringToHash("Hit");
        static readonly int IsDead = Animator.StringToHash("IsDead");

        [SerializeField] Gladiator gladiator;
        [SerializeField] Animator animator;
        [Tooltip("Trajanje animacije napada pri brzini 1 (s); služi za usklađivanje s trajanjem zamaha.")]
        [SerializeField] float attackClipLength = 0.8f;

        [Header("Oružje u ruci")]
        [SerializeField] Transform meleeSocket;
        [SerializeField] Transform throwSocket;
        [Tooltip("Model osnovnog oružja izbliza koji je već na liku (skriva se dok je aktivno privremeno).")]
        [SerializeField] GameObject baseMeleeModel;
        [SerializeField] GameObject baseRangedModel;

        GameObject tempMeleeModel, tempRangedModel;
        WeaponDefinition shownMelee, shownRanged;

        void Awake()
        {
            if (gladiator == null) gladiator = GetComponent<Gladiator>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
        }

        Transform ThrowSocket
        {
            get
            {
                if (throwSocket == null)
                {
                    throwSocket = transform.Find("ThrowSocket");
                    if (throwSocket == null)
                    {
                        var go = new GameObject("ThrowSocket");
                        go.transform.SetParent(transform, false);
                        go.transform.localPosition = new Vector3(0.3f, 0.9f, 0f);
                        throwSocket = go.transform;
                    }
                }
                return throwSocket;
            }
        }

        void Start()
        {
            gladiator.Combat.AttackStarted += OnAttackStarted;
            gladiator.Damaged += OnDamaged;
            gladiator.Died += OnDied;
            gladiator.Loadout.Changed += RefreshWeapons;
            RefreshWeapons();
        }

        void OnDestroy()
        {
            if (gladiator == null) return;
            if (gladiator.Combat != null) gladiator.Combat.AttackStarted -= OnAttackStarted;
            gladiator.Damaged -= OnDamaged;
            gladiator.Died -= OnDied;
            if (gladiator.Loadout != null) gladiator.Loadout.Changed -= RefreshWeapons;
        }

        void LateUpdate()
        {
            if (animator == null) return;
            var local = transform.InverseTransformDirection(gladiator.Motor.Velocity);
            animator.SetFloat(MoveX, local.x, 0.08f, Time.deltaTime);
            animator.SetFloat(MoveZ, local.z, 0.08f, Time.deltaTime);
        }

        void OnAttackStarted(WeaponDefinition weapon)
        {
            if (animator == null) return;
            float duration = weapon.behaviour == WeaponBehaviour.Swing ? weapon.swing.TotalDuration : weapon.projectile.attackDuration;
            animator.SetFloat(AttackSpeed, duration > 0.01f ? attackClipLength / duration : 1f);
            animator.SetTrigger(Attack);
        }

        void OnDamaged(DamageInfo info)
        {
            if (animator != null && gladiator.IsAlive) animator.SetTrigger(Hit);
        }

        void OnDied()
        {
            animator.SetBool(IsDead, true);
        }

        void RefreshWeapons()
        {
            var loadout = gladiator.Loadout;
            Swap(loadout.TemporaryWeapon(AttackType.Melee), ref shownMelee, ref tempMeleeModel, meleeSocket, baseMeleeModel);
            Swap(loadout.TemporaryWeapon(AttackType.Ranged), ref shownRanged, ref tempRangedModel, ThrowSocket, baseRangedModel);
        }

        static void Swap(WeaponDefinition temp, ref WeaponDefinition shown, ref GameObject model, Transform socket, GameObject baseModel)
        {
            if (temp == shown) return;
            shown = temp;
            if (model != null) Destroy(model);
            model = null;
            if (temp != null && temp.heldModel != null && socket != null)
            {
                model = Instantiate(temp.heldModel, socket, false);
                foreach (var c in model.GetComponentsInChildren<Collider>()) Destroy(c);
            }
            if (baseModel != null) baseModel.SetActive(temp == null);
        }
    }
}
