using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using AshenVeil.Player;
using AshenVeil.Progression;
using AshenVeil.Skills;

namespace AshenVeil.UI
{
    /// <summary>
    /// Skill tree window (K key): one row per skill node with an unlock button and one button per
    /// enhancement node. Rows are built at runtime from the class SkillTreeData once PlayerSkillTree
    /// is initialized; buttons refresh on tree/progression changes.
    /// Unified design system (2026-08-08): node buttons carry the four design states via fill +
    /// border color (Owned = class-accent border on the class fill, Available = accent border and
    /// bright label, Insufficient Points = dim frame, Locked = near-extinguished dashed-border
    /// stand-in), rows are joined by thin connector lines that ignite in the class accent once the
    /// row's skill is unlocked, the point counter turns ember/violet while points remain, and
    /// hovering any node shows a tooltip (name, cost, state) through the shared ItemTooltipUI
    /// frame. Berserker themes gold, Arcanist violet - detected from the tree asset name, layout
    /// identical per the design rule.
    /// Attach to: the SkillTreePanel object under the HUD canvas (created by AshenVeil > Setup > Build Progression UI).
    /// This component's GameObject stays active so the toggle key keeps working; only windowRoot is hidden.
    /// </summary>
    public class SkillTreeUI : MonoBehaviour
    {
        [Tooltip("Player's PlayerSkillTree. Drag the Player scene instance here.")]
        [SerializeField] private PlayerSkillTree playerSkillTree;

        [Tooltip("Player's PlayerProgression (for the point counter and affordability states). Drag the Player scene instance here.")]
        [SerializeField] private PlayerProgression progression;

        [Tooltip("Window root shown/hidden by the K key.")]
        [SerializeField] private GameObject windowRoot;

        [Tooltip("Parent with the VerticalLayoutGroup that receives one row per skill node.")]
        [SerializeField] private Transform rowsParent;

        [Tooltip("Button prefab for tree nodes (Button + child TMP label). Assign SkillNodeButton.prefab.")]
        [SerializeField] private GameObject nodeButtonPrefab;

        [Tooltip("Window title. Filled from UiTextSource at Start so the string stays extractable.")]
        [SerializeField] private TMP_Text titleText;

        [Tooltip("Unspent point counter inside the window.")]
        [SerializeField] private TMP_Text pointsText;

        private enum NodeState
        {
            Owned,
            Available,
            InsufficientPoints,
            Locked,
        }

        // One entry per purchasable node button, refreshed on every change.
        private sealed class NodeButton
        {
            public string NodeId;
            public string LabelText;
            public int Cost;
            public Button Button;
            public TMP_Text Label;
            public Image Background;
            public Outline Border;
        }

        /// <summary>Pointer relay so node buttons can drive the shared tooltip without an EventTrigger.</summary>
        private sealed class NodeHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
        {
            public System.Action Enter;
            public System.Action Exit;
            public void OnPointerEnter(PointerEventData eventData) => Enter?.Invoke();
            public void OnPointerExit(PointerEventData eventData) => Exit?.Invoke();
        }

        private readonly List<NodeButton> nodeButtons = new List<NodeButton>();

        // Connector lines per skill row; they ignite in the class accent once the row's skill is
        // unlocked (purchased or default-unlocked).
        private readonly List<(SkillTreeData.SkillNode skill, Image line)> connectors =
            new List<(SkillTreeData.SkillNode, Image)>();

        // The tree the current rows were built from. Rows rebuild whenever the model's tree
        // differs (runtime class selection swaps the whole tree).
        private SkillTreeData builtTree;

        // Class accent resolved per tree (Berserker gold / Arcanist violet). The tree asset name
        // is the only class marker SkillTreeData carries; unknown trees fall back to gold.
        private Color accent;
        private Color nodeBorder;
        private Color ownedFill;

        private void Start()
        {
            if (playerSkillTree != null)
            {
                playerSkillTree.OnChanged += HandleTreeChanged;
            }

            ApplyTexts();
            UiTextSource.LocaleTextsChanged += ApplyTexts;

            if (windowRoot != null)
            {
                windowRoot.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            UiTextSource.LocaleTextsChanged -= ApplyTexts;
            if (playerSkillTree != null)
            {
                playerSkillTree.OnChanged -= HandleTreeChanged;
            }
        }

        /// <summary>
        /// (Re)applies the static title and rebuilds the rows, because every row caches its
        /// label strings (skill names, Unlock, enhancement names) at build time. Called at
        /// Start and again whenever localization finishes initializing or the locale changes.
        /// </summary>
        private void ApplyTexts()
        {
            if (titleText != null)
            {
                titleText.text = UiTextSource.Get("ui.skilltree.title");
            }

            builtTree = null;
            TryBuildRows();
            Refresh();
        }

        /// <summary>True while the skill tree window is visible (PauseMenuUI's ESC close-first pass).</summary>
        public bool IsOpen => windowRoot != null && windowRoot.activeSelf;

        /// <summary>Closes the window (same as the K-key toggle-off).</summary>
        public void Close()
        {
            if (windowRoot != null)
            {
                windowRoot.SetActive(false);
            }
            ItemTooltipUI.Hide();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.kKey.wasPressedThisFrame && windowRoot != null)
            {
                bool show = !windowRoot.activeSelf;
                windowRoot.SetActive(show);
                if (show)
                {
                    Refresh();
                }
                else
                {
                    ItemTooltipUI.Hide();
                }
            }

            if (pointsText != null && progression != null && windowRoot != null && windowRoot.activeSelf)
            {
                int points = progression.SkillPoints;
                pointsText.text = UiTextSource.Get("ui.skilltree.points_prefix") + points;
                // Design: remaining points are the window's key number - accent while any
                // remain, ash-gray at zero.
                pointsText.color = points > 0 ? accent : (Color)new Color32(0x6E, 0x66, 0x5C, 0xFF);
            }
        }

        private void HandleTreeChanged()
        {
            TryBuildRows();
            Refresh();
        }

        /// <summary>
        /// Builds the rows for the current tree, rebuilding from scratch when the tree changed
        /// (the class select screen can swap the class - and therefore the tree - at runtime).
        /// </summary>
        private void TryBuildRows()
        {
            if (playerSkillTree == null || playerSkillTree.Model == null || playerSkillTree.Model.Tree == null)
            {
                return;
            }

            if (playerSkillTree.Model.Tree == builtTree)
            {
                return;
            }

            if (rowsParent == null || nodeButtonPrefab == null)
            {
                Debug.LogError("SkillTreeUI is missing rowsParent/nodeButtonPrefab; the tree cannot be built.", this);
                return;
            }

            ResolveClassTheme(playerSkillTree.Model.Tree);
            ClearRows();
            foreach (SkillTreeData.SkillNode node in playerSkillTree.Model.Tree.Nodes)
            {
                BuildRow(node);
            }
            builtTree = playerSkillTree.Model.Tree;
        }

        private void ResolveClassTheme(SkillTreeData tree)
        {
            bool arcanist = tree != null
                && tree.name.IndexOf("Arcanist", System.StringComparison.OrdinalIgnoreCase) >= 0;
            accent = arcanist ? UiTheme.ArcanistAccent : UiTheme.BerserkerAccent;
            nodeBorder = arcanist ? UiTheme.ArcanistNodeBorder : UiTheme.BerserkerNodeBorder;
            ownedFill = arcanist ? UiTheme.ArcanistNodeFill : UiTheme.BerserkerNodeFill;
        }

        /// <summary>Destroys every built row and forgets its buttons, ahead of a rebuild.</summary>
        private void ClearRows()
        {
            nodeButtons.Clear();
            connectors.Clear();
            ItemTooltipUI.Hide();
            if (rowsParent == null)
            {
                return;
            }

            for (int i = rowsParent.childCount - 1; i >= 0; i--)
            {
                Destroy(rowsParent.GetChild(i).gameObject);
            }
        }

        private void BuildRow(SkillTreeData.SkillNode node)
        {
            var row = new GameObject("Row_" + node.NodeId, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(rowsParent, false);

            var layout = row.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = 8f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            row.GetComponent<LayoutElement>().preferredHeight = 44f;

            // Skill name label (fixed width column).
            var nameGo = new GameObject("SkillName", typeof(RectTransform));
            nameGo.transform.SetParent(row.transform, false);
            var nameText = nameGo.AddComponent<TextMeshProUGUI>();
            nameText.fontSize = 16f;
            nameText.alignment = TextAlignmentOptions.MidlineLeft;
            nameText.color = UiTheme.TextPrimary;
            nameText.raycastTarget = false;
            nameText.text = node.Skill != null ? UiTextSource.Get(node.Skill.SkillNameKey) : node.NodeId;
            ((RectTransform)nameGo.transform).sizeDelta = new Vector2(150f, 40f);

            // Unlock button (skipped for default-unlocked skills such as the basic attack).
            if (!node.UnlockedByDefault)
            {
                AddConnector(row.transform, node);
                AddNodeButton(row.transform, node.NodeId, UiTextSource.Get("ui.skilltree.unlock"), node.UnlockCost);
            }

            foreach (SkillTreeData.Enhancement enhancement in node.Enhancements)
            {
                AddConnector(row.transform, node);
                AddNodeButton(row.transform, enhancement.NodeId, UiTextSource.Get(enhancement.NameKey), enhancement.Cost);
            }
        }

        /// <summary>Thin connector line between a row's nodes (design: ignites with the skill's unlock).</summary>
        private void AddConnector(Transform row, SkillTreeData.SkillNode skill)
        {
            var go = new GameObject("Connector", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            go.transform.SetParent(row, false);
            var layoutElement = go.GetComponent<LayoutElement>();
            layoutElement.preferredWidth = 12f;
            layoutElement.preferredHeight = 2f;
            ((RectTransform)go.transform).sizeDelta = new Vector2(12f, 2f);
            var image = go.GetComponent<Image>();
            image.color = UiTheme.FrameLineSoft;
            image.raycastTarget = false;
            connectors.Add((skill, image));
        }

        private void AddNodeButton(Transform row, string nodeId, string label, int cost)
        {
            GameObject buttonGo = Instantiate(nodeButtonPrefab, row);
            var button = buttonGo.GetComponent<Button>();
            var text = buttonGo.GetComponentInChildren<TMP_Text>();
            if (button == null || text == null)
            {
                Debug.LogError("SkillNodeButton prefab must carry a Button and a child TMP label.", buttonGo);
                return;
            }

            // State border. The prefab gains its Outline through Apply UI Theme; instances built
            // before that pass ran still get one here so the state language never goes missing.
            var border = buttonGo.GetComponent<Outline>();
            if (border == null)
            {
                border = buttonGo.AddComponent<Outline>();
                border.effectDistance = new Vector2(1f, -1f);
            }

            // The node's own state colors carry the design language; the ColorBlock only adds
            // hover/press feedback on top (see UiTheme.NodeButtonColors).
            button.colors = UiTheme.NodeButtonColors();

            var entry = new NodeButton
            {
                NodeId = nodeId,
                LabelText = label,
                Cost = cost,
                Button = button,
                Label = text,
                Background = buttonGo.GetComponent<Image>(),
                Border = border,
            };
            button.onClick.AddListener(() =>
            {
                if (playerSkillTree != null && playerSkillTree.TryPurchase(entry.NodeId))
                {
                    Refresh();
                }
            });

            var hover = buttonGo.AddComponent<NodeHover>();
            hover.Enter = () => ShowNodeTooltip(entry);
            hover.Exit = ItemTooltipUI.Hide;

            nodeButtons.Add(entry);
        }

        private NodeState GetState(NodeButton entry, int points)
        {
            if (playerSkillTree.Model.IsPurchased(entry.NodeId))
            {
                return NodeState.Owned;
            }
            if (playerSkillTree.Model.CanPurchase(entry.NodeId, points))
            {
                return NodeState.Available;
            }
            // Prerequisites satisfied but the wallet is short = Insufficient; otherwise the node
            // is gated behind its skill unlock.
            return playerSkillTree.Model.CanPurchase(entry.NodeId, int.MaxValue)
                ? NodeState.InsufficientPoints
                : NodeState.Locked;
        }

        private void ShowNodeTooltip(NodeButton entry)
        {
            if (playerSkillTree == null || playerSkillTree.Model == null)
            {
                return;
            }

            int points = progression != null ? progression.SkillPoints : 0;
            NodeState state = GetState(entry, points);

            string stateKey;
            Color titleColor;
            switch (state)
            {
                case NodeState.Owned:
                    stateKey = "ui.skilltree.state.owned";
                    titleColor = accent;
                    break;
                case NodeState.Available:
                    stateKey = "ui.skilltree.state.available";
                    titleColor = UiTheme.TextPrimary;
                    break;
                case NodeState.InsufficientPoints:
                    stateKey = "ui.skilltree.state.insufficient";
                    titleColor = UiTheme.TextMuted;
                    break;
                default:
                    stateKey = "ui.skilltree.state.locked";
                    titleColor = UiTheme.TextMuted;
                    break;
            }

            string body = UiTextSource.Get("ui.skilltree.cost_prefix") + entry.Cost
                + "\n" + UiTextSource.Get(stateKey);
            ItemTooltipUI.ShowText(entry.LabelText, titleColor, body);
        }

        private void Refresh()
        {
            if (playerSkillTree == null || playerSkillTree.Model == null)
            {
                return;
            }

            int points = progression != null ? progression.SkillPoints : 0;
            foreach (NodeButton entry in nodeButtons)
            {
                NodeState state = GetState(entry, points);
                bool owned = state == NodeState.Owned;
                entry.Label.text = owned
                    ? $"{entry.LabelText} - {UiTextSource.Get("ui.skilltree.owned")}"
                    : $"{entry.LabelText} ({entry.Cost})";
                entry.Button.interactable = state == NodeState.Available;

                // Design node states, flattened to fill + border + label color.
                switch (state)
                {
                    case NodeState.Owned:
                        SetNodeVisual(entry, ownedFill, accent, accent);
                        break;
                    case NodeState.Available:
                        SetNodeVisual(entry, UiTheme.PanelDeep, nodeBorder, UiTheme.TextPrimary);
                        break;
                    case NodeState.InsufficientPoints:
                        SetNodeVisual(entry, UiTheme.PanelDeep, UiTheme.FrameLine, UiTheme.TextDisabled);
                        break;
                    default: // Locked
                        SetNodeVisual(entry, new Color(UiTheme.PanelDeep.r, UiTheme.PanelDeep.g, UiTheme.PanelDeep.b, 0.55f),
                            UiTheme.NodeLockedBorder, UiTheme.TextDisabled);
                        break;
                }
            }

            foreach (var (skill, line) in connectors)
            {
                if (line == null)
                {
                    continue;
                }
                bool unlocked = skill.UnlockedByDefault || playerSkillTree.Model.IsPurchased(skill.NodeId);
                line.color = unlocked
                    ? new Color(accent.r, accent.g, accent.b, 0.7f)
                    : UiTheme.FrameLineSoft;
            }
        }

        private static void SetNodeVisual(NodeButton entry, Color fill, Color border, Color labelColor)
        {
            if (entry.Background != null)
            {
                entry.Background.color = fill;
            }
            if (entry.Border != null)
            {
                entry.Border.effectColor = border;
            }
            if (entry.Label != null)
            {
                entry.Label.color = labelColor;
            }
        }
    }
}
