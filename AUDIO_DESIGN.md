# 오디오 사용처 정리

각 음원은 아래 ID와 용도로만 사용한다. 전투 중에는 발사·지속·중요 종료음만 재생하고, 일반 적중·처치·폭발은 무음으로 둔다.

## 현재 선택한 효과음

| 파일 | ID | 사용처 | 원본 |
| --- | --- | --- | --- |
| `Assets/Audio/SFX/UI/UiConfirm-UI-Sound-70.mp3` | `UiConfirm` | 일반 버튼, 탭, 공격 아이콘, 성장 카드 선택 | [UI Sound 70 — juniorsoundays](https://pixabay.com/sound-effects/film-special-effects-ui-sound-70-527837/) |
| `Assets/Audio/SFX/Combat/Mars/AttackStart-UI-Sound-24.mp3` | `AttackStart` | 마르스 포격 발사 묶음. 앞 0.10~0.15초만 사용 | [UI Sound 24 — juniorsoundays](https://pixabay.com/sound-effects/film-special-effects-ui-sound-24-527861/) |
| `Assets/Audio/SFX/Progress/StageClear-UI-Mission-Complete-Chime.mp3` | `StageClear` | 20웨이브 스테이지 클리어·시스템 완료 등록. 기본 완료음 | [UI Mission Complete Chime — SoundShelfStudio](https://pixabay.com/sound-effects/film-special-effects-ui-mission-complete-chime-527522/) |
| `Assets/Audio/SFX/Progress/WaveClear-Digital-Success-Chime.mp3` | `WaveClear` | 웨이브 정리의 밝은 디지털 성공음 | [Digital Success Chime — SoyNoviembre](https://pixabay.com/sound-effects/search/digital%20success%20chime/) |
| `Assets/Audio/SFX/Progress/GameOver-UI-Loading-End-Fail.mp3` | `GameOver` | 방어 실패 후 결과 화면으로 흩어져 전환되는 종료음 | [UI Loading End Fail — SoundShelfStudio](https://pixabay.com/sound-effects/search/ui%20loading%20end%20fail/) |
| `Assets/Audio/SFX/Progress/WaveStart-UI-Interface-03.mp3` | `WaveStart` | 새 웨이브로 전환되는 가상 시스템 신호 | [UI Interface 03 — Universfield](https://pixabay.com/sound-effects/film-special-effects-ui-interface-03-277552/) |
| `Assets/Audio/SFX/UI/UiNavigate-Soft-Pop.mp3` | `UiNavigate` | 패널 열기·닫기, 뒤로가기, 화면 전환 | [soft_pop — mikeaveloo](https://pixabay.com/sound-effects/film-special-effects-soft-pop-538611/) |
| `Assets/Audio/SFX/UI/UiNotice-Deep-UI-Chime.mp3` | `UiNotice` | 보상 등장·수령, 성장 적용, 시스템 메시지 | [Deep UI Chime — SoundShelfStudio](https://pixabay.com/sound-effects/technology-deep-ui-chime-585839/) |
| `Assets/Audio/SFX/UI/UiReject-UI-Error-Pop.mp3` | `UiReject` | 잠김, 비활성 선택, 나가기 경고 | [UI Error Pop — SoundShelfStudio](https://pixabay.com/sound-effects/film-special-effects-ui-error-pop-515668/) |
| `Assets/Audio/SFX/UI/UiAdjust-UI-Click-Soft.mp3` | `UiAdjust` | 홈 설정의 마스터·BGM·효과음 볼륨 슬라이더를 놓을 때 | [UI Click Soft — SoundShelfStudio](https://pixabay.com/sound-effects/technology-ui-click-soft-512213/) |
| `Assets/Audio/SFX/Combat/Jupiter/AttackStart-Deep-Whoosh-Bass-Impact-02.mp3` | `AttackStartJupiter` | 주피터 범위공격의 짧은 저역 전개. 앞부분만 사용 | [Deep Whoosh – Bass Impact Effect #02 — AberrantRealities](https://pixabay.com/sound-effects/film-special-effects/deep-whoosh-bass-impact-effect-02-407111/) |
| `Assets/Audio/SFX/Combat/Saturn/AttackStart-Clean-Whoosh.mp3` | `AttackStartSaturn` | 새턴의 빠른 공격 시작 | [Clean Whoosh — DRAGON-STUDIO](https://pixabay.com/sound-effects/film-special-effects-clean-whoosh-382726/) |
| `Assets/Audio/SFX/Progress/Reward-UI-Digital-Coin-Collect.mp3` | `RewardAppear` · `RewardCollect` | 보상 카드·새 항목의 시스템 등록·등장 및 수령·인벤토리 반영. 두 이벤트가 0.20초 안에 연속되면 한 번만 재생 | [UI Digital Coin Collect — SoundShelfStudio](https://pixabay.com/sound-effects/film-special-effects-ui-digital-coin-collect-524081/) |

`UiConfirm`은 모든 Unity `Button.onClick`에 공통으로 연결한다. UI는 모두 마르스 시점의 공용 조작이므로 마르스 전용 UI음은 두지 않는다.

## 추가로 필요한 효과음

| ID | 사용처 | 음색·재생 원칙 | 후보 |
| --- | --- | --- | --- |
| `Assets/Audio/SFX/Combat/Mars/AttackSustain-Energy-Hum.mp3` | `AttackSustain` | 폭발 후 화염 장판을 포함한 범위형 지속 공격의 공용 에너지 루프. 장판이 하나라도 있으면 0.35초 페이드 인, 모두 사라지거나 게임이 정지되면 페이드 아웃 | [energy hum — firestorm185 (Freesound)](https://pixabay.com/sound-effects/film-special-effects-energy-hum-29083/) |
| `Assets/Audio/SFX/Combat/Jupiter/AttackResolve-Deep-Whoosh-Bass-Impact-03.mp3` | `AttackResolve` | 주피터 범위공격의 중력 압착·삼킴 종료음. 앞 0.5~0.8초만 사용 | [Deep Whoosh – Bass Impact Effect #03 — AberrantRealities](https://pixabay.com/sound-effects/film-special-effects-deep-whoosh-bass-impact-effect-03-407109/) |
| `Assets/Audio/SFX/Combat/Defense/BarrierBreak-Low-UI-Error-Buzz.mp3` | `BarrierBreak` | 배리어가 피해를 받는 동안의 시스템 경고. 잔량 67% 초과/34~66%/33% 이하에서 같은 음색을 유지하며 최소 간격만 0.80/0.55/0.32초로 축소 | [Low UI Error Buzz — Technology](https://pixabay.com/sound-effects/technology-low-ui-error-buzz-608634/) |

후보 URL과 청음 메모는 [후보들.txt](후보들.txt)에 보관한다. 외부 음원은 확정 시 제작자·URL을 크레딧에 기록한다.

## 전투음 적용

| 공격군 | 재생 음원 |
| --- | --- |
| 포격, 낙뢰, 크로노 웨이브, 파종 | `AttackStart` |
| 전투 드론, 터렛, 창, 차크람, 포식, 압도 | `AttackStart` |
| 스피어 트랩, 중력구, 포탈 | `AttackStart` + 범위형 지속 공격이 하나라도 있을 때 `AttackSustain` + 중요한 시점의 `AttackResolve` |

`AttackStart`는 전체 전투에서 0.12초에 1회, `AttackResolve`는 0.30초에 1회로 제한한다. `AttackSustain`은 한 AudioSource만 사용해 루프하며, 범위공격 수가 0→1이 되면 0.25~0.40초 페이드 인하고 1→0이 되면 같은 길이로 페이드 아웃한다. 공격이 여럿이어도 중복 재생·재시작하지 않는다.

## BGM

| 파일 | 사용처 |
| --- | --- |
| `Hyper - C - Pad.wav` | 홈·스테이지 전반에 계속 재생하는 배경 패드 |
| `Hyper - E - Builds & Seq.wav` | 스테이지 기본 BGM. 상대 볼륨 0.80 |
| `Hyper - B1 - Percussion.wav` | 주피터 전투 레이어 |
| `Hyper - A - Bass.wav` | 새턴 전투 레이어 |

스테이지 레이어(E·B1·A)는 기본곡과 같은 시작점·길이·루프 지점을 유지하고 0.35초 페이드로 전환한다. 게임이 `Time.timeScale = 0`인 선택·정지·결과 구간에는 세 레이어를 페이드아웃한 뒤 재생 위치를 보존해 일시정지하고, 재개할 때 페이드인한다. 스테이지 진입 직후의 첫 강화 선택 중에는 E·B1·A를 시작하지 않는다. Hyper C 패드는 계속 재생한다. 스토리 장면 BGM은 전투곡과 섞지 않고 [스토리 BGM 후보](Assets/Audio/스토리_BGM_후보.md)에 별도로 관리한다.

`Absolute Space & Sci-Fi` 패키지는 크레딧에 `Music by Voltz Supreme`를 표기한다. 효과음·BGM의 전체 출처는 게임 내 라이선스 화면과 [Pixabay-Audio-Credits.txt](Assets/Resources/Licenses/Pixabay-Audio-Credits.txt)에 기록한다.

## 청음 도구

Unity 메뉴 `Tools > Protectors > 오디오 레이어 미리듣기`에서 Hyper C·E·B1·A를 각각 켜고 끄며 임의의 효과음 클립과 함께 확인한다. `효과음 1회`는 UI·발사음용이고, `범위공격 ON/OFF`는 선택 클립 하나를 루프하며 설정한 시간으로 페이드 인·아웃한다. 도구는 Editor 전용이며 에셋이나 `GameAudioLibrary`를 수정하지 않는다.

## 현재 구현 상태

1차 적용은 `UiConfirm`, `UiReject`, `AttackFire`, `WaveClear`, `StageClear`, `GameOver`, `BarrierBreak`, `AttackSustain`다. 일반 적중·처치(`ProjectileHit`, `EnemyDefeated`)에는 클립을 배정하지 않아 무음으로 둔다. `WaveClear`는 강화 선택지가 실제로 표시될 때만 재생한다. 비활성 버튼 클릭은 `UiReject`만 재생하고 `UiConfirm`은 재생하지 않는다. 스테이지 정보의 경계 이전·다음과 현재 전투 외 미등록 스테이지의 시작 버튼도 여기에 포함한다. `BarrierBreak`는 배리어가 살아 있는 피격에만 재생하며, 잔량 67% 초과/34~66%/33% 이하에 따라 같은 음색으로 점차 빨라진다. `AttackSustain`은 화염 장판이 하나라도 유지될 때 한 AudioSource만 사용한다. 배리어 HP가 0이면 `BarrierBreak`를 재생하지 않고 바로 `GameOver`를 재생한다.
