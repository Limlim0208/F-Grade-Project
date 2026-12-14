using UnityEngine;

public class StatusBarTester : MonoBehaviour
{
    [SerializeField] private StatusBar affectionBar;
    [SerializeField] private StatusBar progressBar;
    [SerializeField] private StatusBar contributionBar;

    private void Start()
    {
        affectionBar.SetLabel("A의 호감도");
        progressBar.SetLabel("과제 진행도");
        contributionBar.SetLabel("나의 기여도");

        SetAllValues(0f);
    }

    private void Update()
    {
        // 숫자 0~4: 3개 바를 동시에 같은 값으로
        if (Input.GetKeyDown(KeyCode.Alpha0)) SetAllValues(0f);
        if (Input.GetKeyDown(KeyCode.Alpha1)) SetAllValues(0.2f);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SetAllValues(0.5f);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SetAllValues(0.7f);
        if (Input.GetKeyDown(KeyCode.Alpha4)) SetAllValues(1f);

        // Q / W / E: 각 바를 개별로 +0.1 (Shift를 누르면 -0.1)
        if (Input.GetKeyDown(KeyCode.Q)) AdjustBar(affectionBar, ref affectionValue);
        if (Input.GetKeyDown(KeyCode.W)) AdjustBar(progressBar, ref progressValue);
        if (Input.GetKeyDown(KeyCode.E)) AdjustBar(contributionBar, ref contributionValue);

        // R: 3개 바를 각각 다른 랜덤 값으로
        if (Input.GetKeyDown(KeyCode.R))
        {
            affectionValue = Random.value;
            progressValue = Random.value;
            contributionValue = Random.value;
            ApplyCurrentValues();
        }
    }

    private float affectionValue;
    private float progressValue;
    private float contributionValue;

    private void SetAllValues(float value)
    {
        affectionValue = value;
        progressValue = value;
        contributionValue = value;

        ApplyCurrentValues();
 
    }

    private void AdjustBar(StatusBar bar, ref float value)
    {
        float step = Input.GetKey(KeyCode.LeftShift) ? -0.1f : 0.1f;
        value = Mathf.Clamp01(value + step);
        bar.SetValueAnimated(value);
    }

    private void ApplyCurrentValues()
    {
        affectionBar.SetValueAnimated(affectionValue);
        progressBar.SetValueAnimated(progressValue);
        contributionBar.SetValueAnimated(contributionValue);
    }
}