using UnityEngine;

public class EndingTester : MonoBehaviour
{
    private void Update()
    {
        // 1~5번: Clear, Burnout, LoveA, LoveB, Timeout 순서 (enum 선언 순서와 같아야 함)
        for (int index = 0; index < 5; index++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + index))
            {
                EndingManager.Instance.ResetEnding();
                EndingManager.Instance.ShowEnding((EndingType)index);
            }
        }

        // 6번: 제출 창 없이 BAD END만 바로 보기
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            EndingManager.Instance.ResetEnding();
            EndingManager.Instance.ShowEnding(EndingType.Timeout, false);
        }
    }
}