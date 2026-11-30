# SongLoop.cs

AudioSource에서 곡을 전환하며 배경음을 반복한다.

[대분류](../%EC%8A%A4%ED%81%AC%EB%A6%BD%ED%8A%B8%20%EB%8C%80%EB%B6%84%EB%A5%98.md) · [원본 C#](../../Assets/SongLoop.cs) · [관련 기능](../%ED%94%84%EB%A1%9C%EC%A0%9D%ED%8A%B8%20%EA%B0%9C%EC%9A%94.md)

## SongLoop

| 함수 | 접근 |
| --- | --- |
| [[#Start]] | `private` |
| [[#OnSongEnd]] | `private` |
| [[#Update]] | `private` |

### Start

AudioSource로 첫 클립을 재생하고 길이에 맞춰 전환을 예약한다.

- **입력** 없음
- **출력** 없음

### OnSongEnd

다음 곡을 선택해 배경음 재생을 이어간다.

- **입력** 없음
- **출력** 없음

### Update

현재 프레임별 작업이 비어 있다.

- **입력** 없음
- **출력** 없음
