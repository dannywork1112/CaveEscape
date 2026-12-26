# 동굴 탈출 (Cave Escape)

1인칭으로 블록 동굴을 파며 단서 10개를 찾아 탈출하는 Unity 게임 프로토타입입니다.
부서진 블록은 물리 조각이 되고, 청소기로 빨아들여 분쇄기에 팔아 장비를 강화합니다.

![블록을 부수는 화면](docs/images/break.jpg)

| 동굴 | 검기 | 탈출 |
|---|---|---|
| ![동굴 내부](docs/images/cave.jpg) | ![검 무기의 관통 검기](docs/images/sword.jpg) | ![탈출 성공 화면](docs/images/escape.jpg) |

블록 지형, 대량 파편 물리, 흡입 흐름을 AI 도구의 보조를 받아 구현하고, 측정하며 개선한 개인 프로젝트입니다.

- [구조 설계](#구조-설계)
- [최적화](#최적화)
- [문제 해결](#문제-해결)
- [핵심 시스템](#핵심-시스템)
- [조작](#조작)
- [현재 한계와 다음 단계](#현재-한계와-다음-단계)

## 핵심 흐름

```mermaid
flowchart LR
    A[채굴] --> B[조각 흡입] --> C[판매] --> D[강화] --> A
    A --> E[단서 발견] --> F[무기·강화 해금] --> A
    E -->|10개 모두| G([탈출])
```

## 구조 설계

```mermaid
flowchart TB
    subgraph MB[MonoBehaviour]
        GM[GameManager<br/>조립·실행 순서]
        PL[Player·Tools<br/>이동·도구 사용]
        WP[Weapons·Skills·Upgrades<br/>무기·기술·강화]
        CAVE[CaveManager<br/>진행·지도·설비]
        FX[Fx<br/>소리·파티클·화면 효과]
        SAVE[SaveSession<br/>저장·복원]
        MENU[GameMenu<br/>메뉴·설정]
    end
    subgraph ECS[ECS 시스템]
        VOX[VoxelSystem<br/>지형·파괴·붕괴]
        DEB[Debris<br/>조각 물리]
        VAC[VoxelVacuumSystem<br/>흡입·분출]
        SELL[VoxelSellSystem<br/>판매]
    end
    DATA[(ScriptableObject<br/>데이터 에셋)]

    GM --> PL
    GM --> WP
    GM --> CAVE
    GM --> FX
    GM --> SAVE
    GM --> MENU
    GM -->|명령 컴포넌트| ECS
    DATA -.-> MB
    DATA -.-> ECS
```

### 채굴에서 판매까지

```mermaid
sequenceDiagram
    participant P as 플레이어
    participant G as GameManager
    participant V as VoxelSystem
    participant S as 흡입·판매 시스템
    P->>G: 타격 입력
    G->>V: VoxelCommand
    V->>V: 피해 누적·파괴·붕괴 판정
    V-->>S: 물리 조각 (BoxTag)
    P->>G: 청소기 흡입, 분쇄기에 내뿜기
    G->>S: VoxelVacuum 요청
    S-->>G: 판매 금액
```

### 한 클래스에 몰린 책임 나누기

- **문제:** 컨트롤러 하나(약 2,600줄)가 이동, 타격, 무기 모델, 청소기, 강화 메뉴, HUD를 모두 처리했습니다.
- **변경:** 기능별 클래스로 나누고, 이후 `GameManager`(규칙·흐름), `Player`(이동·도구), `CaveManager`(던전 제어), `CaveTool`(던전 생성)로 다시 정리했습니다.
- **결과:** `GameManager`는 객체를 조립하고 프레임 실행 순서를 정합니다. 효과 클래스(약 1,100줄)도 소리·파티클·화면 효과로 나눴습니다.
- 코드: [`GameManager`](Assets/_Project/Scripts/Core/GameManager.cs)

### 도구와 동작 분리

- **문제:** 흡입, 타격, 내뿜기가 플레이어 코드에 섞여 있었습니다.
- **변경:** 도구(`HandTool`)가 주 동작과 보조 동작(`ToolAction`)을 갖고, 플레이어는 조작으로 도구를 사용합니다.
- **결과:** 동작을 바꿔 끼워 도구를 구성합니다.
- 코드: [`HandTool`](Assets/_Project/Scripts/Tools/HandTool.cs)

### 데이터와 코드 분리

- **문제:** 수치와 문구가 코드에 직접 적혀 있고, 배열 순서에 의미가 숨은 값이 있었습니다.
- **변경:** 밸런스·연출 값은 ScriptableObject로, 화면 문구는 키로 읽는 스트링 테이블로 옮겼습니다. 청소기 데이터는 청소기 테이블이 갖게 했습니다.
- **결과:** 수치와 문구를 인스펙터에서 고칠 수 있습니다.

### 기술과 강화의 확장 구조

- **문제:** 기술 관리 코드가 기술 종류를 알아야 했고, 기술이 인벤토리·타이머·ECS까지 접근할 수 있었습니다.
- **변경:** 기술마다 데이터 클래스와 동작 클래스를 두고, 기술에 넘기는 `SkillContext`를 강화값 조회, 지형 요청, 효과로 좁혔습니다. 강화 단계는 무기와 청소기가 각자 갖고, 구매는 `UpgradeShop`이 처리합니다.
- **결과:** 새 기술은 데이터·동작 클래스를 추가해 무기 에셋에 연결합니다. 새 무기는 무기 에셋을 만들고 `WeaponUpgradeTable`의 무기 목록에 추가합니다.
- 코드: [`UpgradeShop`](Assets/_Project/Scripts/Upgrades/UpgradeShop.cs)

### 저장 대상이 늘어도 고치는 곳을 한정하기

- **문제:** 돈, 무기, 강화, 단서, 설비, 위치, 지형이 서로 다른 객체와 ECS에 흩어져 있습니다.
- **변경:** 상태를 가진 객체가 `ISaveable`로 자기 값을 내보내고 되돌립니다. 순서는 `SaveSession`이 정하고, `SaveService`는 파일 읽기·쓰기만 맡습니다.
- **결과:** 저장할 대상이 늘면 그 객체에 인터페이스를 구현해 목록에 추가합니다.
- 코드: [`SaveSession`](Assets/_Project/Scripts/Save/SaveSession.cs), [`ISaveable`](Assets/_Project/Scripts/Save/ISaveable.cs)

## 최적화

따로 적지 않은 측정값은 Unity 에디터에서 잰 것입니다. ECS 전환과 굳히기 사례의 초기 수치는 이 게임의 전신인 프로토타입에서 잰 값입니다.

### 조각 수천 개에서 프레임 급락 → ECS 전환

| 단계 | 내용 |
|---|---|
| 현상 | 벽을 부숴 조각이 수천 개 쌓이면 심하게 끊겼습니다. |
| 측정 | GameObject + PhysX 방식에서 조각 5,000개일 때 약 13 FPS였습니다. |
| 시도 | 조각 묶어 그리기, 멈춘 조각 고정, 생성 나누기를 했지만 충분하지 않았습니다. |
| 변경 | 조각을 ECS(Unity Physics, Burst)로 옮기는 시험 씬을 먼저 만들었습니다. |
| 결과 | 5,000개가 쌓인 상태에서 약 460~500 FPS였습니다. |

두 측정은 조건이 다릅니다. ECS 시험 씬은 조각이 가지런히 떨어지고 벽, 청소기, 판매가 없었으므로, 배수 비교가 아니라 전환을 결정한 근거로만 봅니다.

### 조각 수보다 움직이는 조각 수가 문제 → 굳히기

| 단계 | 내용 |
|---|---|
| 현상 | 쌓여 있을 때는 괜찮은데 조각을 쓸어 담으면 급격히 느려졌습니다. |
| 측정 | 조각 10,000개가 가만히 있으면 214 FPS, 쓸어 담으면 2 FPS였습니다. |
| 원인 | 움직이는 조각은 접촉 생성과 솔버 계산이 계속 발생합니다. Unity Physics에는 sleep이 없습니다. |
| 변경 | 일정 시간 느린 조각은 속도 컴포넌트를 떼어 정적 충돌체로 바꾸고, 필요하면 다시 깨웁니다. |
| 결과 | 현재 게임에서 끔/켬 비교: 평균 13.51ms(조각 7,053개) → 4.69ms(7,896개), p99 20.91 → 7.83ms. 각 1회 측정입니다. |

- 코드: [`BoxFreezeSystem`](Assets/_Project/Scripts/Debris/BoxFreezeSystem.cs), [`BoxRestJob`](Assets/_Project/Scripts/Debris/BoxRestJob.cs)

### 끊기는 프레임 분석

| 단계 | 내용 |
|---|---|
| 현상 | 검의 큰 검기를 쓸 때 프레임이 끊겼습니다. |
| 측정 | 33.75ms 프레임에서 물리 그룹이 21ms였고, `BoxFreezeSystem`이 14ms로 보였습니다. |
| 원인 | 14ms는 `Complete()`에서 물리 Job을 기다린 시간이었고, 정지 판정 Job 자체는 거의 0ms였습니다. |
| 판단 | 정지 판정 로직은 고칠 대상이 아니라고 봤습니다. 대기 구간 개선은 남은 과제입니다. |

### 효과가 없어 되돌린 변경

| 시도 | 기대 | 측정 결과 | 결정 |
|---|---|---|---|
| 굳히기 대기 0.5초 → 0.25초 | 움직이는 조각 감소 | 평균 8.37 → 8.34ms, p99 26.28 → 27.09ms | 되돌림 |
| 조각을 500개씩 나눠 생성 | 순간 끊김 감소 | 재측정에서 평균 9.02 → 8.75ms, p95 18.89 → 20.30ms. 첫 측정의 차이가 재현되지 않음 | 되돌림 |

### 제한 없는 프레임으로 높았던 GPU 사용량 → 프레임 상한

| 단계 | 내용 |
|---|---|
| 현상 | 빌드에서 GPU 사용량이 95% 이상이었습니다. |
| 측정 | 327 FPS(3.1ms)로 필요 이상의 프레임을 그리고 있었습니다. |
| 원인 | 성능 측정을 위해 수직동기화를 끈 채 상한을 두지 않았습니다. |
| 변경 | 기본 상한을 모니터 주사율로 두고, 메뉴와 백그라운드에서는 60으로 낮춥니다. 설정에서 바꿀 수 있습니다. |
| 결과 | 144 제한에서 약 43%였습니다. 빌드에서 확인한 한 번의 값입니다. |

측정 도구: F3 성능 표시, F4 CSV 기록([`PerfCapture`](Assets/_Project/Scripts/Core/PerfCapture.cs)), Unity Profiler.

## 문제 해결

### 조각을 내뿜을 때 큰 상자가 번쩍이던 문제

- **현상:** 청소기로 내뿜는 동안 큰 상자가 계속 보였습니다.
- **원인:** 프리팹을 복제한 뒤 `LocalTransform`만 설정해, 화면에 쓰이는 `LocalToWorld`에 프리팹 값(크기 1m)이 한 프레임 남았습니다.
- **해결:** 생성 직후 `LocalToWorld`도 같은 값으로 설정했고, 증상이 사라진 것을 확인했습니다.

### 에디터에서는 정상인데 빌드에서만 깨지던 화면

| 현상 | 원인 | 해결 |
|---|---|---|
| 화면 전체가 분홍색 | 안개 셰이더 변형이 빌드에서 제거됨 | 사용하는 안개 방식을 그래픽 설정에 직접 지정 |
| 검이 분홍색 | 실행 중에 켜는 발광 키워드의 변형이 없음 | 머티리얼에 키워드를 켜 둠 |
| 마무리 검기에서 화면이 뿌옇게 덮임 | 후처리 셰이더 변형 제거 | 후처리 변형 제거 옵션 해제 |
| 타격 범위 외곽선이 안 보임 | 이름으로 찾는 셰이더가 빌드에 없음 | `Resources` 폴더로 이동 |
| 분쇄기 입구와 표식 기둥이 안 보임 | 실행 중에 만든 도형의 기본 머티리얼을 URP가 그리지 못함 | URP Lit 머티리얼을 지정하고, 필요한 변형을 가진 머티리얼을 빌드에 포함 |

## 핵심 시스템

### 지형: 격자와 표면 엔티티 분리

지형 전체는 byte 격자로 들고, 공기에 닿는 표면만 블록 엔티티로 만듭니다. 내부 블록은 파서 드러날 때 생성합니다. 실제 격자는 600×50×450(약 1,350만 칸)입니다.

- 코드: [`CaveLayout`](Assets/_Project/Scripts/Cave/CaveLayout.cs), [`VoxelSystem.Build`](Assets/_Project/Scripts/Terrain/VoxelSystem.Build.cs), [`VoxelSystem.Break`](Assets/_Project/Scripts/Terrain/VoxelSystem.Break.cs)

### 흡입: 단계별 상태 전환

범위 판정, 물리로 끌기, 노즐 진입, 물리 제거 후 연출 이동, 탱크 저장 순서입니다. 버튼을 놓으면 겹침을 풀면서 조각을 나눠 물리 월드로 돌려놓습니다.

- 코드: [`VacuumController`](Assets/_Project/Scripts/Vacuum/VacuumController.cs), [`VoxelVacuumSystem`](Assets/_Project/Scripts/Vacuum/VoxelVacuumSystem.cs), [`BoxPullJob`](Assets/_Project/Scripts/Vacuum/BoxPullJob.cs), [`BoxSeparateJob`](Assets/_Project/Scripts/Vacuum/BoxSeparateJob.cs)

### 월드 제작 파이프라인

방 배치 규칙으로 지형 파일과 표면 블록을 에디터에서 미리 굽고, 실행할 때 설계 서명이 같으면 재사용하고 다르면 다시 만듭니다.

- 코드: [`CaveTerrainRules`](Assets/_Project/Scripts/Data/CaveTerrainRules.cs), [`CaveTerrainBaker`](Assets/_Project/Scripts/Editor/CaveMap/CaveTerrainBaker.cs)

### 저장과 이어하기

단서 획득과 파이프 설치 때, 일정 간격, 종료할 때 자동 저장합니다. 임시 파일에 쓴 뒤 교체해 쓰는 도중 꺼져도 이전 저장이 남고, 지형은 압축해서 담습니다. 동굴 설계 서명이 다르면 불러오지 않습니다.

### 메뉴와 화면 설정

처음 화면, 일시정지 메뉴, 설정 창이 있습니다. 해상도, 화면 모드(창·테두리 없는 창·전체 화면), 프레임 제한, 수직동기화를 고를 수 있고, UI는 화면 크기에 맞춰 조절됩니다.

- 코드: [`GameMenu`](Assets/_Project/Scripts/UI/GameMenu.cs), [`GameSettings`](Assets/_Project/Scripts/Core/GameSettings.cs)

### 무기

주먹, 망치, 곡괭이, 검의 네 가지입니다. 망치는 충전 강타, 곡괭이는 연쇄 채굴, 검은 관통 검기를 씁니다.

## 개발 환경

| 항목 | 버전 |
|---|---|
| Unity | 7000.0.0a20 (알파) |
| 렌더 파이프라인 | URP 17.7 |
| ECS | Entities / Entities Graphics / Unity Physics 7.0 |
| 입력 | Input System |
| 실행 씬 | `Assets/Scenes/Cave.unity` |

## 조작

| 키 | 동작 |
|---|---|
| W A S D, Shift | 이동, 달리기 |
| 좌클릭 / 우클릭 | 타격 / 무기 기술 |
| 1 / 2 / 휠 | 무기 / 청소기 / 무기 선택 |
| Tab | 강화 메뉴 |
| F | 단서 조사 |
| E | 파이프 설치 |
| G | 조각 굳히기 켜기·끄기 |
| Esc | 일시정지 메뉴 |

디버그: F3(디버그 모드), F4(성능 기록), F5(전체 해금), Z(다음 단서), V(조각 드랍), R(조각 삭제), C(흡입 범위), F8(즉시 저장), F9(저장 삭제 후 새 게임)

## 폴더 구조

`Assets/_Project/Scripts/` (네임스페이스 `CaveEscape`)

| 위치 | 역할 |
|---|---|
| `Core/` | `GameManager`(조립, 프레임 실행 순서), 지갑, 설정, 디버그, 성능 기록 |
| `CameraRig/` | 카메라와 화면 효과 |
| `Player/`, `Tools/` | 이동, 도구와 도구 동작 |
| `Weapons/`, `Skills/`, `Upgrades/` | 무기, 무기 기술, 강화 |
| `Terrain/` | 지형 생성, 피해, 파괴, 붕괴 판정 |
| `Debris/`, `Vacuum/`, `Sell/` | 조각 물리, 흡입, 판매 |
| `Cave/` | 동굴 진행, 조명, 미니맵, 장식, 파이프 |
| `UI/`, `Visuals/` | HUD, 메뉴, 강화 창, 도구·범위 표시 |
| `Save/` | 저장과 복원 |
| `Fx/` | 소리(코드 합성), 파티클, 화면 효과 |
| `Data/` | ScriptableObject 정의 |
| `Editor/` | 동굴 지형 굽기, 방 배치 도구 |

## 현재 한계와 다음 단계

- Unity 알파 버전을 대상으로 하며, 다른 버전의 호환성은 확인하지 않았습니다.
- Job을 예약한 뒤 바로 완료를 기다리는 구간이 있습니다. 실제 병목으로 확인되는 곳부터 개선할 예정입니다.
- 성능 측정은 대부분 에디터에서 한 것이라, 빌드와 고정된 조건에서 다시 재야 합니다.
- 흩어진 조각과 벽에 누적된 부분 피해는 저장하지 않습니다.
- 저장 칸은 하나입니다.
