using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MailManager : MonoBehaviour
{
    public static MailManager Instance;

    private List<MailData> mails = new();

    [SerializeField] private MailUI mailUI;
    [SerializeField] private MailIconUI mailIcon;
    [SerializeField] private Animator mailAlertAnimator;
    private bool isMailAlertOpen;

    private static readonly int OpenHash = Animator.StringToHash("MailOpen");
    private static readonly int CloseHash = Animator.StringToHash("MailClose");

    private const int MAIL_SFX = 4;

    private int nextMailId;

    void Awake()
    {
        nextMailId = 0;
        Instance = this;
    }

    public void SendMail(MailData mailData)
    {
        if (mailData == null)
            return;

        mailData.mailId = nextMailId++;

        mails.Add(mailData);
        mailUI.AddMail(mailData);
        mailData.isRead = false;

        UpdateMailRedAlert();
        AudioManager.Instance.PlaySFX(MAIL_SFX);
        OpenMailAlert();
    }

    public void SendTempMail()
    {
        MailData data = new MailData
        {
            mailType = MailType.Dummy,
            sender = "발송인입니다",
            title = "메일 제목입니다",
            description = "로렘 입숨 돌롤 싯 아멧"
        };

        SendMail(data);
    }

    public void UpdateMailRedAlert()
    {
        bool hasUnreadMail = mails.Exists(mail => !mail.isRead);

        mailIcon.SetAlert(hasUnreadMail);
    }

    public void OpenMailAlert()
    {
        if (SettingsManager.Instance.Settings.ui.showMailAlarm)
        {
            StartCoroutine(AlertOpenCoroutine());
        }
    }

    private IEnumerator AlertOpenCoroutine()
    {
        isMailAlertOpen = true;
        mailAlertAnimator.SetTrigger(OpenHash);

        yield return new WaitForSeconds(5f);

        if (isMailAlertOpen)
        {
            isMailAlertOpen = false;
            mailAlertAnimator.SetTrigger(CloseHash);
        }

        yield return null;
    }

    public void CloseAlertInstantly()
    {
        if (isMailAlertOpen)
        {
            isMailAlertOpen = false;
            mailAlertAnimator.SetTrigger(CloseHash);
        }
    }

    public void OpenMailWindow()
    {
        UIManager.Instance.OnClickMailAlert();
        CloseAlertInstantly();
    }

}

public enum MailType
{
    Dummy,
    Recruit,
    SeasonReport,
    DeveloperNotice,
    CommunityReaction,
    BalanceWarning,
}

