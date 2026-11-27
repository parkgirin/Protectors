# Protectors 스토리 BGM 후보

작성일: 2026-10-01
대상: Absolute Space & Sci-Fi Vol. 1 (Voltz Supreme)
https://voltzsupreme.itch.io/absolute-space-sci-fi

## 사용 원칙

- 아래 곡들은 모두 무한 루프용으로 제작된 44 kHz / 16-bit WAV입니다.
- 우선 `Full.wav` 또는 명시된 프리믹스 버전으로 장면의 분위기를 잡고, 필요한 경우 같은 제목의 A-F 스템을 동시에 시작해 강약을 조절합니다.
- 시작점에 짧은 페이드를 넣으면 루프 전환이 더 자연스럽습니다.
- 현재 게임플레이용 `Hyper`는 빠른 전투 전용으로 유지하고, 스토리 컷신에는 아래 세트를 별도로 배치합니다.

## 우선 후보

| 스토리 용도 | 1순위 파일 | 분위기 / 사용 이유 | 레이어 조합 제안 |
| --- | --- | --- | --- |
| 로고, 프롤로그, 챕터 시작 | `A-P - Absolute Space & SciFi - Voltz Supreme/Opening Title - Normal.wav` | 짧고 명확한 타이틀용 도입. 가장 안전한 기본 선택입니다. | 긴장감을 더할 때만 `Opening Title - Disonance.wav`를 대체 사용 |
| 작전 브리핑, 출격 준비, 조용한 대화 | `A-P - Absolute Space & SciFi - Voltz Supreme/Preperation - Full.wav` | 70 BPM, 3/4 박자. 전투 직전의 준비와 결심에 어울립니다. | 기본은 `B - Pads`; 전개 시 `A - Bass`, `C - Snares`, `D1 - Synths`를 순서대로 추가 |
| 평온한 행성 도착, 동료 대화, 회복 | `R-S - Absolute Space & SciFi - Voltz Supreme/Relaxing Planet - Full.wav` | 122 BPM이지만 부드러운 우주/행성 분위기. 밝은 캐주얼 톤을 살리기 좋습니다. | `A - Pads` + `C - Poly`를 기본으로, 활기를 더할 때 `F - Poly Arp` |
| 우주 항해, 미지의 장소 탐색 | `R-S - Absolute Space & SciFi - Voltz Supreme/Space Drift - Peace.wav` | 이동 장면에서 과도하게 불안하지 않은 공백감과 SF 분위기를 만듭니다. | 일반 탐색은 `A - Calm Poly` + `D - Pads`; 불길한 단서에는 `B - Creepy Poly` 또는 `C - Corrupted Poly` 추가 |
| 별, 우주 경관, 감정적인 회상/승리 | `S-T - Absolute Space & SciFi - Voltz Supreme/Stars - Full.wav` | 120 BPM, 6/8. 서정적이고 스케일이 큰 컷신에 적합합니다. | 잔잔한 버전은 `Stars - Sparse.wav`; 감정을 끌어올릴 때 `C - Orchestra` 추가 |
| 경고, 함정 발견, 보스 전 대화 | `S-T - Absolute Space & SciFi - Voltz Supreme/Suspense - Full.wav` | 70 BPM의 느린 압박감. 스토리의 위협을 분명하게 전달합니다. | 초반 `C - Pads`, 징후 발생 시 `B - Bass`, 직전에는 `A - Drum` 추가 |
| 폐허 행성, 지상 조사, 느린 추적 | `S-T - Absolute Space & SciFi - Voltz Supreme/Terrain - Full.wav` | 76 BPM. 행성 표면을 걷거나 조사하는 장면에 안정적인 추진력을 줍니다. | 기본 `D - Pad` + `E - Poly`; 이동감을 높일 때 `F - Arp`, 위험 시 `A - Bass` |
| 미지의 통신, 기계/외계 신호, 단서 해석 | `U - Absolute Space & SciFi - Voltz Supreme/Unknown Signals - Mellow.wav` | 96 BPM의 신비로운 전자 질감. 정보 발견과 미스터리에 가장 잘 맞습니다. | `A - Pads` + `B1 - Mellow Arp`로 시작하고, 밝혀지는 순간 `E - Melodies` / `D - Percussion` 추가 |

## 보조 후보

| 상황 | 추천 파일 | 메모 |
| --- | --- | --- |
| 유쾌한 승리 직후, 팀의 자신감 | `A-P - Absolute Space & SciFi - Voltz Supreme/Bold - Full.wav` | 110 BPM. 밝지만 전투력이 있어 긴 컷신보다는 짧은 결과 화면에 적합합니다. |
| 큰 희생, 패배, 공포 연출 | `A-P - Absolute Space & SciFi - Voltz Supreme/Death - Pads.wav` | 저속(70 BPM)이며 매우 어두운 톤입니다. 캐주얼한 기본 정서에서는 남용하지 않습니다. |
| 전투 중 추격 컷신 | `A-P - Absolute Space & SciFi - Voltz Supreme/Hyper - Full 00.wav` | 100 BPM. 현재 게임플레이 테마와 연결감은 좋지만, 대사 비중이 큰 장면에는 과합니다. |

## 빠른 선정 가이드

1. 시작/세계관 소개: `Opening Title - Normal`
2. 작전실/대화: `Preperation - Full`
3. 밝은 행성 휴식: `Relaxing Planet - Full`
4. 우주 이동: `Space Drift - Peace`
5. 미지의 단서: `Unknown Signals - Mellow`
6. 위협 및 보스 전 대화: `Suspense - Full`
7. 감정적 결말 또는 우주 경관: `Stars - Full`

## 구현 메모

- `Full` 또는 프리믹스 파일 하나만 쓸 때는 일반 BGM처럼 재생합니다.
- 스템을 쓸 때는 같은 제목 세트의 파일만 함께 사용하고, 모든 AudioSource를 같은 DSP 시간에 시작합니다.
- 대사가 있는 컷신은 Pads/Arp 중심의 저밀도 조합을 우선하고, Bass/Drum은 사건 발생 순간에만 페이드 인합니다.