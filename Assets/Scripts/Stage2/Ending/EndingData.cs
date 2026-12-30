using UnityEngine;

public enum EndingType
{
    Clear,      // 클리어
    Burnout,    // 독박 엔딩
    LoveA,      // A 연애 엔딩
    LoveB,      // B 연애 엔딩
    Timeout     // 기한초과 엔딩 (BAD END)
}

[CreateAssetMenu(fileName = "EndingData_", menuName = "Game/Ending Data")]
public class EndingData : ScriptableObject
{
    public EndingType endingType;

    [Header("창")]
    public WindowTheme theme;
    public string windowTitle;               // 제목줄 문구

    [Header("내용")]
    public Sprite illustration;              // 타이틀 글자 포함 이미지
    [TextArea] public string message;        // 하단 대사 (비우면 메시지 박스 숨김)

    [Header("표시할 버튼")]
    public bool showTitleButton = true;      // 타이틀 화면으로
    public bool showRetryButton = true;      // 스테이지 다시 도전
    public bool showResultButton = false;    // 최종 결과 보러가기 (클리어 전용)
}