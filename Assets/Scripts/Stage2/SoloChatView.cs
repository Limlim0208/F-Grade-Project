using UnityEngine;
using UnityEngine.UI;

// 개인톡 왼쪽 화면: 배경 + 상대 1명
public class SoloChatView : MonoBehaviour
{
    [SerializeField] private Image background;
    [SerializeField] private Image character;

    // 그림이 없으면(null) 직전 그림을 유지
    public void Show(Sprite backgroundSprite, Sprite characterSprite)
    {
        if (backgroundSprite != null) background.sprite = backgroundSprite;
        if (characterSprite != null) character.sprite = characterSprite;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
