using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]

public class StatManager : MonoBehaviour
{

    public static StatManager Instance { get; private set; }

    // 진행도/기여도: (종류, 새 값 0~1, 변화량)
    public event Action<StatType, float, float> OnStatChanged;

    // 호감도(Love): (캐릭터, 새 값 0~1, 변화량)
    public event Action<CharacterType, float, float> OnLoveChanged;

    [Header("초기값 (0~1)")]
    [SerializeField] private float initialProgress = 0f;
    [SerializeField] private float initialContribution = 0f;
    [SerializeField] private float initialLoveA = 0f;
    [SerializeField] private float initialLoveB = 0f;
    [SerializeField] private float initialLoveC = 0f;

    private readonly Dictionary<StatType, float> statValues = new Dictionary<StatType, float>();
    private readonly Dictionary<CharacterType, float> loveValues = new Dictionary<CharacterType, float>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        ResetStats();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    // ---- 진행도 / 기여도 ----
    public float GetStat(StatType statType)
    {
        return statValues.TryGetValue(statType, out float value) ? value : 0f;
    }

    public void ChangeStat(StatType statType, float delta)
    {
        SetStat(statType, GetStat(statType) + delta);
    }

    public void SetStat(StatType statType, float newValue)
    {
        float previousValue = GetStat(statType);
        float clampedValue = Mathf.Clamp01(newValue);

        statValues[statType] = clampedValue;

        if (!Mathf.Approximately(previousValue, clampedValue))
            OnStatChanged?.Invoke(statType, clampedValue, clampedValue - previousValue);
    }

    // ---- 캐릭터별 호감도(Love) ----
    public float GetLove(CharacterType character)
    {
        return loveValues.TryGetValue(character, out float value) ? value : 0f;
    }

    public void ChangeLove(CharacterType character, float delta)
    {
        SetLove(character, GetLove(character) + delta);
    }

    public void SetLove(CharacterType character, float newValue)
    {
        float previousValue = GetLove(character);
        float clampedValue = Mathf.Clamp01(newValue);

        loveValues[character] = clampedValue;

        if (!Mathf.Approximately(previousValue, clampedValue))
            OnLoveChanged?.Invoke(character, clampedValue, clampedValue - previousValue);
    }

    // ---- 초기화 ----
    public void ResetStats()
    {
        statValues[StatType.Progress] = Mathf.Clamp01(initialProgress);
        statValues[StatType.Contribution] = Mathf.Clamp01(initialContribution);

        loveValues[CharacterType.A] = Mathf.Clamp01(initialLoveA);
        loveValues[CharacterType.B] = Mathf.Clamp01(initialLoveB);
        loveValues[CharacterType.C] = Mathf.Clamp01(initialLoveC);

        foreach (StatType statType in Enum.GetValues(typeof(StatType)))
            OnStatChanged?.Invoke(statType, statValues[statType], 0f);

        foreach (CharacterType character in Enum.GetValues(typeof(CharacterType)))
            OnLoveChanged?.Invoke(character, loveValues[character], 0f);
    }
}