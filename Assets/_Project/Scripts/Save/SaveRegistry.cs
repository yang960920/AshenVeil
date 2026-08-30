using System.Collections.Generic;
using UnityEngine;
using AshenVeil.Items;
using AshenVeil.Player;
using AshenVeil.Runes;

namespace AshenVeil.Save
{
    /// <summary>
    /// Maps the stable string ids stored in save files back to their ScriptableObject assets:
    /// ItemData by ItemId and PlayerClassData by ClassNameKey. Populated by the editor menu
    /// AshenVeil > Setup > Build Save System, which scans the project; re-run it whenever
    /// items or classes are added so old saves keep resolving.
    /// Asset location: Assets/_Project/ScriptableObjects/SaveRegistry.asset.
    /// </summary>
    [CreateAssetMenu(fileName = "SaveRegistry", menuName = "AshenVeil/Save Registry", order = 10)]
    public class SaveRegistry : ScriptableObject
    {
        [Tooltip("Every playable class asset. Filled by Build Save System; do not edit by hand.")]
        [SerializeField] private List<PlayerClassData> classes = new List<PlayerClassData>();

        [Tooltip("Every item asset that can appear in a save file. Filled by Build Save System; do not edit by hand.")]
        [SerializeField] private List<ItemData> items = new List<ItemData>();

        [Tooltip("Every skill rune asset that can appear in a save file. Filled by Build Save System; do not edit by hand.")]
        [SerializeField] private List<SkillRuneData> runes = new List<SkillRuneData>();

        /// <summary>Read-only runtime pools used by the tiered drop resolver.</summary>
        public IReadOnlyList<ItemData> Items => items;
        public IReadOnlyList<SkillRuneData> Runes => runes;

        /// <summary>Resolves a class by its ClassNameKey. Null when unknown.</summary>
        public PlayerClassData FindClass(string classNameKey)
        {
            if (string.IsNullOrEmpty(classNameKey))
            {
                return null;
            }
            for (int i = 0; i < classes.Count; i++)
            {
                if (classes[i] != null && classes[i].ClassNameKey == classNameKey)
                {
                    return classes[i];
                }
            }
            return null;
        }

        /// <summary>Resolves a rune by its RuneId. Null when unknown (e.g. removed rune) - loaders skip it.</summary>
        public SkillRuneData FindRune(string runeId)
        {
            if (string.IsNullOrEmpty(runeId))
            {
                return null;
            }
            for (int i = 0; i < runes.Count; i++)
            {
                if (runes[i] != null && runes[i].RuneId == runeId)
                {
                    return runes[i];
                }
            }
            return null;
        }

        /// <summary>Resolves an item by its ItemId. Null when unknown (e.g. removed item).</summary>
        public ItemData FindItem(string itemId)
        {
            if (string.IsNullOrEmpty(itemId))
            {
                return null;
            }
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i] != null && items[i].ItemId == itemId)
                {
                    return items[i];
                }
            }
            return null;
        }
    }
}
