using UnityEngine;

public class CommunityUI : MonoBehaviour
{
    [SerializeField] private CommunityUserReaction communityUserReaction;

    public void StartLoop()
    {
        if (!communityUserReaction.LoopOn) communityUserReaction.TurnOnLoop();
    }
}
