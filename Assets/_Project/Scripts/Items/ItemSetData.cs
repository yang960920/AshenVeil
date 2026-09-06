using System;
using UnityEngine;
using AshenVeil.Skills;

namespace AshenVeil.Items
{
    [Serializable]
    public struct ItemSetThreshold
    {
        public int pieces;
        public string descriptionKey;
        public float experiencePercent;
        public float shoutPowerPercent;
        public float shoutDurationPercent;
    }

    [CreateAssetMenu(menuName = "AshenVeil/Item Set")]
    public sealed class ItemSetData : ScriptableObject
    {
        [SerializeField] private string setId;
        [SerializeField] private string nameKey;
        [SerializeField] private SkillData shoutSkill;
        [SerializeField] private ItemSetThreshold[] thresholds = Array.Empty<ItemSetThreshold>();
        [SerializeField] private ItemData[] members = Array.Empty<ItemData>();
        [SerializeField] private Sprite[] fullSetHaloFrames = Array.Empty<Sprite>();
        [SerializeField, Min(1)] private float fullSetHaloFrameRate = 16f;
        public string SetId => setId;
        public string NameKey => nameKey;
        public SkillData ShoutSkill => shoutSkill;
        public System.Collections.Generic.IReadOnlyList<ItemSetThreshold> Thresholds => thresholds;
        public System.Collections.Generic.IReadOnlyList<ItemData> Members => members;
        public System.Collections.Generic.IReadOnlyList<Sprite> FullSetHaloFrames => fullSetHaloFrames;
        public float FullSetHaloFrameRate => fullSetHaloFrameRate;
    }

    public struct ShoutSetBonus
    {
        public float PowerPercent;
        public float DurationPercent;
        public float PowerMultiplier => 1f + PowerPercent / 100f;
        public float DurationMultiplier => 1f + DurationPercent / 100f;
    }
}
