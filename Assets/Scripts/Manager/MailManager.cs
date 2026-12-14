using System.Collections.Generic;
using UnityEngine;

public class MailManager : MonoBehaviour
{
    public static MailManager Instance;

    private List<MailData> mails = new();

    [SerializeField] private MailUI mailUI;
    [SerializeField] private MailIconUI mailIcon;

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

        UpdateMailAlert();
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

    public void UpdateMailAlert()
    {
        bool hasUnreadMail = mails.Exists(mail => !mail.isRead);

        mailIcon.SetAlert(hasUnreadMail);
    }
}

public enum MailType
{
    Dummy,
    SeasonReport,
    DeveloperNotice,
    CommunityReaction,
    BalanceWarning,
}

[System.Serializable]
public class MailData
{
    public int mailId;
    public MailType mailType;

    public string sender;
    public string title;
    public string description;

    public int relatedSeasonId;

    public bool isRead;
}