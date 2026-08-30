using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using AshenVeil.Passives;
using AshenVeil.Player;
using AshenVeil.Progression;

namespace AshenVeil.UI
{
    /// <summary>
    /// Full-screen Berserker passive graph. The graph is built once from PassiveTreeData and only
    /// state colors/labels refresh after a purchase, reset, level change, or locale change.
    /// K toggles the window; drag pans and the mouse wheel zooms a single content container.
    /// </summary>
    public sealed class PassiveTreeUI : MonoBehaviour
    {
        [SerializeField] private PlayerPassiveTree playerPassiveTree;
        [SerializeField] private PlayerProgression progression;
        [SerializeField] private GameObject windowRoot;
        [SerializeField] private RectTransform viewport;
        [SerializeField] private RectTransform graphContent;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text pointsText;
        [SerializeField] private TMP_Text budgetText;
        [SerializeField] private TMP_Text hintsText;
        [SerializeField] private TMP_Text resetLabel;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button resetButton;
        [SerializeField] private Sprite nodeSprite;

        private sealed class NodeView
        {
            public PassiveNodeData Data;
            public Button Button;
            public Image Fill;
            public Outline Ring;
        }

        private sealed class EdgeView
        {
            public PassiveEdgeData Data;
            public readonly List<Image> Segments = new List<Image>();
        }

        private readonly Dictionary<string, NodeView> nodeViews = new Dictionary<string, NodeView>();
        private readonly List<EdgeView> edgeViews = new List<EdgeView>();
        private PassiveTreeData builtTree;
        private float zoom = 1f;

        public bool IsOpen => windowRoot != null && windowRoot.activeSelf;

        private void Start()
        {
            if (playerPassiveTree != null)
            {
                playerPassiveTree.OnChanged += HandleChanged;
            }
            if (progression != null)
            {
                progression.OnChanged += HandleChanged;
            }
            UiTextSource.LocaleTextsChanged += HandleLocaleChanged;

            if (closeButton != null)
            {
                closeButton.onClick.AddListener(Close);
            }
            if (resetButton != null)
            {
                resetButton.onClick.AddListener(ResetPassives);
            }
            if (viewport != null)
            {
                var input = viewport.GetComponent<PassiveTreeInputSurface>();
                if (input == null)
                {
                    input = viewport.gameObject.AddComponent<PassiveTreeInputSurface>();
                }
                input.Bind(this);
            }

            ApplyTexts();
            if (windowRoot != null)
            {
                windowRoot.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            UiTextSource.LocaleTextsChanged -= HandleLocaleChanged;
            if (playerPassiveTree != null)
            {
                playerPassiveTree.OnChanged -= HandleChanged;
            }
            if (progression != null)
            {
                progression.OnChanged -= HandleChanged;
            }
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.kKey.wasPressedThisFrame || Time.timeScale == 0f)
            {
                return;
            }

            if (IsOpen)
            {
                Close();
            }
            else
            {
                Open();
            }
        }

        public void Open()
        {
            if (windowRoot == null)
            {
                return;
            }

            InventoryPanelUI inventory = FindFirstObjectByType<InventoryPanelUI>(FindObjectsInactive.Include);
            if (inventory != null && inventory.IsOpen)
            {
                inventory.Close();
            }
            RunePanelUI runes = FindFirstObjectByType<RunePanelUI>(FindObjectsInactive.Include);
            if (runes != null && runes.IsOpen)
            {
                runes.Close();
            }

            EnsureGraphBuilt();
            Refresh();
            windowRoot.SetActive(true);
        }

        public void Close()
        {
            if (windowRoot != null)
            {
                windowRoot.SetActive(false);
            }
            ItemTooltipUI.Hide();
        }

        internal void Pan(Vector2 screenDelta)
        {
            if (graphContent == null)
            {
                return;
            }
            Canvas canvas = graphContent.GetComponentInParent<Canvas>();
            float scale = canvas != null ? Mathf.Max(0.01f, canvas.scaleFactor) : 1f;
            graphContent.anchoredPosition += screenDelta / scale;
            Vector2 p = graphContent.anchoredPosition;
            p.x = Mathf.Clamp(p.x, -1100f, 1100f);
            p.y = Mathf.Clamp(p.y, -900f, 900f);
            graphContent.anchoredPosition = p;
        }

        internal void Zoom(float scrollDelta)
        {
            if (graphContent == null || Mathf.Approximately(scrollDelta, 0f))
            {
                return;
            }
            zoom = Mathf.Clamp(zoom + Mathf.Sign(scrollDelta) * 0.1f, 0.65f, 1.55f);
            graphContent.localScale = Vector3.one * zoom;
        }

        private void ResetPassives()
        {
            playerPassiveTree?.ResetAllPassives();
            Refresh();
        }

        private void HandleChanged()
        {
            EnsureGraphBuilt();
            Refresh();
        }

        private void HandleLocaleChanged()
        {
            ApplyTexts();
            Refresh();
        }

        private void ApplyTexts()
        {
            if (titleText != null) titleText.text = UiTextSource.Get("ui.passive.title");
            if (budgetText != null) budgetText.text = UiTextSource.Get("ui.passive.budget");
            if (hintsText != null) hintsText.text = UiTextSource.Get("ui.passive.hints");
            if (resetLabel != null) resetLabel.text = UiTextSource.Get("ui.passive.reset");
        }

        private void EnsureGraphBuilt()
        {
            PassiveTreeData tree = playerPassiveTree != null && playerPassiveTree.Model != null
                ? playerPassiveTree.Model.Tree
                : null;
            if (tree == null || tree == builtTree || graphContent == null)
            {
                return;
            }

            ClearGraph();
            var positions = new Dictionary<string, Vector2>();
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
            Vector2 max = new Vector2(float.MinValue, float.MinValue);
            foreach (PassiveNodeData node in tree.Nodes)
            {
                if (node == null)
                {
                    continue;
                }
                Vector2 p = new Vector2(node.Position.x, -node.Position.y) * 1.42f;
                positions[node.NodeId] = p;
                min = Vector2.Min(min, p);
                max = Vector2.Max(max, p);
            }
            Vector2 center = (min + max) * 0.5f;
            var ids = new List<string>(positions.Keys);
            foreach (string id in ids)
            {
                positions[id] -= center;
            }
            graphContent.sizeDelta = (max - min) + new Vector2(520f, 420f);
            graphContent.anchoredPosition = Vector2.zero;
            graphContent.localScale = Vector3.one;
            zoom = 1f;

            foreach (PassiveEdgeData edge in tree.Edges)
            {
                if (edge == null || !positions.TryGetValue(edge.NodeA, out Vector2 a)
                    || !positions.TryGetValue(edge.NodeB, out Vector2 b))
                {
                    continue;
                }
                edgeViews.Add(CreateEdge(edge, a, b));
            }
            foreach (PassiveNodeData node in tree.Nodes)
            {
                if (node != null && positions.TryGetValue(node.NodeId, out Vector2 p))
                {
                    nodeViews[node.NodeId] = CreateNode(node, p);
                }
            }

            builtTree = tree;
        }

        private void ClearGraph()
        {
            nodeViews.Clear();
            edgeViews.Clear();
            builtTree = null;
            for (int i = graphContent.childCount - 1; i >= 0; i--)
            {
                Destroy(graphContent.GetChild(i).gameObject);
            }
        }

        private EdgeView CreateEdge(PassiveEdgeData edge, Vector2 a, Vector2 b)
        {
            var view = new EdgeView { Data = edge };
            Vector2 delta = b - a;
            float length = delta.magnitude;
            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
            int segmentCount = edge.IsCross ? Mathf.Max(2, Mathf.FloorToInt(length / 24f)) : 1;

            for (int i = 0; i < segmentCount; i++)
            {
                if (edge.IsCross && (i & 1) == 1)
                {
                    continue;
                }
                float start = edge.IsCross ? (float)i / segmentCount : 0f;
                float end = edge.IsCross ? (float)(i + 1) / segmentCount : 1f;
                Vector2 p0 = Vector2.Lerp(a, b, start);
                Vector2 p1 = Vector2.Lerp(a, b, end);
                GameObject go = new GameObject("Edge", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(graphContent, false);
                RectTransform rt = (RectTransform)go.transform;
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = (p0 + p1) * 0.5f;
                rt.sizeDelta = new Vector2(Vector2.Distance(p0, p1), edge.IsCross ? 2f : 3f);
                rt.localRotation = Quaternion.Euler(0f, 0f, angle);
                Image image = go.GetComponent<Image>();
                image.raycastTarget = false;
                view.Segments.Add(image);
            }
            return view;
        }

        private NodeView CreateNode(PassiveNodeData node, Vector2 position)
        {
            float size = node.Kind == PassiveNodeKind.Keystone ? 68f
                : node.Kind == PassiveNodeKind.Major ? 49f : 34f;
            GameObject go = new GameObject("Node_" + node.NodeId, typeof(RectTransform),
                typeof(Image), typeof(Button), typeof(Outline), typeof(EventTrigger));
            go.transform.SetParent(graphContent, false);
            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = position;
            rt.sizeDelta = Vector2.one * size;

            Image fill = go.GetComponent<Image>();
            fill.sprite = nodeSprite;
            fill.preserveAspect = true;
            Button button = go.GetComponent<Button>();
            button.targetGraphic = fill;
            button.transition = Selectable.Transition.None;
            Outline ring = go.GetComponent<Outline>();
            ring.effectDistance = node.Kind == PassiveNodeKind.Keystone
                ? new Vector2(3f, -3f)
                : new Vector2(2f, -2f);

            var view = new NodeView { Data = node, Button = button, Fill = fill, Ring = ring };
            button.onClick.AddListener(() => Purchase(view));
            EventTrigger trigger = go.GetComponent<EventTrigger>();
            AddTrigger(trigger, EventTriggerType.PointerEnter, _ => ShowTooltip(view));
            AddTrigger(trigger, EventTriggerType.PointerExit, _ => ItemTooltipUI.Hide());
            return view;
        }

        private void Purchase(NodeView view)
        {
            if (view != null && view.Data != null && playerPassiveTree != null
                && playerPassiveTree.TryPurchase(view.Data.NodeId))
            {
                Refresh();
            }
        }

        private void ShowTooltip(NodeView view)
        {
            if (view == null || view.Data == null)
            {
                return;
            }
            string baseKey = view.Data.NameKey;
            string title = UiTextSource.Get(baseKey + ".name");
            string state = GetStateKey(view.Data);
            string cost = view.Data.Cost == 0
                ? UiTextSource.Get("ui.passive.entry")
                : UiTextSource.Get("ui.passive.cost");
            string body = UiTextSource.Get(baseKey + ".desc") + "\n\n" + cost + " · "
                + UiTextSource.Get(state);
            ItemTooltipUI.ShowText(title, GetStateColor(view.Data), body);
        }

        private void Refresh()
        {
            if (playerPassiveTree == null || playerPassiveTree.Model == null)
            {
                return;
            }
            int available = playerPassiveTree.AvailablePoints;
            if (pointsText != null)
            {
                pointsText.text = string.Format(UiTextSource.Get("ui.passive.points"), available);
                pointsText.color = available > 0 ? new Color32(0xFF, 0xCE, 0x8F, 0xFF)
                    : new Color32(0x75, 0x70, 0x68, 0xFF);
            }

            foreach (NodeView view in nodeViews.Values)
            {
                Color fill = GetStateColor(view.Data);
                bool owned = playerPassiveTree.Model.IsOwned(view.Data.NodeId);
                view.Fill.color = fill;
                view.Ring.effectColor = owned
                    ? new Color32(0xFF, 0xCE, 0x8F, 0xFF)
                    : new Color(fill.r, fill.g, fill.b, 0.9f);
                view.Button.interactable = playerPassiveTree.Model.CanPurchase(
                    view.Data.NodeId, progression != null ? progression.Level : 1);
            }

            foreach (EdgeView edge in edgeViews)
            {
                bool active = playerPassiveTree.Model.IsOwned(edge.Data.NodeA)
                    && playerPassiveTree.Model.IsOwned(edge.Data.NodeB);
                Color color = active
                    ? new Color32(0xF0, 0x9D, 0x3C, 0xD8)
                    : edge.Data.IsCross
                        ? new Color32(0x78, 0x5E, 0x37, 0xA0)
                        : new Color32(0x42, 0x40, 0x3D, 0xA0);
                foreach (Image segment in edge.Segments)
                {
                    if (segment != null) segment.color = color;
                }
            }
        }

        private string GetStateKey(PassiveNodeData node)
        {
            if (playerPassiveTree.Model.IsOwned(node.NodeId)) return "ui.passive.state.owned";
            int level = progression != null ? progression.Level : 1;
            if (playerPassiveTree.Model.CanPurchase(node.NodeId, level)) return "ui.passive.state.available";
            if (playerPassiveTree.Model.CanPurchase(node.NodeId, int.MaxValue)) return "ui.passive.state.insufficient";
            return "ui.passive.state.locked";
        }

        private Color GetStateColor(PassiveNodeData node)
        {
            if (playerPassiveTree.Model.IsOwned(node.NodeId)) return new Color32(0xF0, 0x9D, 0x3C, 0xFF);
            int level = progression != null ? progression.Level : 1;
            if (playerPassiveTree.Model.CanPurchase(node.NodeId, level)) return new Color32(0xB8, 0x8A, 0x48, 0xFF);
            if (playerPassiveTree.Model.CanPurchase(node.NodeId, int.MaxValue)) return new Color32(0x68, 0x37, 0x2F, 0xFF);
            return new Color32(0x2E, 0x30, 0x33, 0xD8);
        }

        private static void AddTrigger(EventTrigger trigger, EventTriggerType type,
            UnityEngine.Events.UnityAction<BaseEventData> action)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(action);
            trigger.triggers.Add(entry);
        }
    }
}
