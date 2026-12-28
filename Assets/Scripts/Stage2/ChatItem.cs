using System.Collections.Generic;
using UnityEngine;

public enum ChatSpeaker { Player, Other }
public enum BubbleContentType { Text, Attachment }
public enum ChatItemType { Message, DateDivider, Invite, Choice, Alarm }

[System.Serializable]
public class ChatChoice
{
    [TextArea] public string text;
    public string nextId; // 고르면 이어질 대사 묶음

    // 100점 만점 기준 증감값
    public int love;
    public string loveTarget; // 단톡에서 호감도가 바뀔 캐릭터
    public int progress;
    public int contribution;
}

[System.Serializable]
public class ChatItem
{
    public ChatItemType itemType = ChatItemType.Message;

    [Header("Message용")]
    public ChatSpeaker speaker;
    public string speakerId; // 상대방(Other)일 때 어느 캐릭터인지 (예: "A", "B", "C"). 초상화 매칭에 사용
    public BubbleContentType contentType = BubbleContentType.Text;
    [TextArea] public string text;
    public Sprite attachmentImage; // contentType이 Attachment일 때 사용

    [Header("DateDivider / Invite용")]
    public string dateLabel; // 예: "2026년 8월 5일" 또는 "DAY 1" (DateDivider용)
    // Invite용 텍스트는 위 text 필드를 그대로 사용

    [Header("Choice용")]
    public List<ChatChoice> choices;

    [Header("Alarm용")]
    public string nextId; // 알림을 누르면 이어질 대사 묶음

    [Header("공통")]
    public float delayAfter = 2f; // 이 메시지가 뜬 후 다음 메시지까지 대기시간
}

// 대사 묶음. 선택지에 따라 다음 묶음이 갈라짐
public class ChatBlock
{
    public string id;
    public List<ChatItem> items = new List<ChatItem>();
    public string nextId; // 비어 있으면 대화 끝
}

public class ChatScript
{
    public string startId;
    public Dictionary<string, ChatBlock> blocks = new Dictionary<string, ChatBlock>();
}
