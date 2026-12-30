using UnityEngine;

public class EndingTester : MonoBehaviour
{
    [SerializeField] private EndingPanel endingPanel;
    [SerializeField] private EndingPanel timeoutPanel;
    [SerializeField] private GameObject timeoutSubmitPanel;
    [SerializeField] private EndingData[] endings;

    private void Update()
    {
        // 1~5번: 엔딩 순서대로 확인 (Timeout은 제출 창부터 시작)
        for (int index = 0; index < endings.Length; index++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + index))
            {
                ShowEnding(endings[index], true);
            }
        }

        // 6번: 제출 창 없이 BAD END 화면만 바로 보기
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            EndingData timeoutData = FindEnding(EndingType.Timeout);
            if (timeoutData != null)
            {
                ShowEnding(timeoutData, false);
            }
        }
    }

    private void ShowEnding(EndingData data, bool useSubmitStep)
    {
        // 열려 있던 패널이 겹치지 않게 모두 먼저 닫음
        endingPanel.gameObject.SetActive(false);
        timeoutPanel.gameObject.SetActive(false);
        timeoutSubmitPanel.SetActive(false);

        if (data.endingType == EndingType.Timeout)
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