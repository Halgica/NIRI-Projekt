using Kolosej.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Kolosej.Player
{
    /// <summary>
    /// Čita kontrole iz Input Actions asseta (MDD pogl. 3). Jedino mjesto koje zna za tipke.
    /// Mapa "Gameplay": Move, Aim, Melee, Ranged, Dodge, Interact, Pause, Upgrade1–3.
    /// </summary>
    public class PlayerInputReader : MonoBehaviour, IPlayerCommandSource
    {
        [SerializeField] InputActionAsset actions;
        [SerializeField] Camera viewCamera;

        InputActionMap map;
        InputAction move, aim, melee, ranged, dodge, interact, pause, upgrade1, upgrade2, upgrade3;

        void Awake()
        {
            viewCamera = ArenaContext.Instance.CameraRig.GetComponentInChildren<Camera>();
            if (actions == null)
            {
                Debug.LogError("PlayerInputReader: nije postavljen Input Actions asset.");
                return;
            }
            map = actions.FindActionMap("Gameplay", true);
            move = map.FindAction("Move", true);
            aim = map.FindAction("Aim", true);
            melee = map.FindAction("Melee", true);
            ranged = map.FindAction("Ranged", true);
            dodge = map.FindAction("Dodge", true);
            interact = map.FindAction("Interact", true);
            pause = map.FindAction("Pause", true);
            upgrade1 = map.FindAction("Upgrade1", true);
            upgrade2 = map.FindAction("Upgrade2", true);
            upgrade3 = map.FindAction("Upgrade3", true);
        }

        void OnEnable() => map?.Enable();
        void OnDisable() => map?.Disable();

        public bool PausePressed => pause != null && pause.WasPressedThisFrame();

        /// <summary>Indeks (0–2) tipke izbora nadogradnje pritisnute u ovom frameu, ili -1.</summary>
        public int UpgradeKeyPressed
        {
            get
            {
                if (upgrade1 != null && upgrade1.WasPressedThisFrame()) return 0;
                if (upgrade2 != null && upgrade2.WasPressedThisFrame()) return 1;
                if (upgrade3 != null && upgrade3.WasPressedThisFrame()) return 2;
                return -1;
            }
        }

        public Vector2 PointerScreenPosition => aim != null ? aim.ReadValue<Vector2>() : Vector2.zero;

        public PlayerCommands Read(Gladiator gladiator)
        {
            var c = new PlayerCommands();
            if (map == null) return c;

            c.Move = Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f);
            c.Dodge = dodge.WasPressedThisFrame();
            c.Interact = interact.WasPressedThisFrame();

            // Klik na UI (npr. gumb pauze) ne smije pokrenuti napad.
            bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            c.Melee = !overUi && melee.IsPressed();
            c.Ranged = !overUi && ranged.IsPressed();
            c.RangedPressed = !overUi && ranged.WasPressedThisFrame();

            if (viewCamera != null)
            {
                var ray = viewCamera.ScreenPointToRay(PointerScreenPosition);
                var ground = new Plane(Vector3.up, new Vector3(0f, gladiator.transform.position.y, 0f));
                if (ground.Raycast(ray, out float distance))
                {
                    c.AimPoint = ray.GetPoint(distance);
                    c.HasAim = true;
                }
            }
            return c;
        }
    }
}
