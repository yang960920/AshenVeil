using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AshenVeil.EditorTools
{
    /// <summary>Edit-time eight-neighbour shortest paths on rendered floor and solid collision.
    /// Diagonals cannot cut corners. All physics queries are scoped to the supplied scene.</summary>
    public sealed class DungeonTraversalBake
    {
        [MenuItem("AshenVeil/Validation/Measure Active Dungeon Route")]
        public static void MeasureActiveDungeon()
        {
            Scene current = SceneManager.GetActiveScene();
            Transform root = current.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>())
                .Single(t => t.name == "DungeonArt_RuinCaveVerticalSlice");
            var boss = root.GetComponentInChildren<AshenVeil.Boss.BossController>();
            Physics2D.SyncTransforms();
            var bake = new DungeonTraversalBake(current, root);
            bake.Explore(new Vector2(28.9f, -4.4f));
            Debug.Log($"Dungeon route measurement: {current.name}: {Length(bake.PathTo(boss.transform.position)):F2}u.");
        }

        public const float Step = 0.45f;
        private readonly Scene scene;
        private readonly Floor[] floors;
        private readonly Dictionary<Vector2Int, bool> walkable = new Dictionary<Vector2Int, bool>();
        private readonly Dictionary<Vector2Int, float> distance = new Dictionary<Vector2Int, float>();
        private readonly Dictionary<Vector2Int, Vector2Int> previous = new Dictionary<Vector2Int, Vector2Int>();
        private Vector2Int origin;
        private readonly int mask = LayerMask.GetMask("Obstacle");
        private static readonly Vector2Int[] offsets =
        {
            new Vector2Int(1,0), new Vector2Int(0,1), new Vector2Int(-1,0), new Vector2Int(0,-1),
            new Vector2Int(1,1), new Vector2Int(-1,1), new Vector2Int(-1,-1), new Vector2Int(1,-1),
        };
        private struct Floor
        {
            public Vector4 Y, Top, Bottom;
            public Bounds Bounds;
            public bool Contains(Vector2 p, float margin)
            {
                if (p.y < Y.y + margin || p.y > Y.x - margin
                    || p.x < Bounds.min.x || p.x > Bounds.max.x
                    || p.y < Bounds.min.y || p.y > Bounds.max.y) return false;
                float t = Mathf.InverseLerp(Y.x, Y.y, p.y);
                return p.x >= Mathf.Lerp(Top.x, Bottom.x, t) + margin
                    && p.x <= Mathf.Lerp(Top.y, Bottom.y, t) - margin;
            }
        }

        public DungeonTraversalBake(Scene scene, Transform root)
        {
            this.scene = scene;
            floors = root.GetComponentsInChildren<SpriteRenderer>().Where(s => s.name.Contains("Underlay")
                && s.sharedMaterial != null && s.sharedMaterial.HasProperty("_ClipToRoom")
                && s.sharedMaterial.GetFloat("_ClipToRoom") > 0.5f).Select(s => new Floor
                {
                    Y = s.sharedMaterial.GetVector("_RoomYLimits"),
                    Top = s.sharedMaterial.GetVector("_RoomXTop"),
                    Bottom = s.sharedMaterial.GetVector("_RoomXBottom"), Bounds = s.bounds,
                }).ToArray();
            if (floors.Length == 0 || mask == 0) throw new InvalidOperationException("Traversal floor/obstacle layer missing.");
        }

        private bool Walkable(Vector2Int cell)
        {
            if (walkable.TryGetValue(cell, out bool value)) return value;
            Vector2 p = World(cell);
            value = floors.Any(f => f.Contains(p, 0.275f))
                && !Physics2D.OverlapBoxAll(p, new Vector2(0.55f, 0.5f), 0f, mask)
                    .Any(c => !c.isTrigger && c.enabled && c.gameObject.scene == scene);
            walkable.Add(cell, value);
            return value;
        }

        public bool IsClear(Vector2 point, float radius)
        {
            return floors.Any(f => f.Contains(point, radius))
                && !Physics2D.OverlapCircleAll(point, radius, mask)
                    .Any(c => !c.isTrigger && c.enabled && c.gameObject.scene == scene);
        }

        public void Explore(Vector2 start)
        {
            distance.Clear(); previous.Clear();
            origin = Nearest(start);
            var pending = new SortedSet<(float cost, int x, int y)>();
            distance[origin] = 0f;
            pending.Add((0f, origin.x, origin.y));
            while (pending.Count > 0)
            {
                var current = pending.Min;
                pending.Remove(current);
                var cell = new Vector2Int(current.x, current.y);
                if (current.cost > distance[cell]) continue;
                foreach (Vector2Int offset in offsets)
                {
                    Vector2Int next = cell + offset;
                    if (!Walkable(next)) continue;
                    if (offset.x != 0 && offset.y != 0
                        && (!Walkable(cell + new Vector2Int(offset.x, 0))
                            || !Walkable(cell + new Vector2Int(0, offset.y)))) continue;
                    float cost = current.cost + Step * (offset.x != 0 && offset.y != 0 ? 1.41421356f : 1f);
                    if (distance.TryGetValue(next, out float old) && old <= cost) continue;
                    distance[next] = cost;
                    previous[next] = cell;
                    pending.Add((cost, next.x, next.y));
                }
            }
        }

        public Vector2 Farthest(Func<Vector2, bool> eligible)
        {
            foreach (var item in distance.OrderByDescending(pair => pair.Value))
                if (eligible(World(item.Key))) return World(item.Key);
            throw new InvalidOperationException($"Final chamber is unreachable from entry; explored {distance.Count} cells.");
        }

        public List<Vector2> PathTo(Vector2 goal)
        {
            Vector2Int cell = Nearest(goal);
            if (!distance.ContainsKey(cell)) throw new InvalidOperationException($"Unreachable route target {goal}.");
            var path = new List<Vector2> { World(cell) };
            while (cell != origin) { cell = previous[cell]; path.Add(World(cell)); }
            path.Reverse();
            // Preserve every change of direction, without saving thousands of collinear anchors.
            var compact = new List<Vector2> { path[0] };
            for (int i = 1; i < path.Count - 1; i++)
                if (Vector2.Dot((path[i] - path[i-1]).normalized, (path[i+1] - path[i]).normalized) < 0.999f)
                    compact.Add(path[i]);
            compact.Add(path[path.Count - 1]);
            return compact;
        }

        public Vector2 SafeWaypointOnPath(List<Vector2> path, float target)
        {
            // At most 3u along the route from the exact third; retain the existing arrival offset.
            for (float offset = 0f; offset <= 3f; offset += 0.15f)
                foreach (float sign in new[] { 1f, -1f })
                {
                    Vector2 p = PointAt(path, target + sign * offset);
                    if (IsClear(p, 1.15f) && IsClear(p + new Vector2(0f, -1.45f), 0.4f)) return p;
                }
            throw new InvalidOperationException($"No safe gateway within 3u of route distance {target:F1}.");
        }

        private Vector2Int Nearest(Vector2 p)
        {
            var center = new Vector2Int(Mathf.RoundToInt(p.x / Step), Mathf.RoundToInt(p.y / Step));
            Vector2Int best = center;
            float nearest = float.PositiveInfinity;
            for (int x = -2; x <= 2; x++) for (int y = -2; y <= 2; y++)
            {
                Vector2Int c = center + new Vector2Int(x, y);
                float d = (World(c) - p).sqrMagnitude;
                if (d < nearest && Walkable(c)) { nearest = d; best = c; }
            }
            if (nearest > Step * Step * 2.1f) throw new InvalidOperationException($"No walkable cell at {p}.");
            return best;
        }

        private static Vector2 World(Vector2Int cell) => (Vector2)cell * Step;
        public static float Length(IReadOnlyList<Vector2> path)
        {
            float length = 0f;
            for (int i = 1; i < path.Count; i++) length += Vector2.Distance(path[i-1], path[i]);
            return length;
        }
        public static Vector2 PointAt(IReadOnlyList<Vector2> path, float distance)
        {
            for (int i = 1; i < path.Count; i++)
            {
                float segment = Vector2.Distance(path[i-1], path[i]);
                if (distance <= segment) return Vector2.Lerp(path[i-1], path[i], Mathf.Clamp01(distance / segment));
                distance -= segment;
            }
            return path[path.Count - 1];
        }
    }
}
