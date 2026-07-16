using System.Collections.Generic;
using UnityEngine;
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

        // One entry per purchasable node button, refreshed on every change.
        private sealed class NodeButton
        {
            public string NodeId;
            public string LabelText;
            public int Cost;
            public Button Button;
            public TMP_Text Label;
        }

        private readonly List<NodeButton> nodeButtons = new List<NodeButton>();

        // The tree the current rows were built from. Rows rebuild whenever the model's tree
        // differs (runtime class selection swaps the whole tree).
        private SkillTreeData builtTree;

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
            }

            if (pointsText != null && progression != null && windowRoot != null && windowRoot.activeSelf)
            {
                pointsText.text = UiTextSource.Get("ui.skilltree.points_prefix") + progression.SkillPoints;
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

            ClearRows();
            foreach (SkillTreeData.SkillNode node in playerSkillTree.Model.Tree.Nodes)
            {
                BuildRow(node);
            }
            builtTree = playerSkillTree.Model.Tree;
        }

        /// <summary>Destroys every built row and forgets its buttons, ahead of a rebuild.</summary>
        private void ClearRows()
        {
            nodeButtons.Clear();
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
            nameText.color = Color.white;
            nameText.raycastTarget = false;
            nameText.text = node.Skill != null ? UiTextSource.Get(node.Skill.SkillNameKey) : node.NodeId;
            ((RectTransform)nameGo.transform).sizeDelta = new Vector2(150f, 40f);

            // Unlock button (skipped for default-unlocked skills such as the basic attack).
            if (!node.UnlockedByDefault)
            {
                AddNodeButton(row.transform, node.NodeId, UiTextSource.Get("ui.skilltree.unlock"), node.UnlockCost);
            }

            foreach (SkillTreeData.Enhancement enhancement in node.Enhancements)
            {
                AddNodeButton(row.transform, enhancement.NodeId, UiTextSource.Get(enhancement.NameKey), enhancement.Cost);
            }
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

            var entry = new NodeButton { NodeId = nodeId, LabelText = label, Cost = cost, Button = button, Label = text };
            button.onClick.AddListener(() =>
            {
                if (playerSkillTree != null && playerSkillTree.TryPurchase(entry.NodeId))
                {
                    Refresh();
                }
            });
            nodeButtons.Add(entry);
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
                bool purchased = playerSkillTree.Model.IsPurchased(entry.NodeId);
                if (purchased)
                {
                    entry.Label.text = $"<color=#77cc77>{entry.LabelText} - {UiTextSource.Get("ui.skilltree.owned")}</color>";
                    entry.Button.interactable = false;
                }
                else
                {
                    entry.Label.text = $"{entry.LabelText} ({entry.Cost})";
                    entry.Button.interactable = playerSkillTree.Model.CanPurchase(entry.NodeId, points);
                }
            }
        }
    }
}
