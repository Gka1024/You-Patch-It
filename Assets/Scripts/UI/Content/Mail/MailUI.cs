using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class MailUI : MonoBehaviour
{
    [Header("Mails")]
    [SerializeField] private GameObject mailPreviewObject;
    [SerializeField] private Transform mailPreviewParent;
    [SerializeField] private Dictionary<int, MailPreview> mailPreviewList;

    [Header("Contents")]
    [SerializeField] private TMP_Text mailTitle;
    [SerializeField] private TMP_Text mailSender;
    [SerializeField] private TMP_Text mailDescription;

    public void AddMail(MailData data)
    {
        MailPreview mailTemp = Instantiate(mailPreviewObject, mailPreviewParent).GetComponent<MailPreview>();
        mailTemp.Initialize(this, data);
        mailPreviewList.Add(data.mailId, mailTemp);
    }

    public void DrawMail(MailData data)
    {
        mailTitle.SetText(data.title);
        mailSender.SetText(data.sender);
        mailDescription.SetText(data.description);
        MailManager.Instance.UpdateMailRedAlert();
    }

}