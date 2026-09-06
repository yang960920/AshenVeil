using AshenVeil.Combat;
using AshenVeil.Enemy;
using AshenVeil.Progression;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace AshenVeil.Editor
{
    public static class AshenImprintSetupBuilder
    {
        [MenuItem("AshenVeil/Setup/Build Ashen Imprints")]
        public static void Build()
        {
            if (EditorApplication.isPlaying) return;
            const string path = "Assets/_Project/Resources/AshenImprints.asset";
            if (!AssetDatabase.IsValidFolder("Assets/_Project/Resources"))
                AssetDatabase.CreateFolder("Assets/_Project", "Resources");
            var catalog = AssetDatabase.LoadAssetAtPath<AshenImprintCatalog>(path);
            // Existing designer values survive subsequent localization/setup runs.
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<AshenImprintCatalog>();
                AssetDatabase.CreateAsset(catalog, path);
                var so = new SerializedObject(catalog);
                var defs = so.FindProperty("definitions");
                defs.arraySize = 6;
                string[] ids = { "normal", "skeleton", "elite", "equipment", "runes", "boss" };
                int[] goals = { 100, 30, 20, 8, 3, 1 };
                StatType[] stats = { StatType.AttackPower, StatType.MaxHP, StatType.Defense, StatType.MaxHP, StatType.AttackPower, StatType.Defense };
                float[] bonuses = { 3, 5, 1, 5, 3, 1 };
                var archer = AssetDatabase.LoadAssetAtPath<EnemyData>("Assets/_Project/ScriptableObjects/Enemies/EnemyData_BoneArcher.asset");
                for (int i = 0; i < 6; i++)
                {
                    var d = defs.GetArrayElementAtIndex(i);
                    d.FindPropertyRelative("id").stringValue = "imprint." + ids[i];
                    d.FindPropertyRelative("nameKey").stringValue = "ui.imprint." + ids[i] + ".name";
                    d.FindPropertyRelative("conditionKey").stringValue = "ui.imprint." + ids[i] + ".condition";
                    d.FindPropertyRelative("condition").enumValueIndex = i;
                    d.FindPropertyRelative("target").intValue = goals[i];
                    d.FindPropertyRelative("enemy").objectReferenceValue = i == 1 ? archer : null;
                    d.FindPropertyRelative("bossId").stringValue = i == 5 ? "veilwarden" : "";
                    d.FindPropertyRelative("bonus").FindPropertyRelative("statType").enumValueIndex = (int)stats[i];
                    d.FindPropertyRelative("bonus").FindPropertyRelative("value").floatValue = bonuses[i];
                    d.FindPropertyRelative("bonusOperation").enumValueIndex = i == 0 || i == 4 ? 1 : 0;
                }
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(catalog);
            }
            var set = Resources.Load<AshenVeil.Items.ItemSetData>("Set_AshenRoar");
            if (set == null) throw new System.InvalidOperationException("Build the Ashen Roar set before its collection imprint.");
            var catalogSo = new SerializedObject(catalog);
            var definitions = catalogSo.FindProperty("definitions");
            bool hasHeir = false;
            for (int i = 0; i < definitions.arraySize; i++)
                hasHeir |= definitions.GetArrayElementAtIndex(i).FindPropertyRelative("id").stringValue == AshenImprintCatalog.RoarHeirId;
            if (!hasHeir)
            {
                int index = definitions.arraySize++;
                var d = definitions.GetArrayElementAtIndex(index);
                d.FindPropertyRelative("id").stringValue = AshenImprintCatalog.RoarHeirId;
                d.FindPropertyRelative("nameKey").stringValue = "ui.imprint.heir.name";
                d.FindPropertyRelative("conditionKey").stringValue = "ui.imprint.heir.condition";
                d.FindPropertyRelative("condition").enumValueIndex = (int)ImprintCondition.EquipmentSetTypes;
                d.FindPropertyRelative("target").intValue = 6;
                d.FindPropertyRelative("enemy").objectReferenceValue = null;
                d.FindPropertyRelative("bossId").stringValue = "";
                d.FindPropertyRelative("bonus").FindPropertyRelative("value").floatValue = 0;
                d.FindPropertyRelative("equipmentSet").objectReferenceValue = set;
                d.FindPropertyRelative("rewardKind").enumValueIndex = (int)ImprintRewardKind.RoarHeir;
                d.FindPropertyRelative("shoutHealPercent").floatValue = 3;
                catalogSo.ApplyModifiedPropertiesWithoutUndo();
            }
            AssetDatabase.SaveAssetIfDirty(catalog);
            var collection = LocalizationEditorSettings.GetStringTableCollection("UI_Text");
            if (collection == null) throw new System.InvalidOperationException("UI_Text collection is required.");
            string[] locales = { "en", "ko", "ja", "zh-Hans", "zh-Hant" };
            for (int i = 0; i < locales.Length; i++)
            {
                var identifier = new LocaleIdentifier(locales[i]);
                var table = collection.GetTable(identifier) as StringTable
                    ?? collection.AddNewTable(identifier) as StringTable;
                foreach (string[] row in Translations)
                    if (table.GetEntry(row[0]) == null) table.AddEntry(row[0], row[i + 1]);
                EditorUtility.SetDirty(table);
                EditorUtility.SetDirty(table.SharedData);
                AssetDatabase.SaveAssetIfDirty(table);
                AssetDatabase.SaveAssetIfDirty(table.SharedData);
            }
            Debug.Log("Ashen Imprints: catalog and five locale tables ready.");
        }

        private static readonly string[][] Translations = {
            new[] { "ui.imprint.heir.name", "Heir to the Ashen Roar", "잿빛 포효의 계승자", "灰の咆哮の継承者", "灰烬咆哮的继承者", "灰燼咆哮的繼承者" },
            new[] { "ui.imprint.heir.condition", "Acquire all 6 different Ashen Roar pieces", "잿빛 포효 세트 서로 다른 6종 획득", "灰の咆哮の異なる6部位を入手", "获得灰烬咆哮套装全部6种部件", "獲得灰燼咆哮套裝全部6種部件" },
            new[] { "ui.imprint.heir.reward", "Vital Roar · Heir's Halo", "포효의 생명력 · 계승자의 후광", "咆哮の生命力・継承者の光輪", "咆哮生机·继承者光环", "咆哮生機・繼承者光環" },
            new[] { "ui.imprint.heir.effect", "With all 6 pieces equipped: Blood Roar restores {0}% max health on application. Golden halo accent active.", "6부위 착용 중 피의 포효 적용 시 최대 생명력 {0}% 회복. 금빛 후광 활성화.", "6部位装備中：血の咆哮の発動時に最大生命力の{0}%を回復。金色の光輪が有効。", "装备全部6件时：血之咆哮生效时恢复最大生命值的{0}%，并激活金色光环。", "裝備全部6件時：血之咆哮生效時恢復最大生命值的{0}%，並啟用金色光環。" },
            new[] { "ui.imprint.heir.unlocked", "Vital Roar and the Heir's Halo unlocked. Equip all 6 pieces to activate them.", "포효의 생명력과 계승자의 후광을 해금했습니다. 세트 6부위 착용 시 활성화됩니다.", "咆哮の生命力と継承者の光輪を解放。6部位装備で有効になります。", "已解锁咆哮生机与继承者光环，装备全部6件即可激活。", "已解鎖咆哮生機與繼承者光環，裝備全部6件即可啟用。" },
            new[] { "ui.imprint.title", "Ashen Imprints", "잿빛 각인", "灰の刻印", "灰烬刻印", "灰燼刻印" },
            new[] { "ui.imprint.close", "Close", "닫기", "閉じる", "关闭", "關閉" },
            new[] { "ui.imprint.normal.name", "First Ash", "첫 잿빛", "最初の灰", "初烬", "初燼" },
            new[] { "ui.imprint.normal.condition", "Defeat normal enemies", "일반 적 누적 처치", "通常の敵を倒す", "累计击败普通敌人", "累計擊敗普通敵人" },
            new[] { "ui.imprint.skeleton.name", "Splintered Bone", "부서진 뼈", "砕けた骨", "碎骨", "碎骨" },
            new[] { "ui.imprint.skeleton.condition", "Defeat Bone Archers", "해골 궁수 누적 처치", "骸骨の弓兵を倒す", "累计击败骷髅弓手", "累計擊敗骷髏弓手" },
            new[] { "ui.imprint.elite.name", "Tempered Resolve", "단련된 결의", "鍛えられた決意", "坚韧决意", "堅韌決意" },
            new[] { "ui.imprint.elite.condition", "Defeat elite enemies", "정예 적 누적 처치", "エリートの敵を倒す", "累计击败精英敌人", "累計擊敗精英敵人" },
            new[] { "ui.imprint.equipment.name", "Ashen Collection", "잿빛 수집가", "灰の収集者", "灰烬收藏家", "灰燼收藏家" },
            new[] { "ui.imprint.equipment.condition", "Acquire different equipment types", "서로 다른 장비 획득", "異なる種類の装備を入手する", "获得不同种类的装备", "獲得不同種類的裝備" },
            new[] { "ui.imprint.runes.name", "Rune Traces", "룬의 흔적", "ルーンの痕跡", "符文之痕", "符文之痕" },
            new[] { "ui.imprint.runes.condition", "Acquire different rune types", "서로 다른 룬 획득", "異なる種類のルーンを入手する", "获得不同种类的符文", "獲得不同種類的符文" },
            new[] { "ui.imprint.boss.name", "Beyond the Veil", "장막 너머", "帳の向こう", "帷幕彼端", "帷幕彼端" },
            new[] { "ui.imprint.boss.condition", "Defeat the final boss for the first time", "최종 보스 첫 처치", "最終ボスを初めて倒す", "首次击败最终首领", "首次擊敗最終首領" },
            new[] { "ui.imprint.progress", "{0}/{1}", "{0}/{1}", "{0}/{1}", "{0}/{1}", "{0}/{1}" },
            new[] { "ui.imprint.bonus", "{0} +{1}", "{0} +{1}", "{0} +{1}", "{0} +{1}", "{0} +{1}" },
            new[] { "ui.imprint.complete", "Completed", "달성", "達成", "已达成", "已達成" },
            new[] { "ui.imprint.incomplete", "Incomplete", "미달성", "未達成", "未达成", "未達成" },
            new[] { "ui.imprint.milestone", "Complete 3 imprints", "각인 3개 완성", "刻印を3個達成", "完成3个刻印", "完成3個刻印" },
            new[] { "ui.imprint.reward", "1 random legendary equipment", "무작위 전설 장비 1개", "ランダムな伝説装備1個", "随机传说装备1件", "隨機傳說裝備1件" },
            new[] { "ui.imprint.claim", "Claim reward", "보상받기", "報酬を受け取る", "领取奖励", "領取獎勵" },
            new[] { "ui.imprint.claimed", "Claimed", "수령 완료", "受取済み", "已领取", "已領取" },
            new[] { "ui.imprint.bag_full", "Your bag is full. Free a slot and try again.", "가방이 가득 찼습니다. 공간을 확보한 후 다시 받으세요.", "バッグがいっぱいです。空きを作って再度お試しください。", "背包已满，请腾出空间后重试。", "背包已滿，請騰出空間後重試。" },
            new[] { "ui.imprint.no_pool", "The reward is unavailable. Your claim has been preserved.", "지급 가능한 보상이 없습니다. 수령 기회는 유지됩니다.", "報酬を利用できません。受取権利は保持されます。", "暂无可发放的奖励，领取资格已保留。", "暫無可發放的獎勵，領取資格已保留。" },
            new[] { "ui.imprint.save_failed", "Could not save. Your reward is preserved; please try again.", "저장하지 못했습니다. 보상은 유지되며 다시 받을 수 있습니다.", "保存できませんでした。報酬は保持されています。再度お試しください。", "保存失败，奖励已保留，请重试。", "儲存失敗，獎勵已保留，請重試。" },
            new[] { "ui.imprint.received", "Received: {0}", "획득: {0}", "入手：{0}", "获得：{0}", "獲得：{0}" },
        };
    }
}
