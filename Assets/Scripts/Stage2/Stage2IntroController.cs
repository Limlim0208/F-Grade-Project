using UnityEngine;

// Stage2 Day1 인트로 데모용 컨트롤러
// 초대 알림 -> 자기소개 -> 개발중 팝업 -> StartScene 이동 (선택지는 시간 관계상 생략)
public class Stage2IntroController : MonoBehaviour
{
    [SerializeField] private ChatManager chatManager;
    [SerializeField] private DateDividerView dayBadge; // 화면에 고정으로 떠있는 "DAY 1" 배지 (채팅 스크롤과 무관)
    [SerializeField] private TextAsset script; // Day1 대화 JSON (비워두면 Resources/Chat/stage2_day1)

    void Start()
    {
        BGMManager.GetInstance().PlayBGM("stage2");

        if (dayBadge != null)
        {
            dayBadge.SetDate("DAY 1");
            dayBadge.SetDeadline(6);
        }

        var json = script != null ? script : Resources.Load<TextAsset>("Chat/stage2_day1");
        string playerName = PlayerDataManager.GetInstance().PlayerName;
        chatManager.PlayChat(ChatScriptLoader.Load(json, playerName), ShowDevPopup);
    }

    private void ShowDevPopup()
    {
        var info = new PopupInfo.Builder()
            .SetTitle("")
            .SetContent("앗 아직 개발중입니다 ㅎㅎ;;")
            .SetButtons(Enums.PopupButtonType.Confirm)
            .SetListener((type) =>
            {
                if (type == Enums.PopupButtonType.Confirm)
                {
                    PopupManager.Instance.CloseCurrentActivePopup();
                    SceneChanger.GetInstance().LoadScene("StartScene");
                }
            })
            .Build();

        PopupManager.Instance.ShowPopup(info);
    }
}
