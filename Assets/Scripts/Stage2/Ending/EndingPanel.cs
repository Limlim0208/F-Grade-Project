using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndingPanel : MonoBehaviour
{
    [Header("창")]
    [SerializeField] private Image windowBackground;
    [SerializeField] private Image minimizeIcon;
    [SerializeField] private Image maximizeIcon;
    [SerializeField] private Image closeIcon;
    [SerializeField] private TMP_Text windowTitleText;

    [Header("내용")]
    [SerializeField] private Image illustrationImage;
    [SerializeField] private GameObject messageBox;
    [SerializeField] private TMP_Text messageText;

    [Header("버튼")]
    [SerializeField] private Button titleButton;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button resultButton;

    // 최종 결과 화면 연결은 나중에 구독해서 처리
    public event Action OnResultButtonClicked;

    private void Awake()
    {
        titleButton.onClick.AddListener(HandleTitleButtonClicked);
        retryButton.onClick.AddListener(HandleRetryButtonClicked);
        resultButton.onClick.AddListener(HandleResultButtonClicked);
    }

    public void Show(EndingData data)
    {
        // 먼저 켜야 비활성 상태에서도 Awake(버튼 리스너 등록)가 실행된다
        gameObject.SetActive(true);

        if (data.theme != null)
        {
            windowBackground.sprite = data.theme.frameSprite;
            minimizeIcon.sprite = data.theme.minimizeIconSprite;
            maximizeIcon.sprite = data.theme.maximizeIconSprite;
            closeIcon.sprite = data.theme.closeIconSprite;
        }
        else
        {
            Debug.LogWarning($"[EndingPanel] {data.name}에 theme이 지정되지 않았음");
        }

        windowTitleText.text = data.windowTitle.Replace("Player_name", PlayerDataManager.GetInstance().PlayerName);

        illustrationImage.sprite = data.illustration;
        illustrationImage.gameObject.SetActive(data.illustration != null);

        messageText.text = data.message;
        messageBox.SetActive(!string.IsNullOrEmpty(data.message));

        titleButton.gameObject.SetActive(data.showTitleButton);
        retryButton.gameObject.SetActive(data.showRetryButton);
        resultButton.gameObject.SetActive(data.showResultButton);
    }

    private void HandleTitleButtonClicked()
    {
        SceneChanger.GetInstance().LoadScene("StartScene");
    }

    private void HandleRetryButtonClicked()
    {
        GameManager.GetInstance().RestartStage();
    }

    private void HandleResultButtonClicked()
    {
        OnResultButtonClicked?.Invoke();
    }
}