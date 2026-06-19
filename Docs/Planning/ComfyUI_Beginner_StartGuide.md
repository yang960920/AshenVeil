# ComfyUI 완전 초보 시작 가이드 (AshenVeil 환경·아이템 아트)

> 이 문서의 성격: **완전 초보용 따라하기 가이드(how-to)**. 노드 그래프 경험이 전혀 없어도, AI 어시스턴트(Claude Code)와 채팅만 하면서 따라올 수 있게 만든 문서입니다.
> 기준일: 2026-06-20 · 환경: Windows 11, NVIDIA RTX 5060 Ti (~8GB VRAM, 게임 `Player.log`로 확인됨).
> 형제 문서:
> - 규격/정책/6단계 파이프라인 → `Docs/Planning/ComfyUI_Pipeline_Environment_Items.md` (이게 "무엇을·왜"의 스펙)
> - 납품 형식(.aseprite+tags 또는 PNG 그리드, Unity 임포트 PPU 32 / Point) → `Docs/Planning/ArtDelivery_RequiredAssets_SpriteSheet.md`
> - 아트 표준(픽셀 64x32 등각, 4방향, 바텀-센터 피벗) → `Docs/Planning/ArtBible_Isometric_QuarterView.md`
> - AI 에셋 추적(필수) → `Docs/17_AI_GENERATED_ASSETS.md`
>
> **이 가이드의 목표**: 오너가 ComfyUI에서 **깨끗한 투명 PNG / 타일 한 장**까지 만들면, 그 다음(후처리·Unity 임포트)은 제가(어시스턴트) 합니다.

---

## 0. 표기 약속 (사실 / 가정 / 확인 필요)

| 표기 | 의미 |
|---|---|
| 확인된 사실 | 2026년 웹으로 교차 검증됨(아래 본문에 근거 반영) |
| 가정 | 합리적 추정 — 화면이 다르면 캡처해서 보내주세요 |
| 확인 필요 | 최신 버전에서 다를 수 있음 → 그 화면을 캡처해서 보내주세요 |

> **마음 편하게 가세요.** 처음 한 번에 안 되는 게 정상입니다. 막히면 화면을 캡처해서 저한테 주면 됩니다. 오너가 에러 메시지를 "이해"할 필요는 전혀 없습니다. 캡처만 주세요.

---

## 1. 결론 — 가능한가요?

**네, 가능합니다. 단, 목표의 "쉬운 2/3"만요. 그리고 그건 진짜로 할 수 있습니다.** (확인된 사실, 검증 에이전트 판정)

완전 초보가 AI 채팅만으로도 한두 세션 안에 **깨끗한 투명 128x128 다크 판타지 아이템 아이콘**과 **단독 프롭(관, 화로, 뼈 토템, 제단)**까지 도달할 수 있습니다. 전체 작업은 이게 전부예요:

1. **현재(2026) 버전** ComfyUI Desktop 설치
2. SDXL 체크포인트 파일 1개를 `models/checkpoints` 폴더에 넣기
3. ComfyUI Manager로 커스텀 노드 **딱 1개**(배경 제거) 설치
4. 기본 txt2img 템플릿 불러오기
5. 프롬프트 박스 2개 + 숫자 몇 개만 수정 → Run
6. 배경 제거

**오너는 노드 그래프를 직접 만들지 않습니다.** 이미 만들어진 워크플로를 불러와서 글자만 바꾸는 겁니다.

### 왜 오너의 환경이 유리한가

| 요소 | 왜 유리한가 |
|---|---|
| RTX 5060 Ti (~8GB) | SDXL(이번 작업의 주력 모델)이 8GB에서 편하게 돕니다(약 7.5GB). 아이콘/프롭에 충분. (확인된 사실) |
| AI 채팅 루프 | 막히면 화면 캡처를 저한테 → 90%는 바로 풀립니다. 혼자 에러를 해독할 필요가 없음. |
| 후처리 분업 | 깨끗한 PNG까지만 만들면 끝. Unity 임포트는 제가 합니다(Aseprite 3.0.1 설치됨). |

### 솔직한 한계 (꼭 읽어주세요)

- **아이템/스킬 아이콘 = 쉬움.** 여기서 시작하세요. 첫 성공작은 무조건 아이콘입니다.
- **프롭(관/화로/토템/제단) = 중간.** 아이콘과 같은 방식(배경 제거)이라 이어서 됩니다.
- **이음매 없는(seamless) 64x32 2:1 등각 바닥 타일 = 진짜 어렵습니다.** AI는 "느낌"은 내지만 격자 정렬·가장자리 이음매를 못 맞춥니다("pixel drift"). 초보 첫 작업으로 절대 잡지 마세요. → **타일은 다크 판타지 등각 타일 팩을 사는 걸 진지하게 권합니다.** AI는 아이콘·프롭·평면 텍스처에 쓰세요. (확인된 사실, 여러 출처 일치)

---

## 2. AI랑 같이 하는 법 (작업 루프) — 이게 핵심 방법입니다

이 가이드의 가장 중요한 부분입니다. ComfyUI를 "혼자" 하는 게 아니라, **저(어시스턴트)와 핑퐁**하면서 합니다.

### 2.1 막혔을 때 저한테 줘야 하는 것 (이거면 90% 해결)

| 무엇을 | 왜 |
|---|---|
| 1. ComfyUI 캔버스 전체 스크린샷 | 노드가 어떻게 연결됐는지 제가 봄 |
| 2. **빨간 테두리** 난 노드 클로즈업 | 빨간 노드 = 에러 난 노드 |
| 3. 터미널/콘솔 창의 **빨간 글자**를 "텍스트로 복사" | 사진 말고 글자로. 예: `CUDA out of memory`, `node type not found`, `checkpoint not found` |
| 4. 실제로 나온 이미지 | 프롬프트/품질을 제가 판단 |
| 5. 사용한 프롬프트 텍스트 | 어디를 고칠지 |

> 가장 흔한 실수: "안 돼요"라고만 보내는 것. 위 5개를 주면 거의 다 풉니다.

### 2.2 에러 → 해결 매핑 (제가 이렇게 판단합니다)

| 증상 | 보통 원인 / 제가 줄 해결 |
|---|---|
| `node type not found XXX` | 커스텀 노드 미설치 → Manager에서 "Install Missing Custom Nodes" |
| `CUDA out of memory` | VRAM 부족 → 해상도/배치 낮추기, `--lowvram`, 안 되면 SD 1.5로 |
| 이미지가 **흐릿/물빠짐** | CFG 올리기 |
| 이미지가 **타버림/과채도** | CFG 내리기 |
| **중앙 안 맞음/배경 지저분** | 네거티브 프롬프트 강화 |
| `checkpoint not found` | 모델 파일 위치 틀림 / Refresh 안 함 |

### 2.3 프롬프트 다듬기 루프

이미지 + 쓴 프롬프트를 저한테 주고 **뭐가 맘에 안 드는지 한국어로** 말해주세요. 예: "중앙이 아니에요", "배경이 평평하지 않아요", "너무 컬러풀해요, 더 어둡게". → 제가 수정된 프롬프트나 설정값을 돌려드립니다.

---

## 3. 1단계: 설치 (Windows + RTX 5060 Ti)

### 3.1 가장 중요한 하드웨어 사실 — "Blackwell 함정"

오너의 RTX 5060 Ti는 **Blackwell(RTX 50 시리즈)** 카드입니다. 이 카드는 새로운 엔진(CUDA 12.8 또는 13.0용 PyTorch)이 필요합니다. **2025년 초의 옛날 빌드/가이드를 쓰면 설치는 되는데 Run 누르면 CUDA 에러로 죽습니다.** (확인된 사실)

| 해야 할 것 | 설명 |
|---|---|
| 1. NVIDIA 드라이버를 **최신**으로 | NVIDIA App에서 최신 Game Ready 또는 Studio 드라이버 설치. (581 시리즈 이상이면 안전, 정확한 숫자에 집착 X — "RTX 5060 Ti 지원"이라 적힌 최신이면 됩니다.) (가정/확인 필요) |
| 2. **현재(2026) 빌드** 사용 | 현재 ComfyUI Desktop / 최신 portable은 Blackwell 대응 PyTorch(CUDA 13.0)를 기본 탑재. (확인된 사실) |
| 3. 옛날 portable에서 **'Update' 막 누르지 말기** | 일부 업데이트가 엔진을 Blackwell 비대응으로 되돌려 다시 깨뜨립니다. (가정 — 알려진 고장 패턴) |

> 참고(최신화): 인터넷의 옛 가이드는 "nightly cu130을 수동 설치하라"고 합니다. **현재 빌드는 이미 Blackwell 대응이라 그 작업은 필요 없습니다.** 기본 빌드가 정말로 실패할 때만 그 우회로를 씁니다. 이 판단은 저한테 맡기세요.

### 3.2 설치 (가장 초보 친화 경로)

1. `comfy.org/download`에서 **Windows .exe**(ComfyUI Desktop, NSIS 설치파일) 다운로드. (확인된 사실)
2. 실행 → GPU 화면에서 **NVIDIA** 선택(올바른 CUDA + PyTorch 자동 설치).
3. **여유 15GB 이상** 있는 드라이브 선택.
4. 시작 메뉴에서 **ComfyUI** 실행. Python/Git/CUDA 수동 설치 **불필요**.

> 만약 Desktop이 Blackwell에서 말썽이면 대안: 현재 Windows portable(`YanWenKun/ComfyUI-Windows-Portable`) 또는 Stability Matrix(`lykos.ai`). **세 개를 다 깔지 마세요** — 길을 잃습니다. 하나만. (가정/확인 필요)

### 3.3 ComfyUI Manager — 빠진 노드 자동 설치

현재 ComfyUI Desktop에는 **ComfyUI Manager가 기본 내장**되어 있습니다. (확인된 사실)
다운받은 워크플로에서 빨간 "missing node" 박스가 보이면 → Manager → **"Install Missing Custom Nodes"** → 재시작. (가끔 재시작/Manager 자체 업데이트가 한 번 더 필요할 수 있음.)

### 3.4 모델 파일 넣기 (어디에?)

| 종류 | 폴더 |
|---|---|
| 베이스 모델(체크포인트) | `ComfyUI/models/checkpoints` |
| LoRA | `ComfyUI/models/loras` |
| VAE | `ComfyUI/models/vae` |

- 모델은 **`.safetensors`** 형식을 받으세요(`.ckpt`보다 안전). (확인된 사실)
- 출처: **Civitai**(게임 아트/스타일/LoRA 방대, 예시 프롬프트 있음) 또는 **Hugging Face**(공식 저장소).
- 이번 작업 주력은 **SDXL 체크포인트 1개**(예: 범용 SDXL 1.0 기반). 8GB에 딱 맞습니다.
- 파일을 넣은 뒤 ComfyUI에서 **Refresh**해야 Load Checkpoint 드롭다운에 나타납니다.

> **Flux는 처음에 쓰지 마세요.** 8GB에서 무겁고(양자화 GGUF로만 빠듯), 이번에 필요한 도구들(seamless 타일링·픽셀 LoRA·등각 LoRA)이 전부 SDXL 생태계라 이득이 없습니다. **SDXL이 더 가볍고 더 호환됩니다.** (확인된 사실)

---

## 4. 2단계: 첫 성공 = 아이템 아이콘 1개 🎯

> 이게 **마일스톤**입니다. 투명 아이콘 1장이 나오면 — 축하해주세요, 핵심은 다 한 겁니다. 나머지는 이걸 반복하는 거예요.

### 4.1 왜 아이콘부터?

아이콘은 **물체 하나, 정사각형, 이음매 없음** — 가장 너그럽습니다. 격자 정렬 같은 게 없어요. (확인된 사실)

### 4.2 "첫 성공" 레시피 (그대로 따라하기)

**STEP 0 (1회 세팅):**
- ComfyUI Desktop + Manager 설치 (위 1단계)
- Manager에서 **`ComfyUI-Inspyrenet-Rembg`** 검색 → Install → Restart
  - ⚠️ **중요(라이선스):** 배경 제거는 반드시 **InSPyReNet**을 쓰세요. **MIT 라이선스라 상업용 Steam 게임에 출시 가능**합니다. (확인된 사실)
  - ❌ **BRIA RMBG-1.4 / RMBG-2.0은 쓰지 마세요.** CC BY-NC(비상업)라 게임 출시 아트에 쓰면 라이선스 문제가 됩니다. 인터넷 레시피들이 종종 `RMBG-2.0`을 추천하는데, **출시 아트에는 InSPyReNet으로 바꾸세요.** (확인된 사실 — 이게 이 가이드의 핵심 안전 수정 사항)
- SDXL 체크포인트 1개를 `models/checkpoints`에 넣고 ComfyUI 재시작

**STEP 1:** 메뉴 `Workflow → Browse Templates → 기본 Image(SDXL/txt2img)` 불러오기.
(기본 그래프: Load Checkpoint → CLIP Text Encode(긍정/부정) → Empty Latent Image → KSampler → VAE Decode → Save Image)

**STEP 2:** Load Checkpoint에서 받은 SDXL 파일 선택.

**STEP 3:** Empty Latent Image를 **1024 x 1024**, batch 1로.
> 절대 128로 바로 생성하지 마세요. SDXL은 ~768px 아래에서 망가집니다. **크게 만들고 나중에 줄입니다.** (확인된 사실)

**STEP 4 (KSampler, 한 번 맞추고 손대지 않기):**

| 항목 | 값 |
|---|---|
| steps | 28 |
| cfg | 7 |
| sampler | euler_ancestral (또는 dpmpp_2m) |
| scheduler | karras |
| seed | random (나중에 일관성 필요하면 고정) |

> 배우는 동안 건드릴 손잡이는 **CFG 하나뿐**: 흐릿하면 올리고, 타버리면 내림.

**STEP 5 — 프롬프트(이게 핵심):**

POSITIVE 템플릿 (`<물체>`만 한 단어로 바꾸세요):
```
game item icon, single <iron warhammer>, centered, dark fantasy,
weathered iron and bone, ember-red glowing accents, ash-black palette,
soft rim light, painterly, plain dark grey background, no scene
```
NEGATIVE 템플릿:
```
multiple objects, scene, clutter, text, watermark, character, hands,
border, frame, off-center, cropped, photo, busy background
```
- `<물체>` 예: `iron warhammer`, `bone totem`, `glass vial of red potion`.
- `game item icon`이라는 말이 모델을 "아이콘 구도"로 끕니다.
- ⚠️ **"transparent background"라고 프롬프트에 써도 투명이 안 됩니다.** 투명은 다음 단계(배경 제거)에서 나옵니다. (확인된 사실)
- 배경은 **중간/짙은 회색**으로. **검은 배경 금지** — AshenVeil의 검정/잿빛 물체가 배경과 섞여 컷아웃이 망가집니다. (확인된 사실)

**STEP 6:** **Run(Queue)** 누르기. → 회색 배경에 아이콘 1개가 나옵니다.

**STEP 7 — 투명하게 만들기:**
- VAE Decode 뒤에 **InSPyReNet Rembg** 노드를 추가 → 이 노드가 컷아웃 **IMAGE + MASK**를 출력합니다.
- 저장: InSPyReNet의 출력을 **Save Image**(알파 보존, PNG)로 연결. 더 확실히 하려면 `ComfyUI-KJNodes`의 **`Save Image With Alpha`** 노드에 IMAGE+MASK를 연결하면 진짜 투명 PNG가 보장됩니다. (확인된 사실)

> **결과 = 중앙에 물체 하나, 1024px, 투명 배경 PNG.** 이걸 저한테 주세요. 제가 128x128로 줄이고 Unity에 넣고 `Docs/17`에 기록합니다.

> 🎉 여기까지 왔으면 첫 성공입니다.

### 4.3 ComfyUI가 첫날 너무 버거우면 (대안)

- **Fooocus**: Midjourney 같은 프롬프트 한 칸 UI(원클릭 설치, sampler/CFG 숨김). 단, **투명 PNG 네이티브 출력 없음** → 배경 제거는 따로 해야 함. 자신감 쌓기용으로 좋음. (확인된 사실)
- **ChatGPT / Gemini "Nano Banana"**: 빠른 **콘셉트/레퍼런스**에 좋음. 단, 알파 없음(투명 안 됨), 정밀 제어 약함 → **출시 아이콘용은 부적합**. (확인된 사실)
- ⚠️ **어느 도구든 AI로 만든 출시 에셋은 똑같이 Docs/17 기록 대상**입니다(7절). 도구가 아니라 "AI 생성"이 공개 의무를 발생시킴.

---

## 5. 3단계: 난이도별 다음 단계

> **게임에 필요한 순서가 아니라, 난이도 순서로** 진행하세요.

### 5.1 프롭 (중간) — 관/화로/뼈 토템/제단

아이콘과 **완전히 같은 방식**입니다: 평평한 회색 배경에 물체 하나 생성 → InSPyReNet으로 컷아웃 → 투명 PNG. 이음매가 필요 없어서 안정적입니다. (확인된 사실)
- 깨끗한 컷아웃 팁: **물체 하나, 중앙, 그림자 없음, 평평한 배경.** 드롭 섀도우/바닥면이 들어가면 마스크가 반만 잘려 지저분해집니다.

### 5.2 벽/기둥/문/계단 (중간~조심) — 컷아웃으로

이것들도 단독 물체 컷아웃으로 받을 수 있습니다. 단, 등각 격자에 배치할 때 정렬을 신경 써야 해서 프롭보다 조금 까다롭습니다.

### 5.3 평면 이음매 텍스처 (조금 어려움, SDXL 전용)

돌바닥/잿빛 바닥 같은 **반복 가능한 평면 재질**은 `spinagon/ComfyUI-seamless-tiling`의 Circular VAE 노드로 가능합니다. **단 SDXL 전용**(Flux/SD3.5 불가). 이건 "납작한 반복 텍스처"지 "완성된 다이아몬드 타일"이 아닙니다. (확인된 사실)

### 5.4 이음매 없는 2:1 등각 바닥 타일 (진짜 어려움) — 솔직히

| 사실 | 내용 |
|---|---|
| 왜 어려운가 | AI는 등각 느낌은 내지만 **픽셀 정확한 64x32 격자 정렬·가장자리 연결**을 못 함("pixel drift"). 수작업 정리가 **직접 그리는 것보다 더 오래 걸릴 수** 있음. (확인된 사실, 여러 출처 일치) |
| 오너가 판정 못 함 | 초보는 "이음매가 맞는지" 자체를 눈으로 판단하기 어려움. |
| **권장 대안** | **다크 판타지 등각 타일 팩을 구매**(itch.io / OpenGameArt / Unity Asset Store). 예: OpenGameArt "1000+ Isometric Floor Tiles", Screaming Brain Studios iso packs. **시간상 훨씬 싸고 정렬 지옥을 피함.** (확인된 사실) |
| AI는 어디에 | 타일은 사고, **AI는 아이콘 + 프롭 + 평면 텍스처**에 쓰기. |

> 환경 아트 파이프라인 전체를 "AI 타일"에 걸지 마세요. 바닥/벽 타일은 팩 구매, 나머지는 AI — 이게 MVP에 맞는 정직한 선택입니다.

### 5.5 (선택, 나중에) 스타일 일관성 도구 — 노력 순

| 도구 | 난이도 | 효과 |
|---|---|---|
| KSampler **seed 고정** | 매우 쉬움(공짜) | 같은 프롬프트 재현 |
| **팔레트 고정**(`PixelArt-Detector`의 Palette Loader) | 쉬움 | 검정/잿빛 + 엠버레드 정체성을 전 에셋에 유지 |
| **IPAdapter**(키아트를 스타일 레퍼런스로) | 중간 | 가장 강력하지만 모델 파일 세팅에서 초보가 막힘 — 필요하면 같이 합시다 |

> 일관성이 신경 쓰이면 먼저 seed 고정 → 팔레트 고정 순으로. IPAdapter는 도움이 필요한 단계라 그때 저를 부르세요.

---

## 6. 후처리·Unity는 제가 합니다 (분업)

**오너의 일은 "깨끗한 투명 PNG / 타일 한 장"까지입니다. 거기서 끝.** 그 뒤는 제가 합니다.

| 단계 | 누가 | 내용 |
|---|---|---|
| 생성(raw 이미지) | **오너 (ComfyUI)** | 1024px 투명 PNG까지 |
| 후처리 안내 | 어시스턴트 | 128x128로 Point(nearest-neighbor) 다운스케일, 엣지 정리 안내 |
| Unity 임포트 | 어시스턴트 | Aseprite importer 3.0.1로 임포트, PPU **32** / **Point** 필터 |
| 타일 | 어시스턴트 | Isometric Tile Palette로 등록 |
| 아이콘 | 어시스턴트 | `ItemData` / `SkillData`에 연결 |

> 즉 **오너는 Unity 아트 임포트를 배울 필요가 없습니다.** 납품 형식 디테일은 `ArtDelivery_RequiredAssets_SpriteSheet.md`에 있고, 그건 제가 챙깁니다. 선호 납품: `.aseprite`+tags, 또는 PNG 그리드.

---

## 7. AI 추적 (필수 — 출시 전제) 🔴

> **Steam은(2026년 1월 개정) 플레이어가 보는 AI 생성 콘텐츠 공개를 요구합니다 — 게임 내 아트워크·아이템 아이콘 포함.** 이건 선택이 아니라 출시 차단(release-blocking) 요건입니다. (확인된 사실)

**규칙: 살려서 쓰는(=출시될) 모든 AI 이미지는 첫 아이콘부터 즉시 기록.** 나중에 몰아서 X.

### 7.1 매 에셋마다 `Docs/17_AI_GENERATED_ASSETS.md`에 한 줄

이 문서의 기존 포맷에 맞춰 기록하세요:
```text
Asset Name:        예) Icon_IronWarhammer
File Path:         예) Assets/_Project/Art/Icons/Icon_IronWarhammer.png
AI Tool:           ComfyUI (+ 베이스 체크포인트명/버전, 배경제거 = InSPyReNet-MIT)
Prompt Summary:    실제 사용한 프롬프트 요약
Generated Date:    2026-06-20
Edited By:         후처리한 사람/도구
Used In:           예) ItemData / 던전 프롭
Risk Notes:        라이선스(InSPyReNet=MIT라 깨끗)
Approved for Demo: Yes/No
```

### 7.2 워크플로 `.json`도 저장

생성에 쓴 **워크플로 .json**(또는 워크플로가 박힌 원본 PNG)을 함께 보관하면 재현 가능 + 추적이 깔끔합니다.
> ⚠️ 워크플로가 박힌 PNG를 브라우저/SNS로 받으면 WebP로 재인코딩돼 **워크플로가 날아갑니다.** 항상 원본 `.json`이나 메타데이터 보존 다운로드를 받으세요. (확인된 사실)

> **InSPyReNet(MIT)을 쓰면 라이선스 칸이 깨끗합니다.** BRIA를 쓰면 비상업 라이선스라 출시 불가. 이것만 지키세요.

자세한 정책은 `ComfyUI_Pipeline_Environment_Items.md`(스펙) 참조.

---

## 8. 막힐 때 (트러블슈팅 + 저한테 붙여넣을 문구)

| 증상 | 빠른 해결 | 저한테 줄 것 |
|---|---|---|
| Run 누르면 CUDA 에러 / `no kernel image` | Blackwell 함정 → 드라이버 최신화 + 현재 빌드 | 터미널 빨간 글자 텍스트 |
| 빨간 박스 `node type not found` | Manager → Install Missing Custom Nodes → 재시작 | 캔버스 캡처 + 빨간 노드 |
| `CUDA out of memory` | 해상도/배치 ↓, `--lowvram`, 안 되면 SD 1.5 | 빨간 글자 텍스트 |
| 투명이 안 됨 | 프롬프트로는 안 됨 → InSPyReNet 노드 + 알파 저장 노드 | 워크플로 캡처 |
| 컷아웃 가장자리에 색 테두리(halo) | 어두운 배경 금지(회색), 그림자 빼기 | 결과 이미지 |
| 흐릿/타버림 | CFG 올림/내림 | 결과 이미지 + 프롬프트 |

### 8.1 그대로 복사해서 저한테 보낼 문구 (예시)

```
ComfyUI에서 막혔어요. 다음을 첨부합니다:
1) 캔버스 전체 스크린샷
2) 빨간 테두리 난 노드 클로즈업
3) 터미널 빨간 글자(텍스트): <여기에 붙여넣기>
4) 나온 이미지
5) 쓴 프롬프트: <여기에 붙여넣기>
무엇을 고치면 될까요?
```

---

## 완료 기준

- [ ] (확인된 사실) 현재 ComfyUI Desktop이 RTX 5060 Ti에서 Run까지 에러 없이 동작 (Blackwell 함정 통과)
- [ ] SDXL 체크포인트 1개가 `models/checkpoints`에 있고 Load Checkpoint에 보임
- [ ] `ComfyUI-Inspyrenet-Rembg`(MIT) 설치됨, RMBG-2.0/BRIA **미사용**
- [ ] **첫 성공:** 중앙 물체 1개의 **투명 1024px PNG 아이콘** 1장 생성
- [ ] 그 PNG를 어시스턴트에게 전달(→ 128x128 다운스케일 + Unity 임포트)
- [ ] 해당 에셋이 `Docs/17_AI_GENERATED_ASSETS.md`에 한 줄로 기록됨 + 워크플로 `.json` 저장
- [ ] 바닥/벽 타일은 "AI 생성"이 아니라 **타일 팩 구매**로 처리 결정(또는 후순위로 명시)

---

## 다음 액션

1. **(오너)** 1단계 설치 → ComfyUI 첫 실행까지. 화면이 가이드와 다르면 그 화면을 캡처해서 저한테 주세요. (확인 필요한 부분은 버전에 따라 다를 수 있음)
2. **(오너)** 4단계 레시피로 **아이템 아이콘 1개** 도전 → 투명 PNG가 나오면 저한테 전달.
3. **(어시스턴트)** 받은 PNG를 128x128 Point 다운스케일 + Unity `ItemData` 연결 + `Docs/17` 기록.
4. **(오너+어시스턴트)** 프롭(관/화로/토템/제단)으로 확장 — 같은 워크플로 반복.
5. **(오너 결정)** 등각 바닥/벽 타일: 타일 팩 구매 vs 후순위. 결정 후 `AssetPipeline_ComfyUI_Purchased_FreeAssets.md`에 반영.
6. (선택) 일관성이 필요해지면 seed 고정 → 팔레트 고정 → (도움 필요 시) IPAdapter 순으로 같이 진행.

> 다시 한 번: **처음엔 안 되는 게 정상입니다.** 아이콘 1장부터, 막히면 캡처해서 저한테. 거기서부터 같이 갑니다.
