# 프로텍터즈 오디오 설정

런타임 오디오 시스템은 첫 씬이 열리기 전에 자동으로 생성됩니다.
따라서 `AudioManager` 프리팹이나 씬 오브젝트를 따로 만들 필요가 없습니다.

## 음원 연결하기

1. 직접 소유했거나 사용 권한을 확인한 음원 파일을 프로젝트로 가져옵니다.
   `Assets/Audio` 폴더 사용을 권장하지만, 다른 폴더에 넣어도 됩니다.
2. `Assets/Resources/Audio/GameAudioLibrary.asset`을 선택합니다.
3. Home BGM과 스테이지용 파일 세 개를 다음 필드에 연결합니다.
   - **Home Music**: 홈 화면에서 반복 재생할 BGM
   - **Stage Base Music**: Mars를 중심으로 항상 재생되는 기본 믹스
   - **Jupiter Music Layer**: Jupiter 합류 시 추가할 Stem
   - **Saturn Music Layer**: Saturn 합류 시 추가할 Stem
4. `Sound Effects`의 각 항목을 펼친 뒤 **Clips**에 효과음 변형을 하나 이상
   추가합니다. 여러 파일을 넣으면 재생할 때마다 하나를 무작위로 선택합니다.

Stage Base, Jupiter, Saturn 음원은 반드시 같은 작업 세션에서 다음 조건으로
내보내야 합니다.

- Sample Rate가 같아야 합니다.
- 시작 지점이 같아야 합니다.
- 전체 길이가 같아야 합니다.
- 앞부분의 무음도 임의로 잘라내면 안 됩니다.

시스템은 세 음원을 동일한 DSP 시각에 예약 재생합니다. 따라서 처음에는
음소거된 Stem도 캐릭터 합류 후 페이드 인될 때 기본 음악과 박자가 정확히
맞습니다.

## 런타임 제어

현재는 캐릭터가 구현되기 전의 청취 테스트를 위해 Unity 상단 메뉴에서
`Tools > Protectors > 오디오 레이어 미리듣기`를 선택할 수 있습니다. 플레이모드나
변환 과정 없이 `GameAudioLibrary`에 현재 연결된 세 Stem을 Editor 전용
`AudioSource`로 동시에 반복 재생합니다.

테스트용 연결은 다음과 같습니다.

- Home: `Hyper - C - Pad.wav`
- Mars 기본: `Hyper - E - Builds & Seq.wav`
- Jupiter: `Hyper - A - Bass.wav`
- Saturn: `Hyper - B1 - Percussion.wav`

미리듣기 창에서는 Jupiter와 Saturn을 각각 켜거나 끌 수 있으며 `Mars`,
`Mars + Jupiter`, `전체 3레이어` 프리셋도 사용할 수 있습니다.

이 도구는 `Editor` 폴더에만 있으므로 게임 빌드에는 포함되지 않습니다. 실제
캐릭터가 음악을 제어하게 된 뒤에도 음원 조합을 점검하는 용도로 남겨둘 수 있습니다.

Jupiter 레이어를 켭니다.

```csharp
AudioManager.Instance.SetCharacterLayer("Jupiter", true);
```

Saturn 레이어를 켭니다.

```csharp
AudioManager.Instance.SetCharacterLayer("Saturn", true);
```

투사체 명중 효과음을 재생합니다.

```csharp
AudioManager.Instance.PlaySfx(GameSfx.ProjectileHit);
```

레이어를 끄려면 두 번째 인자에 `false`를 전달하면 됩니다.

```csharp
AudioManager.Instance.SetCharacterLayer("Jupiter", false);
```

`GameManager.UnlockSpecialCharacter`와 현재 전투·결과 처리 흐름은 이미 오디오
시스템에 연결되어 있습니다. 씬이 열리면 모든 UI 버튼에도 확인 효과음이
자동으로 연결됩니다.

## 음량 설정

기존 전체 음량 슬라이더는 그대로 사용할 수 있습니다. 음악과 효과음 슬라이더를
추가하려면 각각 다음 메서드를 Slider의 `On Value Changed` 이벤트에 연결합니다.

- 음악: `HomeSettingsUI.SetMusicVolume`
- 효과음: `HomeSettingsUI.SetSfxVolume`

전체 음량, 음악 음량, 효과음 음량은 모두 `PlayerPrefs`에 저장됩니다.
