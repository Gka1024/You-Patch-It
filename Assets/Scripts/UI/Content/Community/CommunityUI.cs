using UnityEngine;

public class CommunityUI : MonoBehaviour
{
    [SerializeField] private CommunityUserReaction communityUserReaction;

    [SerializeField] private GameObject reactionObject;
    [SerializeField] private GameObject writeObject;

    public void StartLoop()
    {
        if (!communityUserReaction.LoopOn) communityUserReaction.TurnOnLoop();
    }

    private void RemoveAll()
    {
        reactionObject.SetActive(false);
        writeObject.SetActive(false);
    }

    public void ShowReaction()
    {
        RemoveAll();
        reactionObject.SetActive(true);
    }

    public void ShowWrite()
    {
        RemoveAll();
        writeObject.SetActive(true);
    }
}
