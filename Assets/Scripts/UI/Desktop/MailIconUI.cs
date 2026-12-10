using UnityEngine;

public class MailIconUI : DesktopIconUI
{
    [SerializeField] private GameObject alertIcon;

    public override void Open()
    {
        base.Open();
        SetAlert(false);
    }

    public void SetAlert(bool show)
    {
        alertIcon.SetActive(show);
    }
    
}