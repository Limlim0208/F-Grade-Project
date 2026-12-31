using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChatManager : MonoBehaviour
{
    [Header("스크롤 영역")]
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private RectTransform contentParent;

    [Header("플레이어 말풍선")]
    [SerializeField] private ChatBubbleView playerTextTailBubble;
    [SerializeField] private ChatBubbleView playerTextNoTailBubble;
    [SerializeField] private ChatBubbleView playerAttachmentBubble;

    [Header("상대방 말풍선")]
    [SerializeField] private ChatBubbleView otherTextTailBubble;
    [SerializeField] private ChatBubbleView otherTextNoTailBubble;
    [SerializeField] private ChatBubbleView otherAttachmentBubble;

    [Header("날짜 구분자")]
    [SerializeField] private DateDividerView dateDividerPrefab;

    [Header("초대 알림")]
    [SerializeField] private InviteNotificationView inviteNotificationPrefab;

    [Header("선택지")]
    [SerializeField] private ChoiceButtonView choiceButtonPrefab;
    [SerializeField] private Transform choiceContainer;
    [SerializeField] private GameObject choiceOverlay; // 선택지가 떠 있는 동안 화면을 어둡게 덮음
    [SerializeField] private GameObject choicePlaceholder; // 선택지가 떠 있을 때만 보이는 입력창 안내 문구
    [SerializeField] private int choiceSpace = 150; // 마지막 말풍선이 선택지에 가려지지 않게 비워둘 높이

    [System.Serializable]
    public class CharacterPortrait
    {
        public string speakerId; // ChatItem.speakerId와 매칭 (예: "A", "B", "C")
        public Sprite portrait;
    }

    [Header("캐릭터 데이터 (비워두면 Resources/Chat/ChatCharacters를 찾음)")]
    [SerializeField] private ChatCharacterDatabase characterDatabase;

    [Header("캐릭터 초상화 (왼쪽)")]
    [SerializeField] private Image portraitImage;
    [SerializeField] private List<CharacterPortrait> characterPortraits;

    [Header("그룹 일러스트 (실루엣 -> 본모습, 선택)")]
    [SerializeField] private GroupIllustrationView groupIllustration;

    private Coroutine playRoutine;
    private ChatItem previousMessageItem; // 연속 메시지(꼬리 없음) 판단용

    void Awake()
    {
        if (characterDatabase == null)
            characterDatabase = Resources.Load<ChatCharacterDatabase>("Chat/ChatCharacters");
    }

    public void PlayChat(ChatScript script, Action onComplete = null)
    {
        StopChat();

        previousMessageItem = null;
        playRoutine = StartCoroutine(PlayChatRoutine(script, onComplete));
    }

    public void StopChat()
    {
        if (playRoutine != null)
        {
            StopCoroutine(playRoutine);
            playRoutine = null;
        }

        CloseChoices();
    }

    private IEnumerator PlayChatRoutine(ChatScript script, Action onComplete)
    {
        string blockId = script.startId;

        while (!string.IsNullOrEmpty(blockId))
        {
            if (!script.blocks.TryGetValue(blockId, out ChatBlock block))
            {
                Debug.LogError($"[ChatManager] \"{blockId}\" 묶음이 없어 대화를 멈춤");
                break;
            }

            string nextId = block.nextId;

            foreach (var item in block.items)
            {
                if (item.itemType == ChatItemType.Choice)
                {
                    ChatChoice selected = null;
                    yield return WaitForChoice(item.choices, choice => selected = choice);

                    // 고른 문장은 내 말풍선으로 전송
                    yield return PlayItem(new ChatItem { speaker = ChatSpeaker.Player, text = selected.text });
                    nextId = selected.nextId;
                    break;
                }

                if (item.itemType == ChatItemType.Alarm)
                {
                    Debug.LogWarning("[ChatManager] 알림창은 아직 없어서 바로 다음 묶음으로 넘어감");
                    nextId = item.nextId;
                    break;
                }

                yield return PlayItem(item);
            }

            blockId = nextId;
            yield return null;
        }

        playRoutine = null;
        onComplete?.Invoke();
    }

    private IEnumerator PlayItem(ChatItem item)
    {
        ChatBubbleView lastBubble = null; // 프사 정렬용

        switch (item.itemType)
        {
            case ChatItemType.DateDivider:
                if (dateDividerPrefab == null)
                {
                    Debug.LogWarning("[ChatManager] 날짜 구분자 프리팹이 연결되지 않아 건너뜀");
                    yield break;
                }
                var divider = Instantiate(dateDividerPrefab, contentParent);
                divider.SetDate(item.dateLabel);
                previousMessageItem = null; // 날짜 구분자 다음엔 항상 꼬리 있는 말풍선부터 새로 시작
                break;

            case ChatItemType.Invite:
                var invite = Instantiate(inviteNotificationPrefab, contentParent);
                invite.gameObject.SetActive(true); // 원본 프리팹이 꺼져있어도 복제본은 항상 켜지도록
                invite.SetText(item.text);
                previousMessageItem = null;
                break;

            default: // Message
                bool isConsecutive = IsConsecutive(item);
                ChatBubbleView prefab = GetBubblePrefab(item, isConsecutive);
                if (prefab == null)
                {
                    Debug.LogWarning("[ChatManager] 해당 종류의 말풍선 프리팹이 연결되지 않아 건너뜀");
                    yield break;
                }
                var bubble = Instantiate(prefab, contentParent);
                lastBubble = bubble;

                if (item.contentType == BubbleContentType.Attachment)
                    bubble.SetAttachment(item.attachmentImage);
                else
                    bubble.SetText(item.text);

                // 상대방이고, 연속 메시지가 아닐 때(꼬리 있는 첫 말풍선)만 프로필 사진 + 이름 표시
                if (item.speaker == ChatSpeaker.Other && !isConsecutive)
                {
                    bubble.SetProfile(FindPortrait(item.speakerId));
                    bubble.SetName(GetDisplayName(item.speakerId));
                }

                UpdatePortrait(item);
                previousMessageItem = item;
                break;
        }

        // 말풍선이 레이아웃에 맞춰지는 동안 말풍선을 투명하게 해둠
        GameObject entry = contentParent.GetChild(contentParent.childCount - 1).gameObject;
        if (!entry.TryGetComponent(out CanvasGroup group))
            group = entry.AddComponent<CanvasGroup>();
        group.alpha = 0f;

        yield return null; // 레이아웃 갱신 한 프레임 대기
        RefreshLayout(); // 말풍선 배경이 줄바꿈된 텍스트 크기에 안 맞는 문제 방지
        lastBubble?.AlignProfileToBackground();
        ScrollToBottom();
        group.alpha = 1f;

        yield return new WaitForSeconds(item.delayAfter);
    }

    private IEnumerator WaitForChoice(List<ChatChoice> choices, Action<ChatChoice> onSelected)
    {
        if (choiceButtonPrefab == null || choiceContainer == null || choiceOverlay == null)
        {
            Debug.LogError("[ChatManager] 선택지 UI가 연결되지 않아 첫 번째 선택지로 진행");
            onSelected(choices[0]);
            yield break;
        }

        ChatChoice selected = null;

        foreach (var choice in choices)
        {
            var button = Instantiate(choiceButtonPrefab, choiceContainer);
            var captured = choice;
            button.Setup(captured.text, () =>
            {
                if (selected == null) selected = captured; // 중복 클릭 방지
            });
        }

        choiceOverlay.SetActive(true);
        if (choicePlaceholder != null) choicePlaceholder.SetActive(true);
        SetBottomSpace(choiceSpace);

        yield return new WaitUntil(() => selected != null);

        CloseChoices();
        onSelected(selected);
    }

    private void CloseChoices()
    {
        if (choiceOverlay == null || !choiceOverlay.activeSelf)
            return;

        foreach (Transform child in choiceContainer)
            Destroy(child.gameObject);

        choiceOverlay.SetActive(false);
        if (choicePlaceholder != null) choicePlaceholder.SetActive(false);
        SetBottomSpace(0);
    }

    private void SetBottomSpace(int height)
    {
        var layout = contentParent.GetComponent<VerticalLayoutGroup>();
        if (layout == null) return;

        layout.padding.bottom = height;
        RefreshLayout();
        ScrollToBottom();
    }

    private void RefreshLayout()
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(contentParent);
    }

    private bool IsConsecutive(ChatItem item)
    {
        return previousMessageItem != null
            && previousMessageItem.speaker == item.speaker
            && previousMessageItem.speakerId == item.speakerId
            && previousMessageItem.contentType == BubbleContentType.Text
            && item.contentType == BubbleContentType.Text;
    }

    private ChatBubbleView GetBubblePrefab(ChatItem item, bool isConsecutive)
    {
        if (item.contentType == BubbleContentType.Attachment)
            return item.speaker == ChatSpeaker.Player ? playerAttachmentBubble : otherAttachmentBubble;

        if (item.speaker == ChatSpeaker.Player)
            return isConsecutive ? playerTextNoTailBubble : playerTextTailBubble;
        else
            return isConsecutive ? otherTextNoTailBubble : otherTextTailBubble;
    }

    private string GetDisplayName(string speakerId)
    {
        var character = characterDatabase != null ? characterDatabase.Find(speakerId) : null;
        return character != null && !string.IsNullOrEmpty(character.displayName) ? character.displayName : speakerId;
    }

    private Sprite FindPortrait(string speakerId)
    {
        var character = characterDatabase != null ? characterDatabase.Find(speakerId) : null;
        if (character != null && character.portrait != null)
            return character.portrait;

        var match = characterPortraits.Find(p => p.speakerId == speakerId);
        return match?.portrait;
    }

    private void UpdatePortrait(ChatItem item)
    {
        // 플레이어가 말할 땐 직전 상대방 초상화를 그대로 유지
        if (item.speaker != ChatSpeaker.Other) return;

        if (portraitImage != null)
        {
            var sprite = FindPortrait(item.speakerId);
            if (sprite != null)
                portraitImage.sprite = sprite;
        }

        if (groupIllustration != null)
            groupIllustration.Reveal(item.speakerId); // Day1 그룹 일러스트에 쓰는 경우 실루엣 자동 리빌
    }

    private void ScrollToBottom()
    {
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }
}
