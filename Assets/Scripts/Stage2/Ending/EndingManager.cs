using UnityEngine;

public class EndingManager : MonoBehaviour
{
    public static EndingManager Instance { get; private set; }

    [SerializeField] private EndingPanel endingPanel;
    [SerializeField] private EndingPanel timeoutPanel;
    [SerializeField] private GameObject timeoutSubmitPanel;
    [SerializeField] private EndingData[] endings;

    public bool IsEndingShown { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void ShowEnding(EndingType type, bool useSubmitStep = true)
    {
        if (IsEndingShown)
        {
            return;
        }

        EndingData data = FindEnding(type);
        if (data == null)
        {
            Debug.LogWarning($"[EndingManager] {type} 엔딩 데이터가 없습니다.");
            return;
        }

        IsEndingShown = true;

        if (type == EndingType.Timeout)
        {
            if (useSubmitStep)
            {
                // 제출 버튼을 누르면 TimeoutEndingController가 BAD END를 연다
                timeoutSubmitPanel.SetActive(true);
            }
            else
            {
                timeoutPanel.Show(data);
            }
        }
        else
        {
            endingPanel.Show(data);
        }
    }

    // 열려 있는 엔딩을 모두 닫고 다시 열 수 있는 상태로 되돌림 (테스트, 재시작용)
    public void ResetEnding()
    {
        endingPanel.gameObject.SetActive(false);
        timeoutPanel.gameObject.SetActive(false);
        timeoutSubmitPanel.SetActive(false);
        IsEndingShown = false;
    }

    private EndingData FindEnding(EndingType type)
    {
        foreach (EndingData data in endings)
        {
            if (data.endingType == type)
            {
                return data;
            }
        }
        return null;
    }
}