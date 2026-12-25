using System;
using System.Collections.Generic;
using UnityEngine;

// 채팅에 나오는 캐릭터의 ID별 이름/프사. 캐릭터 추가, 이름 변경은 코드 수정 없이 이 에셋에서 함
[CreateAssetMenu(menuName = "Chat/Character Database", fileName = "ChatCharacters")]
public class ChatCharacterDatabase : ScriptableObject
{
    [Serializable]
    public class Character
    {
        public string id;          // JSON의 "speaker" 값과 일치해야 함 (예: "A")
        public string displayName; // 말풍선 위에 뜨는 이름
        public Sprite portrait;    // 프사
    }

    public List<Character> characters = new List<Character>();

    public Character Find(string id)
    {
        return characters.Find(c => c.id == id);
    }
}
