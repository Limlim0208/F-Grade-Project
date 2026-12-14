using UnityEngine;

[RequireComponent(typeof(StatusBar))]
public class StatusBarBinder : MonoBehaviour
{
    [SerializeField] private StatType statType;

    private StatusBar statusBar;

    private void Awake()
    {
        statusBar = GetComponent<StatusBar>();
    }

    private void OnEnable()
    {
        if (StatManager.Instance == null)
        {
            Debug.LogWarning("[StatusBarBinder] StatManager가 씬에 없습니다.");
            return;
        }

        StatManager.Instance.OnStatChanged += HandleStatChanged;

        // 켜질 때 현재 값을 즉시 반영 (놓친 변화 보정)
        statusBar.SetValue(StatManager.Instance.GetStat(statType));
    }

    private void OnDisable()
    {
        if (StatManager.Instance != null)
            StatManager.Instance.OnStatChanged -= HandleStatChanged;
    }

    private void HandleStatChanged(StatType changedType, float newValue, float delta)
    {
        if (changedType != statType)
            return;

        statusBar.SetValueAnimated(newValue);
    }
}