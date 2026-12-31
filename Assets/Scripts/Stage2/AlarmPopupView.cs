using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// 개인톡 알림창: 위에서 내려와 누를 때까지 떠 있음
public class AlarmPopupView : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private Button button;
    [SerializeField] private float slideDistance = 260f;
    [SerializeField] private float slideDuration = 0.35f;

    private RectTransform rect;
    private Vector2 shownPosition; // 프리팹에 놓인 자리 = 다 내려온 자리

    void Awake()
    {
        rect = (RectTransform)transform;
        shownPosition = rect.anchoredPosition;
    }

    public void Show(Sprite normal, Sprite hover, Action onClick)
    {
        gameObject.SetActive(true);

        image.sprite = normal;
        var state = button.spriteState;
        state.highlightedSprite = hover;
        state.pressedSprite = hover;
        button.spriteState = state;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
            Hide();
            onClick?.Invoke();
        });

        StopAllCoroutines();
        StartCoroutine(SlideDown());
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private IEnumerator SlideDown()
    {
        Vector2 start = shownPosition + Vector2.up * slideDistance;

        for (float time = 0f; time < slideDuration; time += Time.unscaledDeltaTime)
        {
            rect.anchoredPosition = Vector2.Lerp(start, shownPosition, Mathf.SmoothStep(0f, 1f, time / slideDuration));
            yield return null;
        }

        rect.anchoredPosition = shownPosition;
    }
}
