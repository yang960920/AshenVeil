using UnityEngine;
using UnityEngine.UI;

namespace AshenVeil.UI
{
    /// <summary>
    /// Keeps the dungeon darkness aperture centered on the player in screen space. The overlay
    /// canvas is sorted behind the gameplay HUD, so health, skills, prompts, and menus stay fully
    /// readable while the world outside the local vision area falls into black.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Graphic))]
    public sealed class PlayerVisionOverlay : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Camera worldCamera;
        [SerializeField] private Graphic overlay;

        [Header("Vision Shape")]
        [SerializeField, Range(0.05f, 0.75f)] private float clearRadius = 0.34f;
        [SerializeField, Range(0.01f, 0.6f)] private float edgeSoftness = 0.20f;
        [SerializeField, Range(0f, 1f)] private float outerDarkness = 0.98f;
        [SerializeField, Range(0.25f, 1.5f)] private float aspectScale = 0.76f;

        private static readonly int CenterId = Shader.PropertyToID("_Center");
        private static readonly int RadiusId = Shader.PropertyToID("_Radius");
        private static readonly int SoftnessId = Shader.PropertyToID("_Softness");
        private static readonly int DarknessId = Shader.PropertyToID("_Darkness");
        private static readonly int AspectId = Shader.PropertyToID("_Aspect");

        private Material runtimeMaterial;

        private void Awake()
        {
            ResolveReferences();
            CreateRuntimeMaterial();
            RefreshMaterial();
        }

        private void OnEnable()
        {
            ResolveReferences();
            CreateRuntimeMaterial();
            RefreshMaterial();
        }

        private void LateUpdate()
        {
            RefreshMaterial();
        }

        private void OnDestroy()
        {
            if (runtimeMaterial != null)
            {
                Destroy(runtimeMaterial);
            }
        }

        private void ResolveReferences()
        {
            if (overlay == null)
            {
                overlay = GetComponent<Graphic>();
            }

            if (worldCamera == null || !worldCamera.isActiveAndEnabled)
            {
                worldCamera = Camera.main;
            }

            if (target == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    target = player.transform;
                }
            }
        }

        private void CreateRuntimeMaterial()
        {
            if (runtimeMaterial != null || overlay == null || overlay.material == null)
            {
                return;
            }

            runtimeMaterial = new Material(overlay.material)
            {
                name = overlay.material.name + " (Runtime)"
            };
            overlay.material = runtimeMaterial;
        }

        private void RefreshMaterial()
        {
            if (runtimeMaterial == null)
            {
                return;
            }

            Vector2 center = new Vector2(0.5f, 0.5f);
            if (target != null && worldCamera != null)
            {
                Vector3 viewport = worldCamera.WorldToViewportPoint(target.position);
                if (viewport.z > 0f)
                {
                    center.x = Mathf.Clamp01(viewport.x);
                    center.y = Mathf.Clamp01(viewport.y);
                }
            }

            float screenAspect = Screen.height > 0
                ? Screen.width / (float)Screen.height
                : 16f / 9f;
            runtimeMaterial.SetVector(CenterId, center);
            runtimeMaterial.SetFloat(RadiusId, clearRadius);
            runtimeMaterial.SetFloat(SoftnessId, edgeSoftness);
            runtimeMaterial.SetFloat(DarknessId, outerDarkness);
            runtimeMaterial.SetFloat(AspectId, screenAspect * aspectScale);
        }

        private void OnValidate()
        {
            clearRadius = Mathf.Clamp(clearRadius, 0.05f, 0.75f);
            edgeSoftness = Mathf.Clamp(edgeSoftness, 0.01f, 0.6f);
            outerDarkness = Mathf.Clamp01(outerDarkness);
            aspectScale = Mathf.Clamp(aspectScale, 0.25f, 1.5f);
        }
    }
}
