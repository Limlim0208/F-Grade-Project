using System;
using System.Collections.Generic;
using UnityEngine;

// JSON 대화 파일 -> ChatManager가 재생하는 List<ChatItem>
//
// { "items": [
//     { "type": "invite",  "text": "{player}님이 A님을 초대했습니다." },
//     { "type": "message", "speaker": "A",      "text": "안녕!" },
//     { "type": "message", "speaker": "player", "text": "안녕!", "delay": 1.0 },
//     { "type": "date",    "text": "DAY 2" }
// ] }
//
// type 생략 시 message, delay 생략 시 2초, {player}는 플레이어 닉네임으로 바뀜
public static class ChatScriptLoader
{
    [Serializable]
    private class ScriptData
    {
        public List<Line> items;
    }

    [Serializable]
    private class Line
    {
        public string type;
        public string speaker;
        public string text;
        public float delay;
    }

    public static List<ChatItem> Load(TextAsset json, string playerName)
    {
        var result = new List<ChatItem>();

        if (json == null)
        {
            Debug.LogError("[ChatScriptLoader] 대화 JSON 파일이 없습니다.");
            return result;
        }

        var data = JsonUtility.FromJson<ScriptData>(json.text);
        if (data == null || data.items == null)
        {
            Debug.LogError($"[ChatScriptLoader] {json.name}: \"items\" 배열이 없습니다.");
            return result;
        }

        foreach (var line in data.items)
        {
            var item = new ChatItem
            {
                text = (line.text ?? string.Empty).Replace("{player}", playerName)
            };

            if (line.delay > 0f)
                item.delayAfter = line.delay;

            switch (string.IsNullOrEmpty(line.type) ? "message" : line.type)
            {
                case "invite":
                    item.itemType = ChatItemType.Invite;
                    break;

                case "date":
                    item.itemType = ChatItemType.DateDivider;
                    item.dateLabel = item.text;
                    break;

                case "message":
                    if (string.IsNullOrEmpty(line.speaker))
                    {
                        Debug.LogWarning($"[ChatScriptLoader] {json.name}: speaker가 없는 메시지를 건너뜀: {line.text}");
                        continue;
                    }

                    if (line.speaker == "player")
                    {
                        item.speaker = ChatSpeaker.Player;
                    }
                    else
                    {
                        item.speaker = ChatSpeaker.Other;
                        item.speakerId = line.speaker;
                    }
                    break;

                default:
                    Debug.LogWarning($"[ChatScriptLoader] {json.name}: 알 수 없는 type \"{line.type}\"");
                    continue;
            }

            result.Add(item);
        }

        return result;
    }
}
