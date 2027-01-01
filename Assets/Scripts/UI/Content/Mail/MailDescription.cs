using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class MailDescription : MonoBehaviour, IPointerClickHandler
{
    public MailUI mailUI;

    private TMP_Text tmpText;
    private Canvas canvas;
    private Camera uiCamera;

    private void Awake()
    {
        tmpText = GetComponent<TMP_Text>();
        canvas = GetComponentInParent<Canvas>();

        if (canvas != null)
        {
            uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : canvas.worldCamera;
        }
        else
        {
            uiCamera = Camera.main;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        int linkIndex = TMP_TextUtilities.FindIntersectingLink(
            tmpText,
            eventData.position,
            uiCamera
        );

        if (linkIndex != -1)
        {
            TMP_LinkInfo linkInfo = tmpText.textInfo.linkInfo[linkIndex];

            mailUI.OnLinkClicked(linkInfo.GetLinkID(), linkInfo.GetLinkText());

            return;
        }

        mailUI.OnDescriptionClicked();
    }
}