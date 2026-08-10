using UnityEngine;
using AshenVeil.UI;

namespace AshenVeil.Combat
{
    /// <summary>
    /// A pooled, straight-flying projectile. Launched by <see cref="ProjectilePool"/> with a full
    /// damage payload; on hitting a Health on the target layers it applies the Docs/06 formula
    /// (defense read per target), shows a damage number, and returns to the pool. It also returns
    /// after traveling its maximum distance. Single-target: the first hit consumes it (v1, no pierce).
    /// Attach to: Projectile.prefab under Assets/_Project/Prefabs/Projectiles/
    /// (kinematic Rigidbody2D + trigger CircleCollider2D required).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class Projectile : MonoBehaviour
    {
        [Tooltip("Layers that stop the projectile without taking damage (walls, pillars). Should include the Obstacle layer.")]
        [SerializeField] private LayerMask blockerLayers;

        [Tooltip("Visual driven by the optional per-shooter sprite override. Defaults to the SpriteRenderer on this GameObject; the prefab's own sprite/tint are captured in Awake as the shared default look.")]
        [SerializeField] private SpriteRenderer spriteRenderer;

        private Rigidbody2D body;
        private ProjectilePool owner;
        private Vector2 direction;
        private float speed;
        private float maxDistance;
        private float traveled;
        private float attackValue;
        private float damageMultiplier;
        private LayerMask targetLayers;
        private bool live;

        // The prefab-authored shared look, restored whenever a pooled instance is reused by a
        // shooter without a sprite override (player skills, Bone Archer).
        private Sprite defaultSprite;
        private Color defaultColor;
        private Sprite visualOverride;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }
            if (spriteRenderer != null)
            {
                defaultSprite = spriteRenderer.sprite;
                defaultColor = spriteRenderer.color;
            }
        }

        /// <summary>Per-shot visual override (variant-exclusive art, e.g. the AshCaster fireball).
        /// The pool calls this before every Launch so a reused instance can never keep a previous
        /// shooter's look; null restores the prefab's shared default.</summary>
        public void SetVisualOverride(Sprite overrideSprite)
        {
            visualOverride = overrideSprite;
        }

        /// <summary>Activates the projectile from the pool with its full flight and damage payload.</summary>
        public void Launch(Vector2 origin, Vector2 flightDirection, float newAttackValue, float newDamageMultiplier,
            float newSpeed, float newMaxDistance, LayerMask newTargetLayers, ProjectilePool newOwner)
        {
            owner = newOwner;
            direction = flightDirection.sqrMagnitude > 0.0001f ? flightDirection.normalized : Vector2.right;
            speed = Mathf.Max(0.1f, newSpeed);
            maxDistance = Mathf.Max(0.1f, newMaxDistance);
            traveled = 0f;
            attackValue = newAttackValue;
            damageMultiplier = newDamageMultiplier;
            targetLayers = newTargetLayers;
            live = true;

            if (spriteRenderer != null)
            {
                if (visualOverride != null)
                {
                    // Override art is authored facing +X and shows untinted, rotated to the
                    // flight direction (the pivot sits on the fireball head = the hit point).
                    spriteRenderer.sprite = visualOverride;
                    spriteRenderer.color = Color.white;
                    transform.rotation = Quaternion.Euler(0f, 0f,
                        Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
                }
                else
                {
                    // Shared default look: the round tinted blob never rotated (legacy behavior).
                    spriteRenderer.sprite = defaultSprite;
                    spriteRenderer.color = defaultColor;
                    transform.rotation = Quaternion.identity;
                }
            }

            transform.position = origin;
            body.position = origin;
            gameObject.SetActive(true);
        }

        private void FixedUpdate()
        {
            if (!live)
            {
                return;
            }

            float step = speed * Time.fixedDeltaTime;
            body.MovePosition(body.position + direction * step);
            traveled += step;

            if (traveled >= maxDistance)
            {
                Despawn();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!live)
            {
                return;
            }

            // Level geometry stops the shot with no damage dealt.
            if ((blockerLayers.value & (1 << other.gameObject.layer)) != 0)
            {
                Despawn();
                return;
            }

            // Only layers in the target mask can stop the projectile (drops, the player,
            // and other projectiles pass underneath it).
            if ((targetLayers.value & (1 << other.gameObject.layer)) == 0)
            {
                return;
            }

            Health target = other.GetComponentInParent<Health>();
            if (target == null || target.IsDead)
            {
                return;
            }

            float finalDamage = DamageCalculator.Calculate(attackValue, damageMultiplier, target.Defense);
            target.TakeDamage(finalDamage);
            DamageTextPool.Spawn(target.transform.position, finalDamage);
            Despawn();
        }

        private void Despawn()
        {
            live = false;
            if (owner != null)
            {
                owner.Return(this);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
