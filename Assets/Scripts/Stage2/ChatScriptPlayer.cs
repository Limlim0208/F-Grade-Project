using System;
using UnityEngine;

// ChatScreen 프리팹에 붙어서 JSON 파일 하나를 재생함
public class ChatScriptPlayer : MonoBehaviour
{
    [SerializeField] private ChatManager chatManager;
    [SerializeField] private TextAsset script; // 재생할 대화 JSON
    [SerializeField] private bool playOnStart; // 다른 컨트롤러가 재생을 관리하면 끔

    void Start()
    {
        if (playOnStart)
            Play();
    }

    public void Play(Action onComplete = null)
    {
        string playerName = PlayerDataManager.GetInstance().PlayerName;
        chatManager.PlayChat(ChatScriptLoader.Load(script, playerName), onComplete);
    }
}
