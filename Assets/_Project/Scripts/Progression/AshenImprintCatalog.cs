using System;
using System.Collections.Generic;
using AshenVeil.Combat;
using AshenVeil.Enemy;
using AshenVeil.Passives;
using AshenVeil.Items;
using UnityEngine;

namespace AshenVeil.Progression
{
    public enum ImprintCondition { NormalKills, SpecificEnemyKills, EliteKills, EquipmentTypes, RuneTypes, BossClear, EquipmentSetTypes }
    public enum ImprintRewardKind { AutomaticPassive, RoarHeir }

    [Serializable]
    public sealed class AshenImprintDefinition
    {
        public string id;
        public string nameKey;
        public string conditionKey;
        public ImprintCondition condition;
        public int target = 1;
        public EnemyData enemy;
        public string bossId;
        public StatModifier bonus;
        public PassiveModifierOperation bonusOperation;
        public ItemSetData equipmentSet;
        public ImprintRewardKind rewardKind;
        public float shoutHealPercent;
    }

    [CreateAssetMenu(menuName = "AshenVeil/Ashen Imprint Catalog")]
    public sealed class AshenImprintCatalog : ScriptableObject
    {
        public const string RoarHeirId = "imprint.roar_heir";
        [SerializeField] private AshenImprintDefinition[] definitions = Array.Empty<AshenImprintDefinition>();
        public IReadOnlyList<AshenImprintDefinition> Definitions => definitions;
    }

    [Serializable]
    public sealed class AshenImprintState
    {
        public int migrationVersion;
        public int normalKills;
        public int specificEnemyKills;
        public int eliteKills;
        public List<string> equipmentIds = new List<string>();
        public List<string> runeIds = new List<string>();
        public List<string> bossIds = new List<string>();
        public List<string> completedIds = new List<string>();
        public string pendingRelicId = "";
        public bool rewardClaimed;
        public List<string> claimedImprintIds = new List<string>();

        public AshenImprintState Clone() => new AshenImprintState
        {
            migrationVersion = migrationVersion, normalKills = normalKills,
            specificEnemyKills = specificEnemyKills, eliteKills = eliteKills,
            equipmentIds = new List<string>(equipmentIds ?? new List<string>()),
            runeIds = new List<string>(runeIds ?? new List<string>()),
            bossIds = new List<string>(bossIds ?? new List<string>()),
            completedIds = new List<string>(completedIds ?? new List<string>()),
            pendingRelicId = pendingRelicId ?? "", rewardClaimed = rewardClaimed,
            claimedImprintIds = new List<string>(claimedImprintIds ?? new List<string>()),
        };
    }
}
