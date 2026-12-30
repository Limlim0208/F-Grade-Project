using UnityEngine;
using UnityEngine.UI;

public class TimeoutEndingController : MonoBehaviour
{
    [SerializeField] private Button submitButton;
    [SerializeField] private EndingPanel badEndPanel;     // 2단계로 쓸 EndingPanel
    [SerializeField] private EndingData badEndData;       // EndingData_Timeout

    private void Awake()
    {
        submitButton.onClick.AddListener(HandleSubmitButtonClicked);
    }

    private void HandleSubmitButtonClicked()
    {
        gameObject.SetActive(false);
        badEndPanel.Show(badEndData);
    }
}