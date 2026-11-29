using Kolosej.Combat;
using Kolosej.Core;
using Kolosej.Data;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Kolosej.DevTools
{
    /// <summary>
    /// Provjerni način (MDD Prilog C), uključuje se argumentom -provjera.
    /// F1 sjekira, F2 koplje, F3 napitak, F4 snop strijela (pred igrača), F5 sve nadogradnje, F6 30 štete.
    /// Prvi val ima jednog Mačevalca (WaveDirector čita ProvjeraConfig).
    /// </summary>
    public class ProvjeraMode : MonoBehaviour
    {
        [SerializeField] ArenaContext context;
        [SerializeField] ProvjeraConfig config;

        void Update()
        {
            if (!context.ProvjeraActive || config == null) return;
            var kb = Keyboard.current;
            if (kb == null) return;
            if (context.TimeControl.IsStopped) return;

            if (kb.f1Key.wasPressedThisFrame) DropInFront(config.f1Axe);
            if (kb.f2Key.wasPressedThisFrame) DropInFront(config.f2Spear);
            if (kb.f3Key.wasPressedThisFrame) DropInFront(config.f3Potion);
            if (kb.f4Key.wasPressedThisFrame) DropInFront(config.f4Arrows);
            if (kb.f5Key.wasPressedThisFrame) context.Upgrades.OpenFullOffer(null);
            if (kb.f6Key.wasPressedThisFrame)
            {
                var p = context.Player;
                p.ApplyDamage(new DamageInfo(config.f6Damage, DamageSource.Debug, p.ChestPosition, -p.transform.forward, true));
            }
        }

        void DropInFront(PickupDefinition item)
        {
            if (item == null)
            {
                Debug.LogWarning("Provjerni način: predmet nije postavljen u ProvjeraConfig.");
                return;
            }
            var p = context.Player;
            var forward = p.transform.forward;
            forward.y = 0f;
            context.Thrower.Throw(item, p.Position + forward.normalized * config.dropDistance);
        }

        void OnGUI()
        {
            if (!context.ProvjeraActive) return;
            GUI.Label(new Rect(12, Screen.height - 28, 900, 24),
                "PROVJERA  F1 sjekira (još nema: koplje) · F2 koplje · F3 napitak · F4 strijele (još nema: napitak) · F5 nadogradnje · F6 −30 zdravlja");
        }
    }
}
