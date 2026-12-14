using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MailPreview : MonoBehaviour
{
    [SerializeField] private MailUI mailUI;
    [SerializeField] private MailData mailData;
    public MailData Data => mailData;
    [SerializeField] private Button button;

    [SerializeField] private TMP_Text mailPreviewTitle;
    [SerializeField] private TMP_Text mailPreviewSender;

    public void Initialize(MailUI mailUI, MailData data)
    {
        this.mailUI = mailUI;
        this.mailData = data;
        mailPreviewTitle.SetText(data.title);
        mailPreviewSender.SetText(data.sender);
    }

    void Awake()
    {
        button.onClick.AddListener(DrawMail);
    }

    private void DrawMail()
    {
        mailData.isRead = true;
        mailUI.DrawMail(mailData);
    }
}
