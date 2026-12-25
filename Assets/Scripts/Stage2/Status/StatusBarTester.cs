using UnityEngine;

public class StatusBarTester : MonoBehaviour
{
    [SerializeField] private LoveBarController loveBarController;

    [Header("테스트 값")]
    [SerializeField] private float changeStep = 0.1f;

    private CharacterType currentCharacter = CharacterType.A;

    private void Start()
    {
        loveBarController.ShowCharacter(currentCharacter);
    }

    private void Update()
    {
        float step = Input.GetKey(KeyCode.LeftShift) ? -changeStep : changeStep;

        // 1 / 2 / 3: 화면에 보이는 캐릭터 교체 (A / B / C)
        if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchCharacter(CharacterType.A);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchCharacter(CharacterType.B);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SwitchCharacter(CharacterType.C);

        // Q: 현재 캐릭터의 호감도(Love) 변경
        if (Input.GetKeyDown(KeyCode.Q)) StatManager.Instance.ChangeLove(currentCharacter, step);

        // W: 진행도 변경 / E: 기여도 변경
        if (Input.GetKeyDown(KeyCode.W)) StatManager.Instance.ChangeStat(StatType.Progress, step);
        if (Input.GetKeyDown(KeyCode.E)) StatManager.Instance.ChangeStat(StatType.Contribution, step);

        // R: 전체 초기화
        if (Input.GetKeyDown(KeyCode.R)) StatManager.Instance.ResetStats();
    }

    private void SwitchCharacter(CharacterType character)
    {
        currentCharacter = character;
        loveBarController.ShowCharacter(character);
    }
}