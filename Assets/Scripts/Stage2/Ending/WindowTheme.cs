using UnityEngine;

[CreateAssetMenu(fileName = "WindowTheme_", menuName = "Game/Window Theme")]
public class WindowTheme : ScriptableObject
{
    public Sprite frameSprite;           // 창 틀(제목줄 포함, 아이콘 제외)
    public Sprite minimizeIconSprite;    // _ 버튼
    public Sprite maximizeIconSprite;    // □ 버튼
    public Sprite closeIconSprite;       // ✕ 버튼
}