using System;
using System.Collections.Generic;
using Kolosej.Core;
using Kolosej.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Kolosej.UI
{
    /// <summary>
    /// Panel izbora nadogradnje: do tri kartice (ikona, naziv, opis). Klik na karticu je izričita radnja
    /// igrača i prosljeđuje se UpgradeControlleru. U provjernom načinu prikazuje sve dostupne nadogradnje.
    /// </summary>
    public class UpgradePanelPresenter : MonoBehaviour
    {
        [Serializable]
        public class CardRefs
        {
            public Button button;
            public Image icon;
            public TMP_Text title;
            public TMP_Text description;
            public TMP_Text key;
        }

        [SerializeField] ArenaContext context;
        [SerializeField] GameObject root;
        [SerializeField] TMP_Text subtitle;
        [SerializeField] List<CardRefs> cards = new List<CardRefs>();
        [Tooltip("Skala kartica kad ih je više od tri (provjerni način).")]
        [SerializeField] float gridScale = 0.6f;

        readonly List<Vector2> basePositions = new List<Vector2>();
        readonly List<Vector3> baseScales = new List<Vector3>();

        void Awake()
        {
            for (int i = 0; i < cards.Count; i++) RegisterCard(i);
        }

        void Start()
        {
            context.Upgrades.OfferOpened += OnOfferOpened;
            context.Upgrades.OfferClosed += OnOfferClosed;
            if (root != null) root.SetActive(false);
        }

        void OnDestroy()
        {
            if (context != null && context.Upgrades != null)
            {
                context.Upgrades.OfferOpened -= OnOfferOpened;
                context.Upgrades.OfferClosed -= OnOfferClosed;
            }
            foreach (var c in cards)
                if (c.button != null) c.button.onClick.RemoveAllListeners();
        }

        void RegisterCard(int index)
        {
            var card = cards[index];
            var rt = (RectTransform)card.button.transform;
            basePositions.Add(rt.anchoredPosition);
            baseScales.Add(rt.localScale);
            card.button.onClick.AddListener(() =>
            {
                ApplyUpgrade(context.Upgrades.CurrentOffer[index]);
                context.Upgrades.Choose(index);
            });
        }

        void OnOfferOpened(IReadOnlyList<UpgradeDefinition> offer)
        {
            if (root == null || cards.Count == 0) return;
            EnsureCards(offer.Count);
            root.SetActive(true);

            if (subtitle != null)
                subtitle.text = context.Upgrades.IsFullOffer
                    ? "Provjerni način: sve dostupne nadogradnje"
                    : "Val " + (context.Flow.WaveIndex + 1) + " preživljen – publika traži još";

            for (int i = 0; i < cards.Count; i++)
            {
                var card = cards[i];
                bool used = i < offer.Count;
                card.button.gameObject.SetActive(used);
                if (!used) continue;
                var up = offer[i];
                if (card.icon != null) card.icon.sprite = up.icon;
                if (card.title != null) card.title.text = up.displayName.ToUpperInvariant();
                if (card.description != null) card.description.text = up.description;
                if (card.key != null) card.key.text = (i + 1).ToString();
            }
            Layout(offer.Count);

            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(cards[0].button.gameObject);
        }

        // primjena nadogradnje na igrača
        void ApplyUpgrade(UpgradeDefinition up)
        {
            var player = context.Player;
            var config = player.Config;
            switch (up.id)
            {
                case "CelicnaKoza":
                    config.maxHealth += 20;
                    player.Vitals.Heal(20);
                    break;
                case "Ostrica":
                    config.baseMelee.damage *= 1.25f;
                    break;
                case "NapetaTetiva":
                    config.baseRanged.damage *= 1.25f;
                    break;
                case "PuniTobolac":
                    config.arrowCapacity += 10;
                    break;
            }
        }

        void OnOfferClosed()
        {
            if (root != null) root.SetActive(false);
        }

        void EnsureCards(int count)
        {
            while (cards.Count < count)
            {
                var template = cards[0];
                var go = Instantiate(template.button.gameObject, template.button.transform.parent);
                go.name = "Card_" + (cards.Count + 1);
                var copy = new CardRefs
                {
                    button = go.GetComponent<Button>(),
                    icon = Find<Image>(go, "Icon"),
                    title = Find<TMP_Text>(go, "Name"),
                    description = Find<TMP_Text>(go, "Description"),
                    key = Find<TMP_Text>(go, "Key")
                };
                copy.button.onClick.RemoveAllListeners();
                cards.Add(copy);
                RegisterCard(cards.Count - 1);
            }
        }

        void Layout(int count)
        {
            if (count <= 3)
            {
                for (int i = 0; i < cards.Count && i < basePositions.Count; i++)
                {
                    var rt = (RectTransform)cards[i].button.transform;
                    rt.anchoredPosition = i < 3 ? basePositions[i] : basePositions[0];
                    rt.localScale = baseScales[i];
                }
                // Manje od tri kartice: centriraj.
                if (count < 3)
                    for (int i = 0; i < count; i++)
                    {
                        var rt = (RectTransform)cards[i].button.transform;
                        float spacing = basePositions.Count > 1 ? basePositions[1].x - basePositions[0].x : 440f;
                        rt.anchoredPosition = new Vector2((i - (count - 1) * 0.5f) * spacing, basePositions[0].y);
                    }
                return;
            }

            const int columns = 4;
            float cardWidth = 400f * gridScale + 30f;
            float cardHeight = 560f * gridScale + 30f;
            int rows = Mathf.CeilToInt(count / (float)columns);
            for (int i = 0; i < count; i++)
            {
                int row = i / columns, col = i % columns;
                int inRow = Mathf.Min(columns, count - row * columns);
                var rt = (RectTransform)cards[i].button.transform;
                rt.localScale = Vector3.one * gridScale;
                rt.anchoredPosition = new Vector2((col - (inRow - 1) * 0.5f) * cardWidth, ((rows - 1) * 0.5f - row) * cardHeight - 40f);
            }
        }

        static T Find<T>(GameObject root, string name) where T : Component
        {
            foreach (var t in root.GetComponentsInChildren<T>(true))
                if (t.gameObject.name == name) return t;
            return null;
        }
    }
}
