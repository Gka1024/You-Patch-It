using UnityEngine;

[CreateAssetMenu(menuName = "Game/Prologue Data")]
public class PrologueData : ScriptableObject
{
    public Sprite background;
    [TextArea(3, 10)]
    public string description;
}