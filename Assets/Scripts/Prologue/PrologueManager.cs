using System.Collections.Generic;
using UnityEngine;

public class PrologueManager : MonoBehaviour
{
    public static PrologueManager Instance;

    public PrologueState state;

    [SerializeField] private PrologueUI UI;

    [SerializeField] private List<PrologueData> prologueData;
    [SerializeField] private int prologueIndex;

    [SerializeField] private List<PrologueData> tutorialData;

    void Awake()
    {
        Instance = this;
    }

    public void StartPrologue()
    {
        prologueIndex = 0;
        ShowPrologue(prologueIndex);
    }

    public void NextPrologue()
    {
        prologueIndex++;
        if (prologueIndex < prologueData.Count)
        {
            ShowPrologue(prologueIndex);
        }
        else
        {
            UI.gameObject.SetActive(false);
        }
    }

    public void ShowPrologue(int index)
    {
        UI.gameObject.SetActive(true);
        UI.Initialize(prologueData[index]);
    }


}

public enum PrologueState
{
    Dialogue,
    Community,
    WritingPost,
    Email,
    Tutorial
}