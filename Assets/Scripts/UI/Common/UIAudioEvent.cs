using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIAudioEvent : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    [SerializeField] private List<int> enterSoundID;
    [SerializeField] private List<int> clickSoundID;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (enterSoundID.Count != 0)
        {
            AudioManager.Instance.PlayUI(enterSoundID[0] + Random.Range(0, enterSoundID.Count));
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (clickSoundID.Count != 0)
        {
            AudioManager.Instance.PlayUI(clickSoundID[0] + Random.Range(0, clickSoundID.Count));
        }
    }
}