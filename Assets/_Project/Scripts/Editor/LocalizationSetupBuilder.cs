using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.TextCore.LowLevel;
using AshenVeil.UI;

namespace AshenVeil.EditorTools
{
    /// <summary>
    /// One-click Unity Localization foundation per Docs/10.
    /// Menu: AshenVeil > Setup > Build Localization Tables.
    /// Creates the LocalizationSettings asset, the five demo locales (en, ko, ja, zh-Hans,
    /// zh-Hant), the nine Docs/10 string table collections, then exports every UiTextSource
    /// English entry into the English tables and the Korean draft below into the Korean tables.
    /// Idempotent and re-runnable: existing locales/collections are reused and entries that
    /// already hold a non-empty value are never overwritten, so manual translation edits
    /// in the table editor survive re-runs.
    /// </summary>
    public static class LocalizationSetupBuilder
    {
        private const string RootFolder = "Assets/_Project/ScriptableObjects/Localization";
        private const string LocalesFolder = RootFolder + "/Locales";
        private const string TablesFolder = RootFolder + "/Tables";
        private const string SettingsAssetPath = RootFolder + "/LocalizationSettings.asset";

        private const string SourceLocaleCode = "en";

        // Demo locales per Docs/10: English source + the four priority verified languages.
        private static readonly string[] LocaleCodes = { "en", "ko", "ja", "zh-Hans", "zh-Hant" };

        // The nine Docs/10 string table collections. UiTextSource.GetTableName routes keys here.
        private static readonly string[] CollectionNames =
        {
            "UI_Text", "Tutorial_Text", "Class_Text", "Skill_Text", "Item_Text",
            "Stat_Text", "Enemy_Text", "Boss_Text", "Demo_Text",
        };

        // AI-drafted Korean translations of the UiTextSource English source (Docs/10: AI-assisted
        // translation may draft, but must be reviewed by a human before being advertised).
        // Editor-only: these strings ship via the Korean string tables, never via this assembly.
        /// <summary>Korean draft strings for other builders (FontSetupBuilder pre-bakes their glyphs).</summary>
        internal static IReadOnlyDictionary<string, string> KoreanDraftEntries => KoreanDraft;

        private static readonly Dictionary<string, string> KoreanDraft = new Dictionary<string, string>
        {
            // Items
            { "item.ash_practice_blade.name", "잿빛 수련검" },
            { "item.ash_practice_blade.desc", "재가 내려앉은 낡은 수련용 검." },
            { "item.cinderhide_vest.name", "잿불가죽 조끼" },
            { "item.cinderhide_vest.desc", "잿불 구덩이에서 그을려 단단해진 가죽 조끼." },
            { "item.wanderers_boots.name", "방랑자의 장화" },
            { "item.wanderers_boots.desc", "수많은 길을 견뎌 낸 낡은 장화." },
            { "item.emberforged_blade.name", "잉걸불로 벼린 검" },
            { "item.emberforged_blade.desc", "살아 있는 잉걸불에 담금질한 검." },
            { "item.veilstitched_cloak.name", "장막실 망토" },
            { "item.veilstitched_cloak.desc", "장막에서 풀어낸 올로 기워 낸 망토." },
            { "item.gravewalker_boots.name", "무덤길 장화" },
            { "item.gravewalker_boots.desc", "재 위에서도 뼈 위에서도 소리가 나지 않는다." },
            { "item.ashen_knuckles.name", "잿빛 너클" },
            { "item.ashen_knuckles.desc", "오랜 전장의 재가 눌어붙은 건틀릿." },
            { "item.pyrewarden_edge.name", "화장불 파수꾼의 날" },
            { "item.pyrewarden_edge.desc", "거대한 화장불을 지키는 파수꾼들이 들던 검." },
            { "item.hollowbone_amulet.name", "공허뼈 부적" },
            { "item.hollowbone_amulet.desc", "속이 빈 채 속삭이는 뼈를 깎아 만든 부적." },
            { "item.charred_seal_ring.name", "그을린 인장 반지" },
            { "item.charred_seal_ring.desc", "인장은 알아볼 수 없을 만큼 타 버렸다." },
            { "item.heart_of_the_veil.name", "장막의 심장" },
            { "item.heart_of_the_veil.desc", "장막 그 자체의 파편. 아직도 뛰고 있다." },
            { "item.kingsbane_ember.name", "왕을 멸한 잉걸불" },
            { "item.kingsbane_ember.desc", "한 왕을 무너뜨렸다고 전해지는 잉걸불." },
            { "item.last_cinders_verdict.name", "마지막 잉걸불의 판결" },
            { "item.last_cinders_verdict.desc", "꺼져 가는 화장불의 마지막 판결을 내리는 처형도끼." },
            { "item.gravetithe_brigandine.name", "무덤 공물 갑주" },
            { "item.gravetithe_brigandine.desc", "리벳 하나마다 죽은 자에게서 거둔 공물이 남아 있다." },
            { "item.furnace_saints_carapace.name", "화로 성자의 갑각" },
            { "item.furnace_saints_carapace.desc", "봉인된 화로가 무쇠 갈비뼈 안에서 아직 타오른다." },
            { "item.sootbound_handwraps.name", "검댕매듭 손붕대" },
            { "item.sootbound_handwraps.desc", "주먹밖에 가진 것이 없던 전사들이 단단히 동여맨 손붕대." },
            { "item.gallowsmith_gauntlets.name", "교수대 대장장이의 건틀릿" },
            { "item.gallowsmith_gauntlets.desc", "사형수의 손목에 맞춰 소매를 재던 대장장이가 벼려 냈다." },
            { "item.hands_of_the_dying_forge.name", "꺼져가는 대장간의 손" },
            { "item.hands_of_the_dying_forge.desc", "대장간은 죽었지만 그 열기는 아직 이 건틀릿에 응답한다." },
            { "item.houndstep_greaves.name", "사냥개 발걸음 각반" },
            { "item.houndstep_greaves.desc", "상처 입은 사냥감을 쉬게 두지 않는 추격자의 각반." },
            { "item.march_of_the_unburied.name", "묻히지 못한 자의 행군" },
            { "item.march_of_the_unburied.desc", "발을 내디딜 때마다 땅이 또 한 번의 매장을 거부하는 소리가 난다." },
            { "item.blackcord_talisman.name", "검은끈 부적" },
            { "item.blackcord_talisman.desc", "내세울 문장조차 없는 이들이 차던 투박한 무쇠 패." },
            { "item.emberglass_pendant.name", "잉걸유리 펜던트" },
            { "item.emberglass_pendant.desc", "한 번도 빛을 잃지 않은 채 유리로 식어 버린 불의 파편." },
            { "item.gravenail_band.name", "묘못 반지" },
            { "item.gravenail_band.desc", "주인보다 오래 남은 맹세를 품고 반지로 굽혀진 묘못." },
            { "item.wraithglass_loop.name", "망령유리 고리" },
            { "item.wraithglass_loop.desc", "보이지 않는 무언가가 다가오면 차가운 유리 속이 흐려진다." },

            // Skills
            { "skill.ash_cleave.name", "잿빛 가르기" },
            { "skill.ash_cleave.desc", "눈앞의 재를 가르는 묵직한 일격." },
            { "skill.ruin_leap.name", "파멸 도약" },
            { "skill.ruin_leap.desc", "커서 방향으로 도약해 착지 지점을 내리친다." },
            { "skill.blood_roar.name", "피의 포효" },
            { "skill.blood_roar.desc", "잠시 동안 공격을 날카롭게 벼리는 분노의 포효." },
            { "skill.execution_spin.name", "처형의 회전" },
            { "skill.execution_spin.desc", "온 힘을 다해 회전하며 주위의 모든 것을 벤다." },
            { "skill.ember_bolt.name", "잿불 화살" },
            { "skill.ember_bolt.desc", "타오르는 잿불 줄기를 커서를 향해 내던진다." },
            { "skill.ashfall_circle.name", "잿비의 원" },
            { "skill.ashfall_circle.desc", "커서 위치에 불타는 재의 원을 불러 내린다." },
            { "skill.veil_nova.name", "장막 노바" },
            { "skill.veil_nova.desc", "주위로 장막불의 파동을 터뜨린다." },
            { "skill.cinder_storm.name", "잿불 폭풍" },
            { "skill.cinder_storm.desc", "무리를 찢어발기는 잿불 부채꼴을 쏟아낸다." },

            // Skill tree nodes
            { "skilltree.ash_cleave.damage", "벼려진 날 (피해 +25%)" },
            { "skilltree.ash_cleave.width", "넓은 호 (범위 폭 +30%)" },
            { "skilltree.ruin_leap.distance", "머나먼 파멸 (도약 거리 +30%)" },
            { "skilltree.ruin_leap.cooldown", "쉼 없는 다리 (재사용 대기시간 -25%)" },
            { "skilltree.blood_roar.power", "깊어진 분노 (강화 효과 +50%)" },
            { "skilltree.blood_roar.duration", "꺼지지 않는 격노 (지속시간 +50%)" },
            { "skilltree.execution_spin.damage", "처형인 (피해 +25%)" },
            { "skilltree.execution_spin.radius", "수확의 원 (반경 +30%)" },
            { "skilltree.ember_bolt.damage", "작열하는 화살 (피해 +25%)" },
            { "skilltree.ember_bolt.cooldown", "빠른 시전 (재사용 대기시간 -20%)" },
            { "skilltree.ashfall_circle.radius", "번지는 재 (반경 +30%)" },
            { "skilltree.ashfall_circle.damage", "무거운 잿비 (피해 +25%)" },
            { "skilltree.veil_nova.radius", "펼쳐지는 장막 (반경 +30%)" },
            { "skilltree.veil_nova.cooldown", "되돌아오는 장막 (재사용 대기시간 -25%)" },
            { "skilltree.cinder_storm.damage", "울부짖는 잿불 (피해 +25%)" },
            { "skilltree.cinder_storm.cooldown", "끝없는 폭풍 (재사용 대기시간 -25%)" },

            // Inventory / equipment screens
            { "ui.inventory.title", "인벤토리" },
            { "ui.inventory.bag_heading", "가방 · 6×4" },
            { "ui.inventory.hints", "우클릭 장착 · Shift+우클릭 버리기 · 장착 아이템 우클릭 해제" },
            { "ui.equipment.title", "장비" },
            { "ui.tooltip.equipped_heading", "현재 장착 중:" },
            { "ui.tooltip.acquired_heading", "획득한 장비" },

            // Item rarity names (tooltip rarity tag, design 2026-08-08)
            { "ui.rarity.common", "일반" },
            { "ui.rarity.magic", "마법" },
            { "ui.rarity.rare", "희귀" },
            { "ui.rarity.relic", "유물" },

            // Skill tree screen / HUD
            { "ui.skilltree.title", "스킬 트리" },
            { "ui.skilltree.points_prefix", "스킬 포인트: " },
            { "ui.skilltree.unlock", "해금" },
            { "ui.skilltree.owned", "습득함" },
            { "ui.skilltree.cost_prefix", "비용: " },
            { "ui.skilltree.state.owned", "습득 완료" },
            { "ui.skilltree.state.available", "습득 가능 - 클릭하여 배우기" },
            { "ui.skilltree.state.insufficient", "스킬 포인트가 부족합니다" },
            { "ui.skilltree.state.locked", "잠김 - 먼저 스킬을 해금하세요" },
            { "ui.passive.title", "광전사 패시브 트리" },
            { "ui.passive.points", "패시브 포인트: {0}" },
            { "ui.passive.budget", "레벨 50 예산 49P / 구매 가능 117P" },
            { "ui.passive.hints", "드래그 이동 · 휠 확대/축소 · 클릭 구매 · K 닫기" },
            { "ui.passive.reset", "전체 초기화" },
            { "ui.passive.cost", "비용: 1 포인트" },
            { "ui.passive.entry", "무료 영역 진입 노드" },
            { "ui.passive.state.owned", "구매 완료" },
            { "ui.passive.state.available", "구매 가능" },
            { "ui.passive.state.insufficient", "패시브 포인트 부족" },
            { "ui.passive.state.locked", "경로가 연결되지 않음" },
            { "ui.rune.title", "스킬 룬" },
            { "ui.rune.inventory", "획득한 룬" },
            { "ui.rune.owned", "보유 룬: {0}" },
            { "ui.rune.hints", "룬 선택 후 호환 슬롯 클릭 · 우클릭 해제 · U 닫기" },
            { "ui.rune.empty", "아직 획득한 룬이 없습니다. 룬은 몬스터의 히든 드롭으로 획득합니다." },
            { "ui.rune.select", "획득한 룬을 선택하면 효과를 미리 볼 수 있습니다." },
            { "ui.rune.family.transform", "변형" },
            { "ui.rune.family.operation", "운용" },
            { "ui.rune.family.amplify", "증폭" },
            { "ui.rune.slot.empty", "빈 슬롯" },
            { "ui.rune.slot.locked", "Lv {0} 해금" },
            { "ui.rune.status.equipped", "룬을 장착했습니다." },
            { "ui.rune.status.unequipped", "룬을 해제했습니다." },
            { "ui.rune.reject.locked", "아직 레벨 잠금 상태인 슬롯입니다." },
            { "ui.rune.reject.family", "이 룬은 다른 방향의 슬롯에 장착해야 합니다." },
            { "ui.rune.reject.skill", "이 룬은 다른 스킬 전용입니다." },
            { "ui.rune.reject.not_owned", "아직 획득하지 않은 룬입니다." },
            { "ui.rune.reject.duplicate", "이미 장착 중인 룬입니다." },
            { "ui.rune.compare", "현재 → 장착 미리보기" },
            { "ui.hud.level_prefix", "Lv. " },

            // Classes (Korean display names fixed by the owner 2026-06-29 per Docs/12: standard
            // genre terms; the English source names in UiTextSource are unchanged).
            { "class.ashbound_berserker.name", "광전사" },
            { "class.ashbound_berserker.desc", "분노를 연료 삼아 몰아치는 근접 전사." },
            { "class.ember_arcanist.name", "원소술사" },
            { "class.ember_arcanist.desc", "잿불과 장막불을 다루는 원거리 시전자." },

            // Main menu (00_MainMenu). Language names stay native in every locale (see UiTextSource).
            { "ui.mainmenu.start", "게임 시작" },
            { "ui.mainmenu.settings", "설정" },
            { "ui.mainmenu.community", "커뮤니티" },
            { "ui.mainmenu.quit", "게임 종료" },
            { "ui.settings.title", "설정" },
            { "ui.settings.volume", "전체 음량" },
            { "ui.settings.ui_scale", "UI·글자 크기" },
            { "ui.settings.language", "언어" },
            { "ui.settings.close", "닫기" },
            { "ui.settings.lang_en", "English" },
            { "ui.settings.lang_ko", "한국어" },
            { "ui.settings.lang_ja", "日本語" },
            { "ui.settings.lang_zh_hans", "Chinese (Simplified)" },
            { "ui.settings.lang_zh_hant", "Chinese (Traditional)" },

            // ESC pause menu
            { "ui.pause.title", "일시정지" },
            { "ui.pause.main_menu", "메인메뉴" },
            { "ui.pause.character_select", "캐릭터 선택" },

            // Demo intro (class select)
            { "ui.intro.title", "그대의 길을 선택하라" },
            { "ui.intro.controls", "이동: WASD   조준: 마우스   공격: 좌클릭\n스킬: Q / E / R   인벤토리: I   스킬 트리: K\n아이템 버리기: 가방 슬롯에서 Shift + 우클릭" },
            { "ui.intro.continue", "이어하기" },

            // Demo ending
            { "ui.demoend.title", "장막은 버텼다... 지금은." },
            { "ui.demoend.body", "잿빛 장막 데모를 플레이해 주셔서 감사합니다!\n장막의 파수꾼은 쓰러졌지만, 재는 여전히 속삭입니다.\n출시까지의 여정을 함께하려면 잿빛 장막을 찜해 주세요." },
            { "ui.demoend.wishlist", "Steam 찜 목록에 추가" },
            { "ui.demoend.continue", "계속 플레이" },

            // Town healer dialogue (덤덤한 방랑자 노파 말투, 플레이어 호칭 "방랑자" - 오너 2026-07-14)
            { "ui.healer.title", "잿불지기" },
            { "ui.healer.heal", "휴식 (체력·물약 회복)" },
            { "ui.healer.reset", "던전 초기화" },
            { "ui.healer.close", "그대로 두기" },
            { "ui.healer.greeting.1", "재를 헤치고 돌아왔는가, 방랑자여. 앉게. 모닥불은 아무것도 묻지 않는다네." },
            { "ui.healer.greeting.2", "또 자네군, 방랑자. 그래도 사지는 붙어 있으니 다행이지... 대체로 말일세." },
            { "ui.healer.greeting.3", "오늘 밤은 장막이 뒤척이는군, 방랑자여. 손이라도 녹이고 가게." },
            { "ui.healer.response.heal", "됐네. 불씨가 온전했던 때를 기억해 줬어. 이제 가 보게 - 길은 저절로 짧아지지 않으니." },
            { "ui.healer.response.reset", "저 깊은 곳이 다시 숨을 쉬는군. 아래 잠든 것들이 고마워하진 않을 걸세, 방랑자." },

            // 웨이포인트 빠른 이동 (2026-07-29). 던전 표기는 오너 지정: 잿빛 폐허 외곽 + 깊이 접미사
            { "ui.waypoint.title", "웨이포인트" },
            { "ui.waypoint.town", "마을" },
            { "ui.waypoint.locked", "미발견" },
            { "ui.waypoint.close", "닫기" },
            { "ui.waypoint.dungeon01.entrance", "잿빛 폐허 외곽 - 입구" },
            { "ui.waypoint.dungeon01.depths", "잿빛 폐허 외곽 - 깊숙한 곳" },
            { "ui.waypoint.dungeon01.far_depths", "잿빛 폐허 외곽 - 더 깊숙한 곳" },

            // 캐릭터 목록 화면 (2026-07-29; 생성 화면은 후속 단계)
            { "ui.character_roster.title", "캐릭터" },
            { "ui.character_roster.play", "게임 시작" },
            { "ui.character_roster.back", "뒤로" },
            { "ui.character_roster.create", "캐릭터 생성" },
            { "ui.character_roster.delete", "삭제" },
            { "ui.character_roster.import", "기존 캐릭터 가져오기" },
            { "ui.character_roster.empty_slot", "캐릭터 생성" },
            { "ui.character_roster.level", "레벨 " },
            { "ui.character_roster.last_location", "마지막 지역: " },
            { "ui.character_roster.corrupt_save", "저장 데이터 손상" },
            { "ui.character_roster.delete_confirm", "이 캐릭터를 삭제할까요? 되돌릴 수 없습니다." },
            { "ui.character_roster.import_name", "가져올 캐릭터의 이름을 입력하세요" },
            { "ui.character_roster.confirm", "확인" },
            { "ui.character_roster.cancel", "취소" },
            { "ui.character_roster.location.dungeon01", "잿빛 폐허 외곽" },
            { "ui.character_roster.location.unknown", "기록 없음" },
            { "ui.character_roster.error.roster_full", "캐릭터 슬롯이 가득 찼습니다." },
            { "ui.character_roster.error.invalid_name", "캐릭터 이름을 입력하세요." },
            { "ui.character_roster.error.invalid_class", "사용할 수 없는 클래스입니다." },
            { "ui.character_roster.error.unknown_character", "캐릭터를 찾을 수 없습니다." },
            { "ui.character_roster.error.save_data_invalid", "저장 데이터가 손상되었습니다." },
            { "ui.character_roster.error.duplicate_import", "이미 가져온 저장입니다." },
            { "ui.character_roster.error.nothing_to_import", "가져올 저장이 없습니다." },
            { "ui.character_roster.error.io_error", "저장 파일을 기록하지 못했습니다." },
            { "ui.character_roster.error.activate_failed", "이 캐릭터로 시작할 수 없습니다." },

            // 캐릭터 생성 화면 (2026-07-29, slice 3)
            { "ui.character_create.title", "캐릭터 생성" },
            { "ui.character_create.name", "캐릭터 이름" },
            { "ui.character_create.select_class", "클래스 선택" },
            { "ui.character_create.create", "생성" },
            { "ui.character_create.back", "뒤로" },
            { "ui.character_create.previous", "<" },
            { "ui.character_create.next", ">" },
            { "ui.character_create.preview_unavailable", "클래스 미리보기 준비 중" },
            { "ui.character_create.error.roster_full", "캐릭터 슬롯이 가득 찼습니다." },
            { "ui.character_create.error.invalid_name", "캐릭터 이름을 입력하세요." },
            { "ui.character_create.error.invalid_class", "사용할 수 없는 클래스입니다." },
            { "ui.character_create.error.io_error", "저장 파일을 기록하지 못했습니다." },
            { "ui.character_create.error.transition_failed", "캐릭터 목록으로 돌아가지 못했습니다. 생성 버튼으로 다시 시도하세요." },
            { "ui.character_create.error.unknown", "캐릭터 생성에 실패했습니다." },

            // Boss
            { "boss.veilwarden.name", "장막의 파수꾼" },

            // Death / respawn overlay
            { "ui.death.title", "당신은 죽었습니다" },
            { "ui.death.respawn_prefix", "재에서 다시 일어나기까지: " },

            // Equipment slot names
            { "ui.slot.weapon", "무기" },
            { "ui.slot.armor", "방어구" },
            { "ui.slot.gloves", "장갑" },
            { "ui.slot.boots", "장화" },
            { "ui.slot.amulet", "부적" },
            { "ui.slot.ring", "반지" },

            // Stat names
            { "ui.stat.attack_power", "공격력" },
            { "ui.stat.defense", "방어력" },
            { "ui.stat.max_hp", "최대 생명력" },
            { "ui.stat.attack_speed", "공격 속도" },
            { "ui.stat.move_speed", "이동 속도" },
            { "ui.stat.critical_chance", "치명타 확률" },
            { "ui.stat.critical_damage", "치명타 피해" },
            { "ui.stat.life_steal", "생명력 흡수" },
            { "ui.stat.skill_cooldown_reduction", "재사용 대기시간 감소" },
        };

        [MenuItem("AshenVeil/Setup/Build Localization Tables")]
        public static void BuildLocalizationTables()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Localization Tables must run in Edit Mode, not Play Mode.");
                return;
            }

            EnsureFolders();

            LocalizationSettings settings = EnsureSettingsAsset();
            if (settings == null)
            {
                return;
            }

            int localesCreated = EnsureLocales();
            ConfigureStartupSelector(settings);

            int collectionsCreated = EnsureCollections();

            int englishAdded = 0, koreanAdded = 0, skippedExisting = 0;
            foreach (KeyValuePair<string, string> pair in UiTextSource.SourceEntries)
            {
                StringTableCollection collection =
                    LocalizationEditorSettings.GetStringTableCollection(UiTextSource.GetTableName(pair.Key));
                if (collection == null)
                {
                    Debug.LogError($"Missing table collection for key '{pair.Key}'. Re-run the menu.");
                    continue;
                }

                if (AddEntryIfMissing(collection, SourceLocaleCode, pair.Key, pair.Value)) englishAdded++;
                else skippedExisting++;

                if (KoreanDraft.TryGetValue(pair.Key, out string korean))
                {
                    if (AddEntryIfMissing(collection, "ko", pair.Key, korean)) koreanAdded++;
                    else skippedExisting++;
                }
                else
                {
                    Debug.LogWarning($"No Korean draft for key '{pair.Key}'; Korean falls back to English.");
                }
            }

            foreach (BerserkerPassiveRuneLocalizationImporter.Entry entry
                in BerserkerPassiveRuneLocalizationImporter.ReadEntries())
            {
                StringTableCollection collection =
                    LocalizationEditorSettings.GetStringTableCollection(UiTextSource.GetTableName(entry.Key));
                if (collection == null)
                {
                    Debug.LogError($"Missing table collection for key '{entry.Key}'. Re-run the menu.");
                    continue;
                }

                if (AddEntryIfMissing(collection, SourceLocaleCode, entry.Key, entry.English)) englishAdded++;
                else skippedExisting++;
                if (AddEntryIfMissing(collection, "ko", entry.Key, entry.Korean)) koreanAdded++;
                else skippedExisting++;
            }

            foreach (string draftKey in KoreanDraft.Keys.Where(k => !UiTextSource.SourceEntries.ContainsKey(k)))
            {
                Debug.LogWarning($"Korean draft key '{draftKey}' has no English source entry; skipped.");
            }

            AssetDatabase.SaveAssets();
            Debug.Log(
                "Build Localization Tables done. " +
                $"Locales created: {localesCreated}, collections created: {collectionsCreated}, " +
                $"English entries added: {englishAdded}, Korean entries added: {koreanAdded}, " +
                $"existing entries preserved: {skippedExisting}.");
        }

        // Hangul glyph support: the project's TMP fonts (LiberationSans) carry no CJK glyphs,
        // so Korean renders as tofu boxes without a fallback font. Noto Sans KR is OFL 1.1
        // (license record in Docs/16, credit in Docs/ATTRIBUTION.md).
        private const string KoreanFontPath = "Assets/_Project/Art/Fonts/NotoSansKR-Regular.otf";
        private const string KoreanFontAssetPath = "Assets/_Project/Art/Fonts/NotoSansKR-Regular SDF.asset";

        /// <summary>
        /// Creates a Dynamic TMP font asset from Noto Sans KR and registers it in the
        /// TMP Settings global fallback list, so every TMP text in the project can render
        /// Hangul without touching individual prefabs. Idempotent: reuses the existing
        /// font asset and never adds a duplicate fallback entry.
        /// </summary>
        [MenuItem("AshenVeil/Setup/Build Korean Font Fallback")]
        public static void BuildKoreanFontFallback()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Build Korean Font Fallback must run in Edit Mode, not Play Mode.");
                return;
            }

            TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(KoreanFontAssetPath);
            bool createdAsset = false;
            if (fontAsset == null)
            {
                Font sourceFont = AssetDatabase.LoadAssetAtPath<Font>(KoreanFontPath);
                if (sourceFont == null)
                {
                    Debug.LogError($"Font file missing at {KoreanFontPath}. Pull the latest repo and retry.");
                    return;
                }

                // Dynamic population: Hangul has thousands of syllable glyphs, so glyphs are
                // added to the atlas on demand instead of pre-baking the full character set.
                fontAsset = TMP_FontAsset.CreateFontAsset(
                    sourceFont, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024,
                    AtlasPopulationMode.Dynamic, enableMultiAtlasSupport: true);
                if (fontAsset == null)
                {
                    Debug.LogError("TMP_FontAsset.CreateFontAsset failed for Noto Sans KR.");
                    return;
                }

                fontAsset.name = "NotoSansKR-Regular SDF";
                AssetDatabase.CreateAsset(fontAsset, KoreanFontAssetPath);
                // The atlas texture and material exist only in memory until parented to the asset.
                fontAsset.atlasTextures[0].name = "NotoSansKR-Regular Atlas";
                AssetDatabase.AddObjectToAsset(fontAsset.atlasTextures[0], fontAsset);
                fontAsset.material.name = "NotoSansKR-Regular Material";
                AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
                EditorUtility.SetDirty(fontAsset);
                createdAsset = true;
            }

            TMP_Settings settings = TMP_Settings.instance;
            if (settings == null)
            {
                Debug.LogError("TMP Settings not found. Import TMP Essential Resources first.");
                return;
            }

            var serialized = new SerializedObject(settings);
            SerializedProperty fallbackList = serialized.FindProperty("m_fallbackFontAssets");
            if (fallbackList == null)
            {
                fallbackList = serialized.FindProperty("m_FallbackFontAssets");
            }
            if (fallbackList == null)
            {
                Debug.LogError("Could not find the fallback font asset list on TMP Settings.");
                return;
            }

            bool alreadyRegistered = false;
            for (int i = 0; i < fallbackList.arraySize; i++)
            {
                if (fallbackList.GetArrayElementAtIndex(i).objectReferenceValue == fontAsset)
                {
                    alreadyRegistered = true;
                    break;
                }
            }
            if (!alreadyRegistered)
            {
                fallbackList.InsertArrayElementAtIndex(fallbackList.arraySize);
                fallbackList.GetArrayElementAtIndex(fallbackList.arraySize - 1).objectReferenceValue = fontAsset;
                serialized.ApplyModifiedProperties();
                EditorUtility.SetDirty(settings);
            }

            AssetDatabase.SaveAssets();
            Debug.Log(
                "Build Korean Font Fallback done. " +
                $"Font asset {(createdAsset ? "created" : "reused")} at {KoreanFontAssetPath}; " +
                $"TMP Settings fallback {(alreadyRegistered ? "already contained it" : "registered it")}.");
        }

        private static void EnsureFolders()
        {
            if (!AssetDatabase.IsValidFolder(RootFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project/ScriptableObjects", "Localization");
            }
            if (!AssetDatabase.IsValidFolder(LocalesFolder))
            {
                AssetDatabase.CreateFolder(RootFolder, "Locales");
            }
            if (!AssetDatabase.IsValidFolder(TablesFolder))
            {
                AssetDatabase.CreateFolder(RootFolder, "Tables");
            }
        }

        private static LocalizationSettings EnsureSettingsAsset()
        {
            LocalizationSettings settings = LocalizationEditorSettings.ActiveLocalizationSettings;
            if (settings != null)
            {
                return settings;
            }

            settings = ScriptableObject.CreateInstance<LocalizationSettings>();
            settings.name = "LocalizationSettings";
            AssetDatabase.CreateAsset(settings, SettingsAssetPath);
            LocalizationEditorSettings.ActiveLocalizationSettings = settings;
            Debug.Log($"Created and activated {SettingsAssetPath}.");
            return settings;
        }

        private static int EnsureLocales()
        {
            int created = 0;
            foreach (string code in LocaleCodes)
            {
                if (LocalizationEditorSettings.GetLocales().Any(l => l.Identifier.Code == code))
                {
                    continue;
                }
                var locale = Locale.CreateLocale(new LocaleIdentifier(code));
                AssetDatabase.CreateAsset(locale, $"{LocalesFolder}/Locale_{code}.asset");
                LocalizationEditorSettings.AddLocale(locale);
                created++;
            }
            return created;
        }

        private static void ConfigureStartupSelector(LocalizationSettings settings)
        {
            // English is the source language and the startup fallback (Docs/10). The default
            // selector chain (command line -> system language -> specific) is kept; only the
            // specific selector's target is pinned to English.
            List<IStartupLocaleSelector> selectors = settings.GetStartupLocaleSelectors();
            SpecificLocaleSelector specific = selectors.OfType<SpecificLocaleSelector>().FirstOrDefault();
            if (specific == null)
            {
                specific = new SpecificLocaleSelector();
                selectors.Add(specific);
            }
            specific.LocaleId = new LocaleIdentifier(SourceLocaleCode);
            EditorUtility.SetDirty(settings);
        }

        private static int EnsureCollections()
        {
            int created = 0;
            foreach (string name in CollectionNames)
            {
                StringTableCollection collection = LocalizationEditorSettings.GetStringTableCollection(name);
                if (collection == null)
                {
                    LocalizationEditorSettings.CreateStringTableCollection(name, TablesFolder);
                    created++;
                }
            }
            return created;
        }

        /// <summary>
        /// Adds key=value to the collection's table for the locale. Returns true when added.
        /// Entries that already hold a non-empty value are preserved (manual edits survive).
        /// </summary>
        private static bool AddEntryIfMissing(StringTableCollection collection, string localeCode, string key, string value)
        {
            var identifier = new LocaleIdentifier(localeCode);
            var table = collection.GetTable(identifier) as StringTable;
            if (table == null)
            {
                // Collection predates the locale (e.g. partial earlier run): add the missing table.
                table = collection.AddNewTable(identifier) as StringTable;
            }
            if (table == null)
            {
                Debug.LogError($"Could not get or create the '{localeCode}' table in '{collection.TableCollectionName}'.");
                return false;
            }

            StringTableEntry entry = table.GetEntry(key);
            if (entry != null && !string.IsNullOrEmpty(entry.Value))
            {
                return false;
            }
            table.AddEntry(key, value);
            EditorUtility.SetDirty(table);
            EditorUtility.SetDirty(table.SharedData);
            return true;
        }
    }
}
