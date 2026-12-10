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

        UpdateMailAlert();
    }

    private void UpdateMailAlert()
    {
        bool hasUnreadMail = mails.Exists(mail => !mail.isRead);

        mailIcon.SetAlert(hasUnreadMail);
    }
}

public enum MailType
{
    SeasonReport,
    DeveloperNotice,
    CommunityReaction,
    BalanceWarning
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