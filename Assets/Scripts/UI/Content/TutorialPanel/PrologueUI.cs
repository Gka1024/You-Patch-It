using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PrologueUI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private PrologueManager prologueManager;

    [SerializeField] private Image prologueImage;
    [SerializeField] private TMP_Text prologueText;

    [SerializeField] private string description;

    private const float TYPING_DELAY = 0.03f;

    private Coroutine typingCoroutine;
    private bool isPrinting;

    public void Initialize(PrologueData data)
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        prologueImage.sprite = data.background;
        description = data.description;

        isPrinting = true;
        typingCoroutine = StartCoroutine(TypeText(description));
    }

    private IEnumerator TypeText(string text)
    {
        prologueText.text = "";

        foreach (char character in text)
        {
            prologueText.text += character;
            yield return new WaitForSeconds(TYPING_DELAY);
        }

        isPrinting = false;
        typingCoroutine = null;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isPrinting)
        {
            FinishType();
        }
        else
        {
            prologueManager.NextPrologue();
        }
    }

    private void FinishType()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        isPrinting = false;
        prologueText.text = description;
    }
}