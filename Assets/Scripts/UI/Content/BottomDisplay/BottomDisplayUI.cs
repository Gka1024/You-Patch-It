using UnityEngine;
using UnityEngine.UI;

public class BottomDisplayUI : MonoBehaviour
{
    public static BottomDisplayUI Instance;

    public Button skillDescriptionButton;

    public BottomSkillDescriptionUI SkillDescription;

    public GameObject SkillDescriptionObject;

    void Awake()
    {
        Instance = this;

        SkillDescription = SkillDescriptionObject.GetComponent<BottomSkillDescriptionUI>();

    }

}