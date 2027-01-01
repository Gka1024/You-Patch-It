using System.Collections.Generic;
using UnityEngine;

public class PrologueManager : MonoBehaviour
{
    public static PrologueManager Instance;

    public PrologueState currentState;

    [SerializeField] private PrologueUI UI;
    [SerializeField] private Dictionary<PrologueState, List<PrologueData>> prologueData;
    [SerializeField] private int prologueIndex;
    [SerializeField] private List<PrologueData> tutorialData;
    [SerializeField] private GameObject Arrow;
    [SerializeField] private GameObject tutorialPanel;

    [SerializeField] private MailData recruitMail;
    [SerializeField] private MailData successMail;

    private static readonly Vector2 COMMUNITY_POS = new(-275f, 110);

    void Awake()
    {
        Instance = this;
    }

    public void StartPrologue()
    {
        prologueIndex = 0;
        currentState = PrologueState.Dialogue;
        ShowPrologue(prologueIndex);
        WindowManager.Instance.OnWindowOpen += OnWriting;
    }

    public void NextPrologue()
    {
        if (prologueData.TryGetValue(currentState, out var data))
        {
            prologueIndex++;
            if (prologueIndex < data.Count)
            {
                ShowPrologue(prologueIndex);
            }
            else
            {
                prologueIndex = 0;
                currentState++;
                PreparePrologue(currentState);
            }
        }
    }

    public void ShowPrologue(int index)
    {
        if (prologueData.TryGetValue(currentState, out var data))
        {
            UI.gameObject.SetActive(true);
            UI.Initialize(data[index]);
        }
    }

    private void OnWriting()
    {
        currentState = PrologueState.WritingPost;
        PreparePrologue(PrologueState.WritingPost);
        WindowManager.Instance.OnWindowOpen -= OnWriting;
    }

    public void OnEmail()
    {
        currentState = PrologueState.Email;
        PreparePrologue(PrologueState.Email);
    }

    public void OnHire()
    {
        currentState = PrologueState.Hire;
        PreparePrologue(PrologueState.Hire);
        
    }

    private void PreparePrologue(PrologueState state)
    {
        switch (state)
        {
            case PrologueState.Dialogue:
                break;

            case PrologueState.Community:
                UI.gameObject.SetActive(false);
                ShowArrow(COMMUNITY_POS);
                WindowManager.Instance.RestrictOpen(AppType.Community);
                //WindowManager.Instance.OpenApplication(AppType.Community); // 화살표로 변경
                break;

            case PrologueState.WritingPost:
                RemoveArrow();
                break;

            case PrologueState.Email:
                MailManager.Instance.SendMail(recruitMail);
                break;

            case PrologueState.Hire:
                ShowPrologue(0);
                break;

            case PrologueState.Tutorial:
                UI.gameObject.SetActive(false);
                MailManager.Instance.SendMail(successMail);
                //UIManager.Instance.mailUI.OnDescriptionClick += OpenTutorial;
                break;
        }
    }

    private void ShowArrow(Vector2 pos)
    {
        Arrow.SetActive(true);
        Arrow.GetComponent<RectTransform>().anchoredPosition = pos;
    }

    private void RemoveArrow()
    {
        Arrow.SetActive(false);
    }

    public void OpenTutorial()
    {
        tutorialPanel.SetActive(true);
    }

    public void SendMail()
    {
        MailManager.Instance.SendMail(successMail);
    }

}

public enum PrologueState
{
    Dialogue,
    Community,
    WritingPost,
    Email,
    Hire,
    Tutorial
}