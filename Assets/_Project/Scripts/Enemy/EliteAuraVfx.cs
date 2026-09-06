using UnityEngine;
using AshenVeil.Combat;

namespace AshenVeil.Enemy
{
    /// <summary>
    /// Lightweight presentation shared by elite enemies. The visual is generated once at
    /// runtime from small procedural sprites, so every animation state can reuse it without
    /// baking effects into the character sheets or allocating particles every frame.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EliteAuraVfx : MonoBehaviour
    {
        private const int MoteCount = 5;
        private const float DeathFadeSeconds = 0.45f;
        private const float AbilityPulseSeconds = 0.6f;

        private static Sprite softAuraSprite;
        private static Sprite sigilSprite;
        private static Sprite pulseSprite;
        private static Sprite moteSprite;
        private static readonly string[] MoteNames =
        {
            "Mote_01", "Mote_02", "Mote_03", "Mote_04", "Mote_05",
        };

        private readonly SpriteRenderer[] motes = new SpriteRenderer[MoteCount];
        private readonly float[] moteHorizontalOffsets = new float[MoteCount];
        private readonly float[] motePhases = new float[MoteCount];
        private readonly float[] moteSpeeds = new float[MoteCount];

        private Health health;
        private EnemyController controller;
        private EnemyPulse enemyPulse;
        private SpriteRenderer characterRenderer;
        private Transform visualRoot;
        private SpriteRenderer groundAura;
        private SpriteRenderer rotatingSigil;
        private SpriteRenderer pulseRing;

        private Color groundColor;
        private Color accentColor;
        private Color moteColor;
        private Vector3 abilityPulseTargetScale;
        private float phaseOffset;
        private float pulseElapsed;
        private float attackAccent;
        private float deathElapsed;
        private bool pulseActive;
        private bool configured;
        private bool dying;
        private bool subscribed;

        private void Awake()
        {
            ResolveReferences();
            enabled = false;
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        /// <summary>
        /// Activates the presentation only for elite definitions. Burning Warden receives an
        /// ember palette and its damaging pulse drives the large ring; aura-support elites use
        /// a restrained cursed-violet palette. Gameplay data is read-only.
        /// </summary>
        public void Configure(EnemyData data)
        {
            if (data == null || !data.IsElite)
            {
                configured = false;
                SetVisualsActive(false);
                enabled = false;
                return;
            }

            ResolveReferences();
            EnsureVisuals();
            ConfigurePalette(data);

            float worldScaleX = Mathf.Max(0.01f, Mathf.Abs(transform.lossyScale.x));
            float worldScaleY = Mathf.Max(0.01f, Mathf.Abs(transform.lossyScale.y));
            float pulseRadius = data.PulseRadius > 0f ? data.PulseRadius : 1.8f;
            abilityPulseTargetScale = new Vector3(
                pulseRadius / worldScaleX,
                pulseRadius / worldScaleY,
                1f);

            phaseOffset = (Mathf.Abs(GetInstanceID()) % 1000) * 0.006283185f;
            pulseElapsed = 0f;
            attackAccent = 0f;
            deathElapsed = 0f;
            pulseActive = false;
            dying = false;
            configured = true;
            SetVisualsActive(true);
            ApplyBaseColors(1f);

            enabled = true;
            Subscribe();
        }

        private void ResolveReferences()
        {
            if (health == null) health = GetComponent<Health>();
            if (controller == null) controller = GetComponent<EnemyController>();
            if (enemyPulse == null) enemyPulse = GetComponent<EnemyPulse>();
            if (characterRenderer == null) characterRenderer = GetComponent<SpriteRenderer>();
        }

        private void Subscribe()
        {
            if (subscribed || !configured)
            {
                return;
            }

            if (health != null) health.OnDied += HandleDeath;
            if (controller != null) controller.OnContactAttack += HandleContactAttack;
            if (enemyPulse != null) enemyPulse.OnPulse += HandleAbilityPulse;
            subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!subscribed)
            {
                return;
            }

            if (health != null) health.OnDied -= HandleDeath;
            if (controller != null) controller.OnContactAttack -= HandleContactAttack;
            if (enemyPulse != null) enemyPulse.OnPulse -= HandleAbilityPulse;
            subscribed = false;
        }

        private void HandleContactAttack(Vector2 direction)
        {
            attackAccent = 1f;
        }

        private void HandleAbilityPulse()
        {
            StartPulse();
        }

        private void HandleDeath()
        {
            if (dying)
            {
                return;
            }

            dying = true;
            deathElapsed = 0f;
            pulseActive = false;
            if (pulseRing != null) pulseRing.enabled = false;
        }

        private void Update()
        {
            if (!configured)
            {
                return;
            }

            // Runtime scene reloads can preserve the generated child hierarchy while clearing
            // this component's non-serialized renderer cache. Rebind that cache before any
            // per-frame access instead of repeatedly throwing from the first missing mote.
            if (!HasCompleteVisualCache())
            {
                EnsureVisuals();
                if (!HasCompleteVisualCache())
                {
                    enabled = false;
                    return;
                }
            }

            float deltaTime = Time.deltaTime;
            float fade = 1f;
            if (dying)
            {
                deathElapsed += deltaTime;
                fade = 1f - Mathf.Clamp01(deathElapsed / DeathFadeSeconds);
                if (fade <= 0f)
                {
                    SetVisualsActive(false);
                    enabled = false;
                    return;
                }
            }

            attackAccent = Mathf.MoveTowards(attackAccent, 0f, deltaTime * 3.5f);
            UpdateAura(Time.time + phaseOffset, fade);
            UpdatePulse(deltaTime, fade);
            UpdateMotes(Time.time + phaseOffset, fade);
        }

        private void UpdateAura(float time, float fade)
        {
            float breath = 1f + Mathf.Sin(time * 2.1f) * 0.035f;
            float accent = 1f + attackAccent * 0.12f;
            float sigilBreath = 1f + Mathf.Sin(time * 1.35f + 0.8f) * 0.018f;
            groundAura.transform.localScale = new Vector3(1.28f * breath, 0.50f * breath, 1f);
            rotatingSigil.transform.localScale = new Vector3(
                1.03f * accent * sigilBreath,
                0.40f * accent * sigilBreath,
                1f);
            // Rotating a flattened ellipse tilts it diagonally off the implied ground plane.
            // Keep the entire segmented sigil parallel to the shaded aura; its subtle scale
            // and alpha breathing retain motion without breaking the floor perspective.
            rotatingSigil.transform.localRotation = Quaternion.identity;

            SetRendererColor(groundAura, groundColor, fade * (0.92f + attackAccent * 0.08f));
            float sigilShimmer = 0.68f + Mathf.Sin(time * 1.7f) * 0.04f;
            SetRendererColor(rotatingSigil, accentColor,
                fade * (sigilShimmer + attackAccent * 0.28f));
        }

        private void StartPulse()
        {
            pulseActive = true;
            pulseElapsed = 0f;
            pulseRing.enabled = true;
        }

        private void UpdatePulse(float deltaTime, float fade)
        {
            if (!pulseActive)
            {
                return;
            }

            pulseElapsed += deltaTime;
            float t = Mathf.Clamp01(pulseElapsed / AbilityPulseSeconds);
            float eased = 1f - (1f - t) * (1f - t);
            pulseRing.transform.localScale = Vector3.LerpUnclamped(
                abilityPulseTargetScale * 0.28f, abilityPulseTargetScale, eased);

            SetRendererColor(pulseRing, accentColor, fade * 0.78f * (1f - t));
            if (t >= 1f)
            {
                pulseActive = false;
                pulseRing.enabled = false;
            }
        }

        private void UpdateMotes(float time, float fade)
        {
            for (int i = 0; i < motes.Length; i++)
            {
                float loop = Mathf.Repeat(time * moteSpeeds[i] + motePhases[i], 1f);
                float sway = Mathf.Sin(time * 2.2f + motePhases[i] * 6.283185f)
                    * 0.13f * (1f - loop);
                motes[i].transform.localPosition = new Vector3(
                    moteHorizontalOffsets[i] + sway,
                    Mathf.Lerp(0.04f, 1.08f, loop),
                    0f);
                float size = Mathf.Lerp(0.055f, 0.022f, loop)
                    * (1f + attackAccent * 0.25f);
                motes[i].transform.localScale = new Vector3(size, size, 1f);
                float alpha = Mathf.Sin(loop * Mathf.PI) * (0.48f + attackAccent * 0.18f);
                SetRendererColor(motes[i], moteColor, fade * alpha);
            }
        }

        private void ConfigurePalette(EnemyData data)
        {
            if (data.PulseDamage > 0f)
            {
                groundColor = new Color(0.42f, 0.035f, 0.008f, 0.36f);
                accentColor = new Color(1f, 0.22f, 0.025f, 0.72f);
                moteColor = new Color(1f, 0.48f, 0.07f, 0.82f);
            }
            else if (data.AuraRadius > 0f)
            {
                groundColor = new Color(0.13f, 0.025f, 0.22f, 0.31f);
                accentColor = new Color(0.62f, 0.16f, 0.88f, 0.62f);
                moteColor = new Color(0.82f, 0.38f, 1f, 0.72f);
            }
            else
            {
                groundColor = new Color(0.34f, 0.045f, 0.035f, 0.32f);
                accentColor = new Color(0.95f, 0.48f, 0.12f, 0.64f);
                moteColor = new Color(1f, 0.68f, 0.22f, 0.76f);
            }
        }

        private void EnsureVisuals()
        {
            EnsureSharedSprites();
            if (visualRoot == null)
            {
                visualRoot = transform.Find("EliteAuraVFX");
            }
            if (visualRoot == null)
            {
                visualRoot = new GameObject("EliteAuraVFX").transform;
                visualRoot.SetParent(transform, false);
                visualRoot.localPosition = Vector3.zero;
            }

            int sortingLayerId = characterRenderer != null ? characterRenderer.sortingLayerID : 0;
            int characterOrder = characterRenderer != null ? characterRenderer.sortingOrder : 0;
            groundAura = ResolveOrCreateRenderer(groundAura, "GroundAura", softAuraSprite, sortingLayerId,
                characterOrder - 2, visualRoot);
            rotatingSigil = ResolveOrCreateRenderer(rotatingSigil, "RotatingSigil", sigilSprite, sortingLayerId,
                characterOrder - 1, visualRoot);
            pulseRing = ResolveOrCreateRenderer(pulseRing, "PulseRing", pulseSprite, sortingLayerId,
                characterOrder - 1, visualRoot);
            pulseRing.enabled = false;

            for (int i = 0; i < motes.Length; i++)
            {
                motes[i] = ResolveOrCreateRenderer(motes[i], MoteNames[i], moteSprite, sortingLayerId,
                    characterOrder + 1, visualRoot);
                float hash = Mathf.Repeat((Mathf.Abs(GetInstanceID()) * 0.0137f) + i * 0.618034f, 1f);
                moteHorizontalOffsets[i] = Mathf.Lerp(-0.52f, 0.52f, hash);
                motePhases[i] = Mathf.Repeat(hash + i * 0.173f, 1f);
                moteSpeeds[i] = Mathf.Lerp(0.23f, 0.39f,
                    Mathf.Repeat(hash * 1.73f + 0.19f, 1f));
            }
        }

        private bool HasCompleteVisualCache()
        {
            if (visualRoot == null || groundAura == null || rotatingSigil == null || pulseRing == null)
            {
                return false;
            }

            for (int i = 0; i < motes.Length; i++)
            {
                if (motes[i] == null)
                {
                    return false;
                }
            }
            return true;
        }

        private void ApplyBaseColors(float fade)
        {
            if (groundAura == null)
            {
                return;
            }

            SetRendererColor(groundAura, groundColor, fade);
            SetRendererColor(rotatingSigil, accentColor, fade * 0.72f);
            for (int i = 0; i < motes.Length; i++)
            {
                SetRendererColor(motes[i], moteColor, 0f);
            }
        }

        private void SetVisualsActive(bool active)
        {
            if (visualRoot != null)
            {
                visualRoot.gameObject.SetActive(active);
            }
        }

        private static void SetRendererColor(SpriteRenderer renderer, Color color, float alphaScale)
        {
            color.a *= Mathf.Clamp01(alphaScale);
            renderer.color = color;
        }

        private static SpriteRenderer CreateRenderer(string name, Sprite sprite, int sortingLayerId,
            int sortingOrder, Transform parent)
        {
            var child = new GameObject(name);
            child.transform.SetParent(parent, false);
            var renderer = child.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingLayerID = sortingLayerId;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        private static SpriteRenderer ResolveOrCreateRenderer(SpriteRenderer cached, string name,
            Sprite sprite, int sortingLayerId, int sortingOrder, Transform parent)
        {
            SpriteRenderer renderer = cached;
            if (renderer == null)
            {
                Transform existing = parent.Find(name);
                if (existing != null)
                {
                    renderer = existing.GetComponent<SpriteRenderer>();
                }
            }

            if (renderer == null)
            {
                return CreateRenderer(name, sprite, sortingLayerId, sortingOrder, parent);
            }

            renderer.sprite = sprite;
            renderer.sortingLayerID = sortingLayerId;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        private static void EnsureSharedSprites()
        {
            if (softAuraSprite != null && sigilSprite != null && pulseSprite != null
                && moteSprite != null)
            {
                return;
            }

            softAuraSprite = CreateProceduralSprite("EliteAura_Soft", 128, SoftAuraAlpha);
            sigilSprite = CreateProceduralSprite("EliteAura_Sigil", 128, SigilAlpha);
            pulseSprite = CreateProceduralSprite("EliteAura_Pulse", 128, PulseAlpha);
            if (moteSprite == null) moteSprite = CreateProceduralSprite("EliteAura_Mote", 32, MoteAlpha);
        }

        // Presentation-only sprite shared with the player's earned golden ash accent.
        internal static Sprite SharedMoteSprite
        {
            get
            {
                if (moteSprite == null) moteSprite = CreateProceduralSprite("EliteAura_Mote", 32, MoteAlpha);
                return moteSprite;
            }
        }

        private static Sprite CreateProceduralSprite(string name, int size,
            System.Func<float, float, float> alphaFunction)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false, true)
            {
                name = name + "_Texture",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            {
                float normalizedY = ((y + 0.5f) / size) * 2f - 1f;
                for (int x = 0; x < size; x++)
                {
                    float normalizedX = ((x + 0.5f) / size) * 2f - 1f;
                    byte alpha = (byte)Mathf.RoundToInt(
                        Mathf.Clamp01(alphaFunction(normalizedX, normalizedY)) * 255f);
                    pixels[y * size + x] = new Color32(255, 255, 255, alpha);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);

            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f), size * 0.5f, 0, SpriteMeshType.FullRect);
            sprite.name = name;
            sprite.hideFlags = HideFlags.HideAndDontSave;
            return sprite;
        }

        private static float SoftAuraAlpha(float x, float y)
        {
            float radius = Mathf.Sqrt(x * x + y * y);
            float center = Mathf.Clamp01(1f - radius) * 0.22f;
            float rim = 1f - Mathf.Clamp01(Mathf.Abs(radius - 0.72f) / 0.18f);
            float edge = 1f - Mathf.Clamp01((radius - 0.86f) / 0.12f);
            return Mathf.Max(center, rim * 0.72f) * edge;
        }

        private static float SigilAlpha(float x, float y)
        {
            float radius = Mathf.Sqrt(x * x + y * y);
            float ring = 1f - Mathf.Clamp01(Mathf.Abs(radius - 0.72f) / 0.055f);
            float angle = Mathf.Atan2(y, x) / (Mathf.PI * 2f);
            float segment = Mathf.Repeat(angle * 12f, 1f);
            float dash = segment > 0.12f && segment < 0.68f ? 1f : 0f;
            float innerRing = (1f - Mathf.Clamp01(Mathf.Abs(radius - 0.43f) / 0.025f)) * 0.42f;
            return Mathf.Max(ring * dash, innerRing);
        }

        private static float PulseAlpha(float x, float y)
        {
            float radius = Mathf.Sqrt(x * x + y * y);
            return 1f - Mathf.Clamp01(Mathf.Abs(radius - 0.82f) / 0.07f);
        }

        private static float MoteAlpha(float x, float y)
        {
            float radius = Mathf.Sqrt(x * x + y * y);
            float t = Mathf.Clamp01((radius - 0.2f) / 0.8f);
            return 1f - t * t * (3f - 2f * t);
        }
    }
}
