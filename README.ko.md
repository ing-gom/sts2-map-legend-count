# StS2 지도 범례 개수 (Map Legend Count)

지도 **범례(legend)의 각 아이콘 옆에 개수를 붙여주는** 아주 가벼운 **Slay the Spire 2** 모드입니다. 현재 막(act) 지도에 각 방 종류가 몇 개 있는지 한눈에 보입니다.

> `일반몹 ×25`, `정예 ×25`, `상점 ×1`, `휴식 ×5`, `보물 ×7`, `미지 ×4` …

[English README](README.md)

![개수가 표시된 지도 범례](docs/screenshot.png)

---

## 무엇을 하나

막 지도가 (재)생성될 때마다, 모드가 지도의 노드를 종류별로 세어 범례 항목 라벨 뒤에 총 개수를 붙입니다. 그 외에는 아무것도 바꾸지 않는 **읽기 전용 표시 오버레이**입니다.

범례가 다루는 여섯 가지 방 종류:

| 범례 항목 | 세는 대상 |
|---|---|
| 미지 `?` | 미스터리 / 이벤트 타일 |
| 상점 | 상점 |
| 보물 | 고정 유물 방 |
| 휴식 | 모닥불 |
| 일반몹 | 일반 몬스터 |
| 정예 | 엘리트 |

**보스**와 **시작 노드**는 범례에 항목이 없어 개수에서 제외됩니다.

[Concept Maps]·[Random Map] 같은 테마 모드와 함께 쓰면 잘 어울립니다 — 예를 들어 *정예 시련장(Elite Gauntlet)* 맵은 곧바로 `정예 ×25`로 보입니다.

## 왜

범례는 어떤 아이콘이 있는지는 알려주지만, *몇 개* 있는지는 알려주지 않습니다. 이 막이 엘리트가 많은지, 상점이 풍부한지, 휴식이 부족한지 판단할 때 필요한 건 바로 그 숫자죠 — 원래는 지도 전체를 눈으로 훑어 직접 세야 알 수 있던 정보입니다.

## 참고

- **표시 전용.** 방 종류/내용/RNG/멀티플레이 동기화는 전혀 건드리지 않습니다 — 본인 화면의 범례 텍스트만 다시 씁니다.
- 다른 지도 모드와 함께 써도 안전합니다(그 모드들이 지도를 다 바꾼 뒤의 최종 지도를 읽습니다).
- 현지화 반영: 방 종류 이름은 게임 자체 문자열(현재 언어)에서 가져오고 뒤에 `×N`만 붙입니다.

## 설치

1. [GitHub Releases](../../releases)(또는 Steam 창작마당 페이지)에서 최신 `Sts2MapLegendCount-vX.Y.Z.zip`을 받습니다.
2. `Sts2MapLegendCount/` 폴더를 `<Slay the Spire 2 설치 경로>/mods/`에 풀어 다음 구조가 되게 합니다:
   ```
   <Slay the Spire 2>/mods/Sts2MapLegendCount/Sts2MapLegendCount.dll
   <Slay the Spire 2>/mods/Sts2MapLegendCount/Sts2MapLegendCount.json
   ```
3. 게임을 실행하고 지도를 엽니다.

## 소스에서 빌드

요구사항: .NET SDK 9.0, Godot.NET.Sdk 4.5.1(자동 해석), 로컬 Slay the Spire 2 설치(자동 감지).

```sh
dotnet build Sts2MapLegendCount.csproj -c Release
```

빌드하면 `Sts2MapLegendCount.dll`과 `Sts2MapLegendCount.json`이 `<sts2>/mods/Sts2MapLegendCount/`로 복사됩니다.

## 설정

- **모드 끄기:** 실행 전 `STS2_LEGEND_COUNT_DISABLED=1` 환경변수를 설정합니다.

## 동작 원리

`NMapScreen.SetMap`(막마다 새 `ActMap`과 함께 1회 호출)에 Harmony postfix 하나를 걸어 `map.GetAllMapPoints()`를 `PointType`별로 세고, `MapLegend/LegendItems` 아래 범례 항목들을 순회하며 각 `NMapLegendItem` 라벨을 게임 자체 `LocString` + `  ×<개수>`로 다시 씁니다. 매 막마다 현지화 원본에서 재구성하므로 멱등(개수가 누적되지 않음)합니다.

## 크레딧

- **MegaCrit** — Slay the Spire 2.
- **HarmonyX** — 런타임 패치 라이브러리(게임에 번들, 여기서 재배포하지 않음).

## 라이선스

[MIT](LICENSE).

[Concept Maps]: https://github.com/ing-gom/sts2-concept-map
[Random Map]: https://github.com/ing-gom/sts2-random-map
