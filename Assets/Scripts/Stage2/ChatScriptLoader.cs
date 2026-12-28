using System;
using System.Collections.Generic;
using UnityEngine;

// JSON 대화 파일 -> ChatManager가 재생하는 ChatScript
//
// { "start": "a_1", "blocks": [
//     { "id": "a_1", "items": [
//         { "type": "message", "speaker": "A", "text": "안녕!" },
//         { "type": "choice", "options": [ { "text": "안녕!", "next": "a_2" } ] }
//     ] },
//     { "id": "a_2", "items": [ ... ], "next": "a_3" }
// ] }
//
// 분기가 없으면 { "items": [ ... ] }만 써도 됨
// type 생략 시 message, delay 생략 시 2초, {player}는 플레이어 닉네임으로 바뀜
public static class ChatScriptLoader
{
    private const string SingleBlockId = "main";

    [Serializable]
    private class ScriptData
    {
        public string start;
        public List<BlockData> blocks;
        public List<Line> items;
    }

    [Serializable]
    private class BlockData
    {
        public string id;
        public List<Line> items;
        public string next;
    }

    [Serializable]
    private class Line
    {
        public string type;
        public string speaker;
        public string text;
        public float delay;
        public string next;
        public List<Option> options;
    }

    [Serializable]
    private class Option
    {
        public string text;
        public string next;
        public int love;
        public string loveTarget;
        public int progress;
        public int contribution;
    }

    public static ChatScript Load(TextAsset json, string playerName)
    {
        var script = new ChatScript();

        if (json == null)
        {
            Debug.LogError("[ChatScriptLoader] 대화 JSON 파일이 없습니다.");
            return script;
        }

        var data = JsonUtility.FromJson<ScriptData>(json.text);

        if (data != null && data.blocks != null && data.blocks.Count > 0)
        {
            foreach (var block in data.blocks)
            {
                if (string.IsNullOrEmpty(block.id) || script.blocks.ContainsKey(block.id))
                {
                    Debug.LogError($"[ChatScriptLoader] {json.name}: id가 없거나 겹치는 묶음: \"{block.id}\"");
                    continue;
                }

                script.blocks.Add(block.id, CreateBlock(json.name, block.id, block.items, block.next, playerName));
            }

            script.startId = string.IsNullOrEmpty(data.start) ? data.blocks[0].id : data.start;
        }
        else if (data != null && data.items != null && data.items.Count > 0)
        {
            script.blocks.Add(SingleBlockId, CreateBlock(json.name, SingleBlockId, data.items, null, playerName));
            script.startId = SingleBlockId;
        }
        else
        {
            Debug.LogError($"[ChatScriptLoader] {json.name}: \"blocks\"나 \"items\" 배열이 없습니다.");
            return script;
        }

        CheckLinks(json.name, script);
        return script;
    }

    private static ChatBlock CreateBlock(string fileName, string id, List<Line> lines, string next, string playerName)
    {
        var block = new ChatBlock { id = id, nextId = next };

        if (lines == null)
            return block;

        foreach (var line in lines)
        {
            ChatItem item = CreateItem(fileName, line, playerName);
            if (item != null)
                block.items.Add(item);
        }

        return block;
    }

    private static ChatItem CreateItem(string fileName, Line line, string playerName)
    {
        var item = new ChatItem { text = Fill(line.text, playerName) };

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

            case "alarm":
                item.itemType = ChatItemType.Alarm;
                item.nextId = line.next;
                break;

            case "choice":
                if (line.options == null || line.options.Count == 0)
                {
                    Debug.LogWarning($"[ChatScriptLoader] {fileName}: options가 없는 선택지를 건너뜀");
                    return null;
                }

                item.itemType = ChatItemType.Choice;
                item.choices = new List<ChatChoice>();
                foreach (var option in line.options)
                {
                    item.choices.Add(new ChatChoice
                    {
                        text = Fill(option.text, playerName),
                        nextId = option.next,
                        love = option.love,
                        loveTarget = option.loveTarget,
                        progress = option.progress,
                        contribution = option.contribution
                    });
                }
                break;

            case "message":
                if (string.IsNullOrEmpty(line.speaker))
                {
                    Debug.LogWarning($"[ChatScriptLoader] {fileName}: speaker가 없는 메시지를 건너뜀: {line.text}");
                    return null;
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
                Debug.LogWarning($"[ChatScriptLoader] {fileName}: 알 수 없는 type \"{line.type}\"");
                return null;
        }

        return item;
    }

    private static string Fill(string text, string playerName)
    {
        return (text ?? string.Empty).Replace("{player}", playerName);
    }

    // 없는 묶음을 가리키는 next는 재생 전에 알려줌
    private static void CheckLinks(string fileName, ChatScript script)
    {
        void Check(string id)
        {
            if (!string.IsNullOrEmpty(id) && !script.blocks.ContainsKey(id))
                Debug.LogError($"[ChatScriptLoader] {fileName}: \"{id}\" 묶음이 없습니다.");
        }

        Check(script.startId);

        foreach (var block in script.blocks.Values)
        {
            Check(block.nextId);

            foreach (var item in block.items)
            {
                Check(item.nextId);

                if (item.choices != null)
                    foreach (var choice in item.choices)
                        Check(choice.nextId);
            }
        }
    }
}
