using UnityEngine;

[RequireComponent(typeof(StatusBar))]
public class LoveBarController : MonoBehaviour
{
    [Header("캐릭터별 라벨")]
    [SerializeField] private string labelA = "A의 호감도";
    [SerializeField] private string labelB = "B의 호감도";
    [SerializeField] private string labelC = "C의 호감도";

    private StatusBar statusBar;
    private CharacterType currentCharacter;
    private bool hasCharacter = false;

    private void Awake()
    {
        statusBar = GetComponent<StatusBar>();
    }

    private void OnEnable()
    {
        if (StatManager.Instance == null)
        {
            Debug.LogWarning("[LoveBarController] StatManager가 씬에 없습니다.");
            return;
        }

        StatManager.Instance.OnLoveChanged += HandleLoveChanged;

        if (hasCharacter)
            ShowCharacter(currentCharacter, false);
    }

    private void OnDisable()
    {
        if (StatManager.Instance != null)
            StatManager.Instance.OnLoveChanged -= HandleLoveChanged;
    }

    // 화면에 나오는 캐릭터가 바뀔 때 시나리오/대화 쪽에서 호출
    public void ShowCharacter(CharacterType character)
    {
        ShowCharacter(character, true);
    }

    private void ShowCharacter(CharacterType character, bool isAnimated)
    {
        currentCharacter = character;
        hasCharacter = true;

        statusBar.SetLabel(GetLabel(character));

        float value = StatManager.Instance != null ? StatManager.Instance.GetLove(character) : 0f;

        if (isAnimated)
            statusBar.SetValueAnimated(value);
        else
            statusBar.SetValue(value);
    }

    private void HandleLoveChanged(CharacterType character, float newValue, float delta)
    {
        // 지금 화면에 나온 캐릭터의 변화만 반영
        if (!hasCharacter || character != currentCharacter)
            return;

        statusBar.SetValueAnimated(newValue);
    }

    private string GetLabel(CharacterType character)
    {
        switch (character)
        {
            case CharacterType.A: return labelA;
            case CharacterType.B: return labelB;
            case CharacterType.C: return labelC;
            default: return string.Empty;
        }
    }
}