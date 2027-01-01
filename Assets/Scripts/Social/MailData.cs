using UnityEngine;

[CreateAssetMenu(menuName = "Game/Mail Data")]
public class MailData : ScriptableObject
{
    public int mailId;
    public MailType mailType;

    public string sender;
    public string title;
    [TextArea(3, 10)]
    public string description;

    public int relatedSeasonId;

    public bool isRead;
}