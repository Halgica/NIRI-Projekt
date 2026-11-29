using System;
using Kolosej.Core;
using Kolosej.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Kolosej.UI
{
    /// <summary>
    /// HUD Arene: zdravlje, strijele, val, neprijatelji, slava, oduševljenje, oružja, odbrojavanje.
    /// </summary>
    public class HudPresenter : MonoBehaviour
    {
        [Serializable]
        public class SlotRefs
        {
            public GameObject root;
            public Image icon;
            public TMP_Text uses;
            public Image durability;
        }

        [SerializeField] ArenaContext context;

        [Header("Gore lijevo")]
        [SerializeField] Image healthFill;
        [SerializeField] TMP_Text healthText;
        [SerializeField] TMP_Text arrowsText;
        [SerializeField] Image dodgeCooldown;
        [SerializeField] TMP_Text dodgeLabel;

        [Header("Gore sredina i desno")]
        [SerializeField] TMP_Text waveText;
        [SerializeField] TMP_Text enemiesLeftText;
        [SerializeField] TMP_Text gloryText;
        [SerializeField] Button pauseButton;

        [Header("Oduševljenje")]
        [SerializeField] RectTransform crowdBar;
        [SerializeField] Image crowdFill;
        [SerializeField] RectTransform[] thresholds = new RectTransform[0];
        [SerializeField] Image moodIcon;
        [SerializeField] TMP_Text levelText;
        [SerializeField] TMP_Text multiplierText;
        [SerializeField] float barInset = 30f;

        [Header("Oružja")]
        [SerializeField] SlotRefs meleeSlot = new SlotRefs();
        [SerializeField] SlotRefs rangedSlot = new SlotRefs();
        [SerializeField] SlotRefs tempMeleeSlot = new SlotRefs();
        [SerializeField] SlotRefs tempRangedSlot = new SlotRefs();

        [Header("Poruke")]
        [SerializeField] TMP_Text countdownText;
        [SerializeField] GameObject waveBanner;
        [SerializeField] TMP_Text waveBannerText;
        [SerializeField] float bannerTime = 2f;
        [SerializeField] RectTransform crosshair;

        [Header("Boje")]
        [SerializeField] Color normalText = new Color32(242, 228, 200, 255);
        [SerializeField] Color warningText = new Color32(230, 70, 50, 255);

        float bannerLeft;
        float countdownLeft;
        float arrowFlashLeft;
        float countdown;
        int lastShown;
        SettingsPanel settingsPanel;

        void Start()
        {
            var player = context.Player;
            player.Vitals.Changed += RefreshVitals;
            player.Stats.Changed += RefreshVitals;
            player.Loadout.Changed += RefreshWeapons;
            player.Combat.EmptyQuiver += OnEmptyQuiver;
            context.Crowd.ValueChanged += OnCrowdValue;
            context.Flow.PhaseChanged += OnPhase;
            context.Flow.RunEnded += OnRunEnded;
            GameEvents.WaveStarted += OnWaveStarted;
            GameEvents.GloryChanged += OnGlory;

            PlaceThresholds();
            RefreshVitals();
            RefreshWeapons();
            OnCrowdValue(context.Crowd.Value);
            OnPhase(context.Flow.Phase);
            if (countdownText != null) countdownText.gameObject.SetActive(false);
            if (waveBanner != null) waveBanner.SetActive(false);
            if (multiplierText != null) multiplierText.text = "×1";
        }

        void OnDestroy()
        {
            Cursor.visible = true;
            var player = context.Player;
            player.Vitals.Changed -= RefreshVitals;
            player.Stats.Changed -= RefreshVitals;
            player.Loadout.Changed -= RefreshWeapons;
            player.Combat.EmptyQuiver -= OnEmptyQuiver;
            context.Crowd.ValueChanged -= OnCrowdValue;
            context.Flow.PhaseChanged -= OnPhase;
            context.Flow.RunEnded -= OnRunEnded;
            GameEvents.WaveStarted -= OnWaveStarted;
            GameEvents.GloryChanged -= OnWaveStarted;
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (Lazy.Find(ref settingsPanel) != null && settingsPanel.gameObject.activeInHierarchy) return;

            // odbrojavanje do vala
            if (context.Flow.Phase == GamePhase.Countdown)
            {
                countdown -= Time.deltaTime;
                int shown = Mathf.CeilToInt(countdown);
                if (shown != lastShown && shown > 0)
                {
                    lastShown = shown;
                    OnCountdown(shown);
                }
                if (countdown <= 0f) context.Flow.StartWave();
            }

            waveText.text = "VAL " + (context.Flow.WaveIndex + 1) + " / " + context.Waves.WaveCount;
            enemiesLeftText.text = context.Waves.IsRunning ? context.Waves.Remaining.ToString() : "0";
            levelText.text = context.Crowd.MoodLabel.ToUpper();
            arrowsText.text = context.Player.Vitals.Arrows + " / " + context.Player.Vitals.ArrowCapacity;

            if (bannerLeft > 0f)
            {
                bannerLeft -= dt;
                if (bannerLeft <= 0f && waveBanner != null) waveBanner.SetActive(false);
            }

            if (countdownLeft > 0f)
            {
                countdownLeft -= dt;
                if (countdownText != null)
                {
                    float s = 1f + Mathf.Clamp01(countdownLeft - 0.6f) * 0.5f;
                    countdownText.rectTransform.localScale = new Vector3(s, s, 1f);
                    if (countdownLeft <= 0f) countdownText.gameObject.SetActive(false);
                }
            }

            if (arrowFlashLeft > 0f)
            {
                arrowFlashLeft -= dt;
                arrowsText.color = arrowFlashLeft > 0f && Mathf.Repeat(arrowFlashLeft * 8f, 1f) > 0.5f ? warningText : normalText;
            }

            bool gameplay = context.Flow.IsGameplayActive && context.Flow.Phase != GamePhase.Benchmark;
            if (Cursor.visible == gameplay) Cursor.visible = !gameplay;
            if (crosshair != null)
            {
                if (crosshair.gameObject.activeSelf != gameplay) crosshair.gameObject.SetActive(gameplay);
                if (gameplay && context.InputReader != null) crosshair.position = context.InputReader.PointerScreenPosition;
            }
        }

        void RefreshVitals()
        {
            var v = context.Player.Vitals;
            healthFill.fillAmount = v.Health / v.MaxHealth;
            healthText.text = Format.Health(v.Health) + " / " + Format.Health(v.MaxHealth);
            if (rangedSlot.uses != null) rangedSlot.uses.text = v.Arrows.ToString();
        }

        void RefreshWeapons()
        {
            var loadout = context.Player.Loadout;
            ShowBase(meleeSlot, loadout.BaseWeapon(AttackType.Melee), "∞");
            ShowBase(rangedSlot, loadout.BaseWeapon(AttackType.Ranged), context.Player.Vitals.Arrows.ToString());
            ShowTemp(tempMeleeSlot, meleeSlot, loadout, AttackType.Melee);
            ShowTemp(tempRangedSlot, rangedSlot, loadout, AttackType.Ranged);
        }

        static void ShowBase(SlotRefs slot, WeaponDefinition weapon, string uses)
        {
            if (slot.icon != null && weapon != null && weapon.icon != null) slot.icon.sprite = weapon.icon;
            if (slot.uses != null) slot.uses.text = uses;
        }

        static void ShowTemp(SlotRefs slot, SlotRefs baseSlot, Combat.WeaponLoadout loadout, AttackType type)
        {
            var temp = loadout.TemporaryWeapon(type);
            bool show = temp != null;
            if (slot.root != null) slot.root.SetActive(show);
            if (baseSlot.root != null) baseSlot.root.SetActive(!show);
            if (!show) return;
            int left = loadout.RemainingUses(type);
            if (slot.icon != null && temp.icon != null) slot.icon.sprite = temp.icon;
            if (slot.uses != null) slot.uses.text = left.ToString();
        }

        void OnEmptyQuiver() => arrowFlashLeft = 0.8f;

        void OnCrowdValue(float value)
        {
            crowdFill.fillAmount = value / context.Crowd.Config.maxValue;
        }

        void PlaceThresholds()
        {
            if (crowdBar == null) return;
            var config = context.Crowd.Config;
            float width = crowdBar.rect.width - barInset * 2f;
            for (int i = 0; i < thresholds.Length; i++)
            {
                var tick = thresholds[i];
                if (tick == null) continue;
                int level = i + 1;
                bool exists = level < config.levels.Length;
                tick.gameObject.SetActive(exists);
                if (!exists) continue;
                float x = barInset + width * (config.levels[level].minValue / config.maxValue);
                tick.anchoredPosition = new Vector2(x, tick.anchoredPosition.y);
            }
        }

        void OnWaveStarted(int index)
        {
            waveBanner.SetActive(true);
            waveBannerText.text = index == 2 ? "FINALE" : "VAL " + (index + 1);
            bannerLeft = bannerTime;
        }

        void OnRunEnded(RunResult result)
        {
            waveBanner.SetActive(true);
            waveBannerText.text = result.Victory ? "POBJEDA" : "PORAZ";
            bannerLeft = 999f;
        }

        void OnCountdown(int seconds)
        {
            if (countdownText == null) return;
            countdownText.gameObject.SetActive(true);
            countdownText.text = seconds.ToString();
            countdownLeft = 1f;
        }

        void OnPhase(GamePhase phase)
        {
            if (phase == GamePhase.Countdown)
            {
                countdown = context.Waves.CountdownSeconds;
                lastShown = 0;
            }
            else if (countdownText != null) countdownText.gameObject.SetActive(false);
        }

        void OnGlory(int glory)
        {
            gloryText?.SetText(Format.Thousands(glory));
            var rt = gloryText?.rectTransform;
            rt.localScale = Vector3.one * 1.15f;
        }
    }
}
