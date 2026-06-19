# ComfyUI 환경·아이템 아트 생성 파이프라인 (맵/바닥/벽/기둥/문/계단/오브젝트/아이템)

> 문서 성격: 기획/아트 파이프라인(planning only). 코드/씬/프리팹/에셋을 변경하지 않는다.
> 기준일: 2026-06-20 · 단일 개발자 · 실질 데드라인 콘텐츠 락 2026-09-21.
> 목적: **정적(static) 환경·월드 오브젝트·아이템 아트를 ComfyUI로 생성→후처리→Unity 적용**하는 재현 가능한 파이프라인을 정의한다.
> 형제 문서: 납품 규격 `ArtDelivery_RequiredAssets_SpriteSheet.md`, 아트 표준 `ArtBible_Isometric_QuarterView.md`, 수급/분류·AI추적 `AssetPipeline_ComfyUI_Purchased_FreeAssets.md`, 라이선스 `Docs/16_ASSET_LICENSES.md`, AI 에셋 대장 `Docs/17_AI_GENERATED_ASSETS.md`.

---

## 0. 사실 / 가정 / 확인 필요

| 분류 | 내용 |
|---|---|
| 확인된 사실 | `com.unity.2d.aseprite` 3.0.1, `com.unity.2d.tilemap(+extras 6.0.1)`, `com.unity.2d.sprite` 설치됨. 현재 맵은 정사각 탑다운 플레이스홀더(아이소 아님), Y-sort 없음 |
| 확인된 사실 | `Docs/17_AI_GENERATED_ASSETS.md` 대장 존재(현재 0건). Steam은 등록 시 AI 콘텐츠 설문(Content Survey) 요구 |
| 가정 | 정적 환경·아이템은 방향/프레임 일관성 문제가 없어 ComfyUI 최종 활용 적합도가 캐릭터 애니보다 훨씬 높음 |
| 확인 필요 | 사용자 ComfyUI 환경(체크포인트/LoRA/노드 구성/배경제거 노드)의 실제 구성 — 미구축. 본 문서는 규약을 정의하고, 실제 워크플로우 `.json`은 구축 후 `Docs/Concept/ComfyUI/`에 보관 |
| 확인 필요 | 아이소 변환/이음새/팔레트 후처리 도구(Aseprite vs Photoshop) 확정 |

---

## 1. 적용 정책 업데이트 (ComfyUI 범위 확장 — 오너 확인)

기존 `AssetPipeline`은 ComfyUI를 "콘셉트·아이콘·초상화 초안"으로 한정하고 인게임 최종은 비권장이었다. **정적 환경/아이템은 캐릭터 8방향 애니와 리스크 프로필이 다르므로** 아래로 정책을 정밀화한다.

| 자산군 | ComfyUI 최종 사용 | 조건 |
|---|---|---|
| 아이템/스킬 아이콘 | ✅ 허용(최적) | 후처리 게이트 + `Docs/17` 기록 |
| 환경 소품/장식(관·토템·제단·화로·잔해 등) | ✅ 허용 | 투명 컷아웃 + 피벗 + 게이트 + 기록 |
| 구조물(벽·기둥·문·계단) | ✅ 허용 | 아이소 판독성 + 컷아웃 + 피벗 + 게이트 + 기록 |
| 바닥 타일(tileable) | ⚠️ 조건부 허용 | 이음새(seamless)·2:1 정합이 핵심 난점 → 3절 타일링 절차 필수 |
| 캐릭터/몬스터/보스 8방향 애니메이션 | ❌ 비최종 유지 | 방향/프레임/실루엣 흔들림 리스크 — 구매팩/직접/외주가 backbone(`AssetPipeline` 결론) |

> **Steam AI 고지(필수):** 환경/아이템 ComfyUI 산출물이 인게임에 들어가면 **플레이어가 직접 보는 AI 생성 콘텐츠**다. 모든 산출물은 `Docs/17`에 1행씩 기록(프롬프트/시드/워크플로우 .json/체크포인트/모델)하고, Steam 등록 시 AI 설문에 반영한다. 추적 누락은 심사 반려·사후 분쟁 리스크(`RiskRegister` 1-3 정합).

---

## 2. 환경·아이템 카테고리 + ComfyUI 적합도

| 카테고리 | 예시 | ComfyUI 적합도 | 핵심 난점 |
|---|---|---|---|
| 아이템/아이콘 | 무기·방어구·반지·아이템 드랍 스프라이트 | ★★★ | 거의 없음(정사각 투명) |
| 소품/장식 | 관, 뼈 토템, 제단, 화로/등불, 잔해, 부유석 | ★★☆ | 투명 컷아웃, 발밑 피벗 |
| 구조물 | 벽, 기둥, 문, 계단 | ★★☆ | 아이소 판독성·높이감, 가림(Y-sort) 피벗 |
| 바닥 타일 | 테마별 64×32 바닥 | ★☆☆ | **이음새/2:1 그리드 정합**(최난점) |
| 배경/스카이 | 시차 배경, 보스룸 대형 | ★★☆ | 타일과 톤 정합 |

---

## 3. 공통 파이프라인 6단계

```
[1 스타일 락] → [2 생성 규약] → [3 후처리 게이트] → [4 (바닥) 타일링] → [5 분류·추적] → [6 Unity 적용]
```

| 단계 | 내용 | 산출/게이트 |
|---|---|---|
| 1. 스타일 락(Style Lock) | AshenVeil 무드(흑색 베이스 + 엠버레드/애시 강조; `Character Reference` 팔레트) + 체크포인트/LoRA/시드 고정. 먼저 "스타일 시트" 소량 생성 후 팔레트(8~16색) 확정 | 공유 팔레트 파일 + 고정 시드 세트 |
| 2. 생성 규약(Generation) | 고정 프롬프트 템플릿 + **광원 방향 고정(좌상단 NW)** + 1이미지 1오브젝트 + 평면/단색 배경 + 고해상(512~1024) 생성 후 다운스케일 | 원본 PNG(raw) |
| 3. 후처리 게이트(Post Gate) | 배경 제거(rembg/수동) → 다운스케일+팔레트 양자화(공유 팔레트) → 캔버스 트림 → **발밑/접지 피벗 정렬** → Aseprite 도트 정리 | Final/Needs Retouch/Reject 판정 |
| 4. 바닥 타일링(Floor only) | 평면 seamless 텍스처 생성 → **2:1 아이소 투영(skew/rotate)** → 다이아몬드 컷 → 변형 3~4종으로 반복감 제거 | 64×32 타일 세트 |
| 5. 분류·추적(Track) | `AssetPipeline` 4종 분류(Final/Prototype/Retouch/Reject) + `Docs/17` AI 기록(프롬프트/시드/.json/모델) | 대장 1행 |
| 6. Unity 적용(Import) | 7절 절차로 임포트·배치 | 인게임 반영 |

> **광원·톤 일관성(필수):** 모든 환경 에셋은 동일 광원 방향/명도 키를 공유한다(`RiskRegister` "time-of-day 불일치" 리스크 정합). 후반 톤 불일치는 URP 글로벌 볼륨 일괄 보정으로 흡수.

---

## 4. ComfyUI 워크플로우 규약 (재현성 = AI 추적의 핵심)

| 항목 | 규약 |
|---|---|
| 체크포인트/모델 | 픽셀/2D 게임아트 지향 모델 1종 고정(확인 필요: 사용자 선택). 변경 시 `Docs/17`에 명시 |
| 일관성 제어 | 동일 캐릭터/세트는 **시드 고정 + 레퍼런스 이미지(IP-Adapter)** 또는 ControlNet으로 투영/구도 고정 |
| 프롬프트 템플릿 | `"isometric 2:1 game asset, {대상}, dark fantasy, ash and ember palette, top-left light, orthographic, centered, single object, plain background, no text"` |
| 네거티브 | `"side view, platformer, perspective distortion, multiple objects, drop shadow baked, watermark, text, blurry, photorealistic"` |
| 배경 처리 | 평면 단색(예: 마젠타) 배경 생성 후 배경제거 노드(rembg) → 투명 PNG. 픽셀 타깃은 Aseprite 수동 정리 병행 |
| 해상도 | 고해상 생성 → 픽셀 타깃으로 다운스케일(니어리스트) + 팔레트 양자화 |
| 워크플로우 보관 | 각 산출물의 **`.json` 워크플로우 + 시드**를 `Docs/Concept/ComfyUI/`에 보관(파일명에 대상/시드). `Docs/17`에 경로 기록 |

---

## 5. 카테고리별 생성 레시피 (규격·프롬프트·후처리·피벗)

| 대상 | 규격(타깃) | 프롬프트 핵심 | 후처리·피벗 |
|---|---|---|---|
| 바닥 타일 | 64×32 2:1 (대형 128×64) | `seamless tileable stone/ash floor, top-down` | 평면 생성→아이소 투영→다이아몬드 컷, 변형 3~4종, 이음새 검수 |
| 벽(Wall) | 64×32~128×64, 높이 표현 | `isometric stone wall segment, height, NW light` | 투명 컷아웃, 피벗 하단중앙, Y-sort 대상 |
| 기둥(Pillar) | 약 64×96 | `isometric broken pillar, tall, dark fantasy` | 컷아웃, 피벗 발밑, 충돌체는 프리팹서 별도 |
| 문(Door) | 128×64 | `isometric gate/door, ornate, closed/open 2종` | open/closed 2상태, 피벗 하단중앙 |
| 계단(Stairs) | 128×64 | `isometric stairs, height illusion` | 가림 처리, 피벗 하단중앙 |
| 소품/파괴물 | 가변(64~128) | `coffin / bone totem / altar / brazier / debris` | 컷아웃, 피벗 발밑, 파괴/상호작용은 7절 |
| 아이템 아이콘 | 128×128 정사각 | `game item icon, {무기/방어구}, centered, plain bg` | 배경제거, 단일 스프라이트(슬라이스 불필요) |
| 아이템 월드드랍 | 32~48 작게 | 아이콘 축소 또는 별도 생성 | `ItemDrop` 스프라이트, 레어도 틴트는 `RarityColors` 재사용 |

---

## 6. AshenVeil 환경 오브젝트 목록 (맵 기믹 연계 · `ContentMatrix` 정합)

| 맵 | 테마 소품/구조물(생성 대상) | 상호작용/파괴 |
|---|---|---|
| 1 Ashen Veil | 무너진 성벽, 마른 풀, 잿더미, 기본 기둥 | 없음(튜토) |
| 2 Hollowed Crypt | 관(coffin), 유골 더미, 청록 등불, 좁은 벽 | **관에서 적 출현**(상호작용 스폰) |
| 3 Emberfall Mire | 진흙/늪 바닥, 불씨 화로, 마른 나무 | 불씨 낙하 위험지대 마커 |
| 4 Bonefield | 백골 더미, **뼈 토템**, 개활지 바닥 | **토템 파괴 시 소환 중단** |
| 5 Frostbound | 얼음 바닥(빙판), 서리 기둥, 결정 | 빙판 미끄러짐(물리/이속) |
| 6 Cinder Forge | 용암 바닥, 쇳물 통, 컨베이어/발판 | **용암 분출 위험지대**, 이동 발판 |
| 7 Veilrot Cathedral | 부패 포자 바닥, 스테인드글라스 벽, **봉인 제단** | 포자 장판, **제단 파괴** |
| 8 Shattered Spire | 부유석 발판, 심연 균열, 좁은 다리 | **낙사 가능 발판**, 엘리트 게이트 |
| 9 Heart of the Veil | 공허 바닥, 검붉은 균열, 최종 보스룸 구조물 | 페이즈별 아레나 변형 |

> 위험지대/장판은 기존 `AreaTelegraph`/VFX 레이어 재사용. 파괴/상호작용 오브젝트는 7절의 프리팹 + 컴포넌트(코드 별도 작업)로 구현.

---

## 7. Unity 적용·배치 (납품받은 환경 에셋을 게임에 넣는 절차)

| 자산 | 임포트 | 배치/연결 |
|---|---|---|
| 바닥/벽 타일 | Sprite(Single) → Tile 에셋 생성 → **Isometric Tile Palette** 등록(아이소 Grid) | 일반화된 `MapSetupBuilder`가 테마 타일셋을 데이터로 참조(코드 별도) |
| 기둥/문/계단/구조물 | Sprite, 피벗 하단중앙, PPU 32, Point | 프리팹 + `SpriteRenderer` + **`YSorter`(가칭)** + `Collider2D`(Obstacle layer 9) |
| 소품/파괴물·상호작용 | 동일 | 프리팹 + `YSorter` + (필요 시) `Interactable`/`Destructible` 컴포넌트(관 스폰·토템 파괴·제단 등, 코드 별도) |
| 아이템 아이콘 | Sprite(Single), 정사각 | `ItemData.icon`에 연결, 스킬바/인벤토리 UI |
| 아이템 월드드랍 | Sprite(Single) | `ItemDrop.prefab` 스프라이트(`RarityColors` 틴트 재사용) |

> 임포트 공통 설정(Filter Point/Compression None/PPU 32 등)은 `ArtDelivery_RequiredAssets_SpriteSheet.md` 4절과 동일. 코드(빌더 일반화·YSorter·Interactable)는 별도 구현 태스크.

---

## 8. 리스크 & 게이트 (통과 못하면 Needs Retouch / Reject)

| 리스크 | 게이트(통과 기준) | 미통과 시 |
|---|---|---|
| 바닥 타일 이음새(seam) 보임 | 4방향 인접 배치 시 경계 안 보임 | Needs Retouch(이음새 수정/변형 추가) |
| 아이소 2:1 정합 어긋남 | 64×32 그리드에 스냅, 인접 타일 정렬 | Needs Retouch |
| 광원/팔레트 불일치 | 좌상단 광원 + 공유 팔레트 양자화 통과 | Needs Retouch(리컬러/리라이트) |
| 투명 컷아웃 halo | 외곽 잔상/매트 없음 | Needs Retouch |
| 피벗 흔들림 | 발밑 하단중앙 고정 | Needs Retouch |
| 사이드뷰/원근 왜곡 혼입 | 쿼터뷰 판독 | Reject |
| AI 추적 누락 | `Docs/17` 1행 + 워크플로우 .json 보관 | Reject(기록 전 사용 금지) |
| 스타일 충돌(여러 모델/팩 혼용) | 단일 팔레트·픽셀 밀도 | Needs Retouch |

---

## 완료 기준

| # | 완료 기준 | 분류 |
|---|---|---|
| 1 | ComfyUI 범위 정책(정적 환경/아이템 최종 허용 + 캐릭터 애니 비최종)이 오너 승인 + `AssetPipeline` 반영 | 완료(본 문서/연계) |
| 2 | 6단계 파이프라인 + 워크플로우 규약(프롬프트/시드/.json 보관) 문서화 | 완료(본 문서) |
| 3 | 카테고리별 레시피(바닥/벽/기둥/문/계단/소품/아이템) 규격·프롬프트·피벗 정의 | 완료(본 문서) |
| 4 | AshenVeil 맵별 환경 오브젝트 목록(기믹 연계) 정리 | 완료(본 문서) |
| 5 | Unity 임포트·배치 절차 정의 | 완료(본 문서) |
| 6 | 후처리/AI추적 게이트 정의 | 완료(본 문서) |
| 7 | ComfyUI 실제 환경(체크포인트/노드/배경제거) 구축 + 워크플로우 .json 1종 보관 | 확인 필요(구축) |
| 8 | 타일 1세트 + 소품 1종 + 아이템 아이콘 1종으로 생성→후처리→Unity 적용 1회 검증 | 확인 필요(파이프라인 검증) |

## 다음 액션

| 순서 | 액션 | 담당/도구 | 산출물 |
|---|---|---|---|
| 1 | ComfyUI 환경 구축 + 스타일 락(스타일 시트 + 공유 팔레트 확정) | 오너/아트 | 팔레트 + 고정 시드 |
| 2 | 맵1(Ashen Veil) 바닥+벽+기둥 **타일 1세트** 시범 생성 → 후처리 게이트 통과 | 오너/ComfyUI | 64×32 타일 세트 |
| 3 | 위 세트를 Isometric Tile Palette로 등록 → 맵1 아이소 전환 PoC에 투입 | Claude Code + Unity | 맵1 아이소 검증 입력 |
| 4 | 아이템 아이콘 3종 + 소품(관/토템) 1종 시범 → `Docs/17` 기록 1행씩 | 오너/ComfyUI | AI 추적 대장 착수 |
| 5 | 워크플로우 `.json` + 프롬프트/시드를 `Docs/Concept/ComfyUI/`에 보관 | 오너 | 재현성 확보 |
| 6 | 후처리 도구(Aseprite 일괄 팔레트/투명 정리) 표준화 | 아트 | 게이트 자동화 일부 |

---

> 참고: 본 파이프라인은 `AssetPipeline`의 ComfyUI 분류(콘셉트/아이콘/초상화) 위에 **정적 환경/아이템 최종 사용**을 게이트 조건으로 확장한 것이다. 캐릭터/몬스터/보스 8방향 애니메이션은 여전히 ComfyUI 최종 비대상(`AssetPipeline` 결론 유지). 모든 수치/규격은 `ArtBible`/`ArtDelivery` 결정과 정합한다.
