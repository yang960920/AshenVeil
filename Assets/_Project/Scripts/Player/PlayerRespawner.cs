using UnityEngine;
using AshenVeil.Combat;
using AshenVeil.UI;

namespace AshenVeil.Player
{
    /// <summary>
    /// Watches the player's Health and runs the death flow: show the death overlay, count down,
    /// then respawn the player via PlayerController.Respawn. No death penalty in the demo -
    /// XP, items, and skill purchases are all kept.
    /// Attach to: the RespawnManager GameObject in the scene
    /// (created by AshenVeil > Setup > Build Death UI).
    /// </summary>
    public class PlayerRespawner : MonoBehaviour
    {
        [Tooltip("Player controller respawned after the countdown. Wired by Build Death UI.")]
        [SerializeField] private PlayerController player;

        [Tooltip("Player Health watched for death. Wired by Build Death UI.")]
        [SerializeField] private Health playerHealth;

        [Tooltip("Respawn location. When null, the player's position at scene start is used.")]
        [SerializeField] private Transform respawnPoint;

        [Tooltip("Seconds between death and respawn.")]
        [SerializeField] private float respawnDelay = 3f;

        [Tooltip("Overlay shown during the countdown. Wired by Build Death UI.")]
        [SerializeField] private DeathOverlayUI overlay;

        private Vector3 fallbackPoint;
        private float countdown;
        private bool counting;

        private void OnEnable()
        {
            if (playerHealth != null)
            {
                playerHealth.OnDied += HandleDeath;
            }
        }

        private void OnDisable()
        {
            if (playerHealth != null)
            {
                playerHealth.OnDied -= HandleDeath;
            }
        }

        private void Start()
        {
            if (playerHealth == null)
            {
                Debug.LogError("PlayerRespawner has no player Health assigned; the player will never respawn.", this);
            }

            if (player != null)
            {
                fallbackPoint = player.transform.position;
            }
        }

        private void HandleDeath()
        {
            counting = true;
            countdown = respawnDelay;

            if (overlay != null)
            {
                overlay.Show();
                overlay.SetCountdown(countdown);
            }
        }

        private void Update()
        {
            if (!counting)
            {
                return;
            }

            // Unscaled: if something pauses the game mid-death (e.g. the demo-end screen when the
            // final boss and the player die on the same frame), a scaled countdown would freeze
            // under the overlay and the player would never respawn (BUG-006).
            countdown -= Time.unscaledDeltaTime;

            if (overlay != null)
            {
                overlay.SetCountdown(countdown);
            }

            if (countdown > 0f)
            {
                return;
            }

            counting = false;

            if (overlay != null)
            {
                overlay.Hide();
            }

            if (player != null)
            {
                Vector3 point = respawnPoint != null ? respawnPoint.position : fallbackPoint;
                player.Respawn(point);
            }
        }

        // Clamps inspector input so invalid values never reach Play mode.
        private void OnValidate()
        {
            if (respawnDelay < 0f) respawnDelay = 0f;
        }
    }
}
